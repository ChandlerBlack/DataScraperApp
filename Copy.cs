// Author - Chandler Black 
// Version - BETA v2


using System;
using System.IO;
using System.Windows.Forms;

namespace DataScraperApp
{
    public class Copy
    {
        public delegate void ProgressReportDelegate(int percentage);
        public delegate void ErrorReportDelegate(string errorMessage);

        public static void CopyFiles(string userName, ProgressReportDelegate reportProgress, ErrorReportDelegate reportError)
        {
            string usbDrive;

            try
            {
                usbDrive = FindUsbDrive();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return;
            }

            // Source folders
            string desktopSourceFolder = Path.Combine(@"C:\Users", userName, "OneDrive - Kendall Auto Group", "Desktop");
            string docSourceFolder = Path.Combine(@"C:\Users", userName, "OneDrive - Kendall Auto Group", "Documents");
            string desktopSourceFolderAlt = Path.Combine(@"C:\Users", userName, "Desktop");
            string docSourceFolderAlt = Path.Combine(@"C:\Users", userName, "Documents");
            string downSourceFolder = Path.Combine(@"C:\Users", userName, "Downloads");
            string chromeBMSourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Google", "Chrome", "User Data", "Default", "Bookmarks");
            string chromePswdSourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Google", "Chrome", "User Data", "Default", "Login Data");
            string chromeEncyrpKeySourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Google", "Chrome", "User Data", "Local State");
            string edgeBMSourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Microsoft", "Edge", "User Data", "Default", "Bookmarks");
            string edgePswdSourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Microsoft", "Edge", "User Data", "Default", "Login Data");
            string edgeEncyrpKeySourceFolder = Path.Combine(@"C:\Users", userName, "AppData", "Local", "Microsoft", "Edge", "User Data", "Local State");

            // Destination folders
            string baseDestFolder = Path.Combine(usbDrive, userName);
            string desktopDestFolder = Path.Combine(baseDestFolder, "DESKTOP");
            string docDestFolder = Path.Combine(baseDestFolder, "DOCUMENTS");
            string downDestFolder = Path.Combine(baseDestFolder, "DOWNLOADS");
            string chromeDataDestFolder = Path.Combine(baseDestFolder, "CHROME");
            string edgeDataDestFolder = Path.Combine(baseDestFolder, "EDGE");

            // Create destination directories
            Directory.CreateDirectory(desktopDestFolder);
            Directory.CreateDirectory(docDestFolder);
            Directory.CreateDirectory(downDestFolder);
            Directory.CreateDirectory(chromeDataDestFolder);
            Directory.CreateDirectory(edgeDataDestFolder);

            // Get total file count for progress calculation
            int totalFiles = GetTotalFileCount(desktopSourceFolder, docSourceFolder, downSourceFolder, chromeBMSourceFolder,
                chromePswdSourceFolder, chromeEncyrpKeySourceFolder, edgeBMSourceFolder, edgePswdSourceFolder, edgeEncyrpKeySourceFolder);

            int processedFiles = 0;

            // Copy directories and files
            CopyDirectory(desktopSourceFolder, desktopDestFolder, reportProgress, ref processedFiles, totalFiles, reportError);
            CopyDirectory(desktopSourceFolderAlt, desktopDestFolder, reportProgress, ref processedFiles, totalFiles, reportError);
            CopyDirectory(docSourceFolder, docDestFolder, reportProgress, ref processedFiles, totalFiles, reportError, new[] { "My Music", "My Pictures", "My Videos" });
            CopyDirectory(downSourceFolder, downDestFolder, reportProgress, ref processedFiles, totalFiles, reportError);

            // Copy browser data
            CopyFile(chromeBMSourceFolder, Path.Combine(chromeDataDestFolder, "Bookmarks"), reportProgress, reportError);
            CopyFile(chromePswdSourceFolder, Path.Combine(chromeDataDestFolder, "Login Data"), reportProgress, reportError);
            CopyFile(chromeEncyrpKeySourceFolder, Path.Combine(chromeDataDestFolder, "Local State"), reportProgress, reportError);
            CopyFile(edgeBMSourceFolder, Path.Combine(edgeDataDestFolder, "Bookmarks"), reportProgress, reportError);
            CopyFile(edgePswdSourceFolder, Path.Combine(edgeDataDestFolder, "Login Data"), reportProgress, reportError);
            CopyFile(edgeEncyrpKeySourceFolder, Path.Combine(edgeDataDestFolder, "Local State"), reportProgress, reportError);

            // Notify user of completion
            MessageBox.Show("Copy Complete!");

            // Decrypt passwords
            try
            {
                string chromeLocalStatePath = Path.Combine(chromeDataDestFolder, "Local State");
                string chromeLoginDataPath = Path.Combine(chromeDataDestFolder, "Login Data");
                string chromeOutputPath = Path.Combine(chromeDataDestFolder, "Passwords.csv");
                string chromeOutputPathTxt = Path.Combine(chromeDataDestFolder, "Passwords.txt");

                string edgeLocalStatePath = Path.Combine(edgeDataDestFolder, "Local State");
                string edgeLoginDataPath = Path.Combine(edgeDataDestFolder, "Login Data");
                string edgeOutputPath = Path.Combine(edgeDataDestFolder, "Passwords.csv");
                string edgeOutputPathTxt = Path.Combine(edgeDataDestFolder, "Passwords.txt");


                ChromePasswordDecryptor.ExportPasswords(chromeLocalStatePath, chromeLoginDataPath, chromeOutputPath, chromeOutputPathTxt);
                ChromePasswordDecryptor.ExportPasswords(edgeLocalStatePath, edgeLoginDataPath, edgeOutputPath, edgeOutputPathTxt);

                MessageBox.Show("Password Decryption Complete!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to decrypt passwords: {ex.Message}");
            }
        }

