# Data Scraper

NOTE: This application was designed to only be ran with explicit permission of the individual(s) who's machine the application is to be ran on.


## Purpose of the App

This app was designed to ease in the migration of users to new machines in a enterprise environment.
The app is complied to an exe file and moved to a USB and then the application is ran on a machine that you want to copy data from. The program once ran copies the data from the Desktop, Downloads, and Document folders on the users machine. Then the program copies the users saved browser bookmarks. The users saved browser passwords are copied into a CSV file so they can easily be moved to a new machine. Currently only Google Chrome, Microsoft Edge, and FireFox are supported.


### How the passwords are handled

 In the current state of the program, the password decryption feature is not fully operational. As of the time of writing I am still currently working on getting the decryption working but in theory of the process works as such. First the program looks for and reads the local state file (as of right now the program only works on Windows machines)  on the user's computer. Hear the encryption keys for saved browser passwords are stored. The encrypted key is then extracted, converted from base64, and the DPAPI prefix is removed, and then the key is decrypted. Then that master key is used to decrypt the password.  This process is done by extracting the encrypted passwords, then removing the last 16 bytes, which are the GCM tag. The GCM tag is then extracted separately and used in an AES algorithm along with the master key to decrypt the passwords.  Then the passwords are exported to both the CSV file, which is used for uploading the browser passwords to a new machine and as well as a text file, which is currently used for debugging.  