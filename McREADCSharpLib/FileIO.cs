using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    public partial class CFunctions
    {
        public static OpenFileDialog GetFiles()
        {
            OpenFileDialog txtFileDialog = new OpenFileDialog();

            txtFileDialog = OpenFile("Import from TXT file", "TXT Files|*.txt");

            return txtFileDialog;
        }

        public static bool IsUserHasDirectoryAccessRights(string path, FileSystemRights accessRights)
        {
            var isInRoleWithAccess = false;

            try
            {
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var di = new DirectoryInfo(path);
                var acl = di.GetAccessControl();
                var rules = acl.GetAccessRules(true, true, typeof(NTAccount));

                var currentUser = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(currentUser);
                foreach (AuthorizationRule rule in rules)
                {
                    var fsAccessRule = rule as FileSystemAccessRule;
                    if (fsAccessRule == null)
                        continue;

                    if ((fsAccessRule.FileSystemRights & accessRights) > 0)
                    {
                        var ntAccount = rule.IdentityReference as NTAccount;
                        if (ntAccount == null)
                            continue;

                        if (principal.IsInRole(ntAccount.Value))
                        {
                            if (fsAccessRule.AccessControlType == AccessControlType.Deny)
                                return false;
                            isInRoleWithAccess = true;
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            return isInRoleWithAccess;
        }
        public static void SetFolderPermission(string folderPath, FileSystemRights accessRights, string userName = null)
        {
            try
            {
                var directoryInfo = new DirectoryInfo(folderPath);
                var directorySecurity = directoryInfo.GetAccessControl();
                var currentUserIdentity = WindowsIdentity.GetCurrent();
                if (userName == null)
                    userName = currentUserIdentity.Name;
                var fileSystemRule = new FileSystemAccessRule(userName,
                                                                 accessRights,
                                                                 InheritanceFlags.ObjectInherit |
                                                                 InheritanceFlags.ContainerInherit,
                                                                 PropagationFlags.None,
                                                                 AccessControlType.Allow);

                directorySecurity.AddAccessRule(fileSystemRule);
                directoryInfo.SetAccessControl(directorySecurity);
            }
            catch (Exception err)
            {
                XtraMessageBox.Show(err.Message);
            }
        }

        private const int UF_ACCOUNTDISABLE = 0x0002;

        public static List<DirectoryEntry> GetActiveMachineUsers()
        {
            List<DirectoryEntry> returnValue = new List<DirectoryEntry>();

            DirectoryEntry localMachine = new DirectoryEntry("WinNT://" + Environment.MachineName);

            foreach (DirectoryEntry user in localMachine.Children)
            {
                if (user.SchemaClassName == "User")
                {
                    if (((int)user.Properties["UserFlags"].Value & UF_ACCOUNTDISABLE) != UF_ACCOUNTDISABLE)
                    {
                        returnValue.Add(user);

                    }
                }
            }

            return returnValue;
        }

        public static string GetFolderPath(bool IsForWriteAccess)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.ShowNewFolderButton = true;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (IsUserHasDirectoryAccessRights(dlg.SelectedPath, IsForWriteAccess ? System.Security.AccessControl.FileSystemRights.WriteData : System.Security.AccessControl.FileSystemRights.ReadData))
                    return dlg.SelectedPath;
                else
                    return null;
            }
            else
            {
                return null;
            }
        }

        public static void OpenDocument(string filePath)
        {
            try
            {
                // Use Process.Start to open the document
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                // Handle exceptions, e.g., file not found or no associated application
                // Console.WriteLine($"Error: {ex.Message}");
                throw ex;
            }
        }


        public static byte[] OpenDocument(byte[] documentBytes, string contentType, string fileExtension)
        {

            // Create a temporary file with the specified file extension
            string tempFilePath = Path.GetTempFileName().Replace(".tmp", fileExtension);

            try
            {
                // Write the byte array to the temporary file
                File.WriteAllBytes(tempFilePath, documentBytes);

                // Open the document using its default application
                Process.Start(tempFilePath);

                return File.ReadAllBytes(tempFilePath);

            }
            catch (Exception ex)
            {
                // Handle exceptions, e.g., unable to create temporary file or open default application
                // Console.WriteLine($"Error: {ex.Message}");
                throw ex;
            }
            finally
            {
                // Delete the temporary file
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }

        public static bool IsDocumentModified(byte[] originalDocumentBytes, byte[] currentDocumentBytes)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] originalChecksum = md5.ComputeHash(originalDocumentBytes);
                byte[] currentChecksum = md5.ComputeHash(currentDocumentBytes);

                bool isModified = !StructuralComparisons.StructuralEqualityComparer.Equals(originalChecksum, currentChecksum);

                return isModified;
            }
        }


        public static void ConnectToNetworkDrive(string networkPath, string username = null, string password = null)
        {
            // You can use the "net use" command to connect to the network drive
            string command = "";
            if (username == null)
                command = $@"net use {networkPath}";
            else
                command = $@"net use {networkPath} /user:{username} {password}";
            try
            {
                System.Diagnostics.Process.Start("cmd.exe", $"/C {command}");
            }
            catch (Exception err)
            {
                throw err;
            }
        }

        public static void DisconnectFromNetworkDrive(string networkPath)
        {
            // Disconnect from the network drive
            string command = $@"net use {networkPath} /delete";
            System.Diagnostics.Process.Start("cmd.exe", $"/C {command}");
        }

        public static string ReadFromFile(string filePath)
        {
            // Read text from the file
            using (StreamReader reader = new StreamReader(filePath))
            {
                return reader.ReadToEnd();
            }
        }

        public static void WriteToFile(string filePath, string text)
        {
            // Write text to the file
            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine(text);
            }
        }

        public static void CopyFileFromNetwork(string sourceFilePath, string destinationFolderPath)
        {
            // Get the file name from the source file path
            string fileName = Path.GetFileName(sourceFilePath);

            // Construct the destination file path
            string destinationFilePath = Path.Combine(destinationFolderPath, fileName);

            // Check if the destination folder exists; if not, create it
            if (!Directory.Exists(destinationFolderPath))
            {
                Directory.CreateDirectory(destinationFolderPath);
            }

            // Copy the file from the network drive to the local folder
            File.Copy(sourceFilePath, destinationFilePath, overwrite: true);
        }

        public static void ChangeCreateDate(string sourceFilePath)
        {
            // Get the file name from the source file path
            string fileName = Path.GetFileName(sourceFilePath);

            /*
            // Construct the destination file path
            string destinationFilePath = Path.Combine(destinationFolderPath, fileName);

            // Check if the destination folder exists; if not, create it
            if (!Directory.Exists(destinationFolderPath))
            {
                Directory.CreateDirectory(destinationFolderPath);
            }

            */
          
            // Copy the file from the network drive to the local folder
           // File.Copy(sourceFilePath, destinationFilePath, overwrite: true);

           
        }
    }
}