        private static int GetTotalFileCount(params string[] directories)
        {
            int count = 0;
            foreach (var dir in directories)
            {
                try
                {
                    count += Directory.GetFiles(dir, "*", SearchOption.AllDirectories).Length;
                }
                catch (Exception ex)
                {
                    // Log or report errors accessing the directory
                    MessageBox.Show($"Failed to access directory {dir}: {ex.Message}");
                }
            }
            return count;
        }

        private static void CopyDirectory(string sourceDir, string destDir, ProgressReportDelegate reportProgress, ref int processedFiles, int totalFiles, ErrorReportDelegate reportError, string[] ignoreDirs = null)
        {
            try
            {
                foreach (string dir in Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories))
                {
                    string relativeDir = Path.GetRelativePath(sourceDir, dir);
                    if (ignoreDirs != null && Array.Exists(ignoreDirs, ignoreDir => relativeDir.StartsWith(ignoreDir)))
                        continue;

                    try
                    {
                        Directory.CreateDirectory(Path.Combine(destDir, relativeDir));
                    }
                    catch (Exception ex)
                    {
                        reportError?.Invoke($"Failed to create directory {Path.Combine(destDir, relativeDir)}: {ex.Message}");
                    }
                }

                foreach (string file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
                {
                    string relativeFile = Path.GetRelativePath(sourceDir, file);
                    try
                    {
                        File.Copy(file, Path.Combine(destDir, relativeFile), true);
                        processedFiles++;
                        int progressPercentage = (int)((double)processedFiles / totalFiles * 100);
                        reportProgress?.Invoke(progressPercentage);
                    }
                    catch (Exception ex)
                    {
                        reportError?.Invoke($"Failed to copy file {file}: {ex.Message}");
                    }
                }

                Console.WriteLine($"{new DirectoryInfo(sourceDir).Name} Copy Complete");
            }
            catch (Exception ex)
            {
                reportError?.Invoke($"Failed to process directory {sourceDir}: {ex.Message}");
            }
        }

        private static void CopyFile(string sourceFile, string destFile, ProgressReportDelegate reportProgress, ErrorReportDelegate reportError)
        {
            try
            {
                File.Copy(sourceFile, destFile, true);
                reportProgress?.Invoke(100); // Indicating 100% progress for a single file
                Console.WriteLine($"{Path.GetFileName(sourceFile)} Copy Complete");
            }
            catch (Exception ex)
            {
                reportError?.Invoke($"Failed to copy file {sourceFile}: {ex.Message}");
            }
        }

        public static string FindUsbDrive()
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType == DriveType.Removable && drive.IsReady)
                {
                    return drive.RootDirectory.FullName;
                }
            }
            throw new Exception("No removable USB drive found.");
        }
    }
}
