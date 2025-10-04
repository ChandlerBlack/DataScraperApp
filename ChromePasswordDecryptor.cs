// Author - Chandler Black
// Version - BETA v2

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using System.Linq;
using System.Collections.Generic;

namespace DataScraperApp
{
    public class ChromePasswordDecryptor
    {
        private static string GetMasterKey(string localStatePath)
        {
            // Read the "Local State" file
            string localState = File.ReadAllText(localStatePath);
            dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(localState);

            // Extract the encrypted key
            string encryptedKeyBase64 = json.os_crypt.encrypted_key;
            byte[] encryptedKey = Convert.FromBase64String(encryptedKeyBase64);

            // Remove DPAPI prefix
            byte[] encryptedKeyNoDPAPI = encryptedKey.Skip(5).ToArray();

            // Decrypt the key using DPAPI
            byte[] masterKey = ProtectedData.Unprotect(encryptedKeyNoDPAPI, null, DataProtectionScope.CurrentUser);

            return Encoding.Default.GetString(masterKey);
        }


        // BOTH METHODS SEEM LIKE THEY SHOULD WORK BUT THEY DON'T...................

        // private static string DecryptPassword(byte[] encryptedPassword, byte[] masterKey)
        // {
        //     try
        //     {
        //         // Step 1: Extract initialization vector (IV) from ciphertext
        //         byte[] iv = encryptedPassword.Skip(3).Take(12).ToArray();

        //         // Step 2: Extract the encrypted password by removing the last 16 bytes (GCM tag)
        //         byte[] encryptedPasswordPayload = encryptedPassword.Skip(15).Take(encryptedPassword.Length - 15 - 16).ToArray();

        //         // Step 3: Build the AES algorithm to decrypt the password
        //         using (AesGcm aes = new AesGcm(masterKey))
        //         {
        //             byte[] decryptedData = new byte[encryptedPasswordPayload.Length];
        //             aes.Decrypt(iv, encryptedPasswordPayload, encryptedPassword.Skip(encryptedPassword.Length - 16).ToArray(), decryptedData);
            
        //             // Step 4: Decrypted password
        //             string decryptedPassword = Encoding.UTF8.GetString(decryptedData);
        //             return decryptedPassword;
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Error decrypting password: {ex.Message}");
        //         return null;
        //     }

        // }


        private static string DecryptPassword(byte[] encryptedPassword, byte[] masterKey)
        {
            try
            {
                // Step 1: Extract initialization vector (IV) from ciphertext
                byte[] iv = encryptedPassword.Skip(3).Take(12).ToArray();

                // Step 2: Extract the encrypted password by removing the last 16 bytes (GCM tag)
                byte[] encryptedPasswordPayload = encryptedPassword.Skip(15).Take(encryptedPassword.Length - 15 - 16).ToArray();

                // Step 3: Extract the GCM authentication tag
                byte[] tag = encryptedPassword.Skip(encryptedPassword.Length - 16).Take(16).ToArray();

                // Step 4: Build the AES algorithm to decrypt the password
                using (AesGcm aes = new AesGcm(masterKey))
                {
                    byte[] decryptedData = new byte[encryptedPasswordPayload.Length];
                    aes.Decrypt(iv, encryptedPasswordPayload, tag, decryptedData);

                    // Step 5: Decrypt the password and return as a string
                    string decryptedPassword = Encoding.UTF8.GetString(decryptedData);
                    return decryptedPassword;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error decrypting password: {ex.Message}");
                return null;
            }
        }


        public static void ExportPasswords(string localStatePath, string loginDataPath, string outputCsvPath, string outputTxtPath)
        {
            // Get the master key
            byte[] masterKey = Encoding.Default.GetBytes(GetMasterKey(localStatePath));

            // Copy the Login Data file as it may be locked by Chrome
            string tempLoginData = Path.GetTempFileName();
            File.Copy(loginDataPath, tempLoginData, true);

            using (var conn = new SQLiteConnection($"Data Source={tempLoginData};"))
            {
                conn.Open();
                string query = "SELECT origin_url, username_value, password_value FROM logins";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                using (var csvWriter = new StreamWriter(outputCsvPath))
                using (var txtWriter = new StreamWriter(outputTxtPath))
                {
                    csvWriter.WriteLine("Origin URL,Username,Password");

                    while (reader.Read())
                    {
                        string url = reader.GetString(0);
                        string username = reader.GetString(1);
                        byte[] encryptedPassword = (byte[])reader.GetValue(2);
                        string decryptedPassword = DecryptPassword(encryptedPassword, masterKey);

                        // Write to CSV file
                        csvWriter.WriteLine($"\"{url}\",\"{username}\",\"{decryptedPassword}\"");

                        // Write to TXT file
                        txtWriter.WriteLine($"URL: {url}");
                        txtWriter.WriteLine($"Username: {username}");
                        txtWriter.WriteLine($"Password: {decryptedPassword}");
                        txtWriter.WriteLine(); // Add a blank line between entries
                    }
                }
            }

            // Clean up
            File.Delete(tempLoginData);
        }


    }
}