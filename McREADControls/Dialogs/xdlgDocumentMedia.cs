using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.Xpo;
using DevExpress.XtraPrinting;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors.Camera;
using System.Drawing.Imaging;
using System.Net.Mime;
using DevExpress.Pdf;
using static DevExpress.Skins.SolidColorHelper;
using DevExpress.XtraEditors.Repository;
using Enterprise.Controls.DerivedClasses;
using DevExpress.XtraGrid.Views.WinExplorer.ViewInfo;
using System.Diagnostics;
using System.Collections;
using System.Security.Cryptography;
using DevExpress.Utils.Filtering;
using System.Web;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgDocumentMedia : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public byte[] documentData
        { get; set; }

        public int DocumentId
        {
            get;
            set;

        }

        public string FileExtension
        {
            get;
            set;
        }

        public int? ProviderId { get; set; }
        public int? CustomerId { get; set; }

        public int? PersonnelId { get; set; }

        public int? ContactId { get; set; }
        public int? ClientId { get; set; }

        public int? MemberId { get; set; }

        public int? SubsidiaryAccountId { get; set; }

        public int? BranchId { get; set; }

        public int? HostBranchId { get; set; }

        public DocumentMedia SelectedDocumentMedia
        {
            get;
            set;
        }



        public xdlgDocumentMedia()
        {

            InitializeComponent();
          
        }

        public List<FileDetail> DocumentAttacmentFileDetails
        {
            get;
            set;
        }
        // Set the size for the thumbnail
        int thumbnailWidth = 32;
        int thumbnailHeight = 32;


        private void iLoadFile_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var result = this.xtraOpenFileDialog1.ShowDialog(this);

            if (result == DialogResult.OK)
            {
                if (this.xtraOpenFileDialog1.FileNames.Length > 0)
                {
                    if (DocumentAttacmentFileDetails == null)
                        DocumentAttacmentFileDetails = new List<FileDetail>();
                    int rowcount = 0;
                    this.unboundSource1.SetRowCount(this.xtraOpenFileDialog1.FileNames.Length);

                    foreach (string filePath in this.xtraOpenFileDialog1.FileNames)
                    {
                        AddDocument(filePath);

                    }


                    //   if (this.mcGridControl1.DataSource != null)
                    //   {
                    // this.mcGridControl1.DataSource = fileDetails;
                    // this.winExplorerView1.PopulateColumns();
                    //  }
                    //  else
                    //  {
                    this.winExplorerView1.RefreshData();
                    //  }

                }
                else
                {

                }

            }


        }


        public  void AddDocument(string filePath)
        {

            //this.textEditileName.EditValue = this.xtraOpenFileDialog1.FileName;
            FileExtension = Path.GetExtension(filePath.ToLower());
            string contentType = System.Web.MimeMapping.GetMimeMapping(filePath);

            // Read the image file into a byte array
            documentData = null;
            documentData = File.ReadAllBytes(filePath);

            FileDetail fileDetail = new FileDetail();
            fileDetail.FilePath = filePath;
            fileDetail.FileName = Path.GetFileName(filePath);
            fileDetail.FileExtension = FileExtension;
            fileDetail.ContentType = contentType;
            fileDetail.Data = documentData;
            fileDetail.MediaId = 0;
            fileDetail.IsModified = true;
            fileDetail.IsEnabled = true;
            if (Globals.DatabaseName != null)
                fileDetail.DatabaseName = Globals.DatabaseName;

            // Replace "path/to/your/image.jpg" with the actual path to your image file
            string imagePath = filePath;


            string[] photoExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".tif" };

            if (Array.IndexOf(photoExtensions, FileExtension) != -1)
            {

                // Load the image
                Bitmap originalImage = new Bitmap(imagePath);


                // Create a thumbnail
                fileDetail.ThumbNail = CreateThumbnail(originalImage, thumbnailWidth, thumbnailHeight);

                // Convert the thumbnail to byte array
                //  byte[] thumbnailBytes = ImageToByteArray(fileDetail.ThumbNail);


                // this.pictureEditContents.Image = documentData.ToImage();
            }
            else
            {
                // Icon icon = GetIconForContentType(contentType, FileExtension);
                Icon icon = System.Drawing.Icon.FromHandle(System.Drawing.Icon.ExtractAssociatedIcon(filePath).Handle);

                // Create a thumbnail
                fileDetail.ThumbNail = new Bitmap(ConvertIconToThumbnail(icon, thumbnailWidth, thumbnailHeight)); // CreateThumbnail(originalImage, thumbnailWidth, thumbnailHeight);


            }

            DocumentAttacmentFileDetails.Add(fileDetail);
            this.mcGridControl1.DataSource = DocumentAttacmentFileDetails;
            this.winExplorerView1.RefreshData();

        }

        public Icon GetIconForContentType(string contentType, string fileExtension)
        {
            // Get a temporary file with the specified extension
            // string extension = GetFileExtensionForContentType(contentType);
            string tempFilePath = Path.Combine(Path.GetTempPath(), $"temp{Guid.NewGuid()}{fileExtension}");

            try
            {
                // Create a temporary file with the specified extension
                File.WriteAllText(tempFilePath, "");

                // Extract the associated icon for the temporary file
                Icon icon = Icon.ExtractAssociatedIcon(tempFilePath);

                return icon;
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


        private void xdlgDocumentMedia_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (Globals.DataSessions != null)
                if (Globals.DataSessions.SessionDocs != null)
                {
                    SaveDocumentAttachments(Globals.DataSessions.SessionDocs);
                }
                else
                    SaveDocumentAttachments(new Session());

        }

        public void SaveDocumentAttachments(Session session)
        {
            bool IsContinue = true;

            if (this.SelectedDocumentMedia != null)
            {
                var result = MessageBox.Show("Overwrite current saved media? Yes - Replace, No - New Attachement", "Save Attach Media/Document", MessageBoxButtons.YesNoCancel);

                if (result == DialogResult.Yes)
                    this.SelectedDocumentMedia = null;

                if (result == DialogResult.Cancel)
                    IsContinue = false;
            }

            if (IsContinue)
            {
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {
                    //Session session = new Session();

                    SaveAttachments(session);

                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    Enterprise.Controls.Globals.LogError(err);

                    if (err is System.Data.SqlClient.SqlException)
                    {
                        var ex = (System.Data.SqlClient.SqlException)err;
                        // if (ex.Number == 1205)
                        // ..     MessageBox.Show("TRANSACTION ABORTED: " +ex.Message);
                    }
                    MessageBox.Show("TRANSACTION ABORTED: " + err.Message);
                }

            }

            this.Close();
        }

        public void SaveAttachments(Session session)
        {
            bool isDelete = false;
            this.ShowWaitForm("Saving / updating Attachment/s");
         
            foreach (FileDetail fileDetail in DocumentAttacmentFileDetails)
            {

                if (Convert.ToBoolean(fileDetail.IsModified))
                {
                    if (Convert.ToInt32(fileDetail.MediaId) > 0)
                        SelectedDocumentMedia = DocumentMedia.GetByDocumentMediaId(Convert.ToInt32(fileDetail.MediaId), session: session);
                    else
                        SelectedDocumentMedia = new DocumentMedia(session);


                    if (SelectedDocumentMedia == null)
                        SelectedDocumentMedia = new DocumentMedia(session);


                    if (fileDetail.Data != null)
                    {

                        this.SetWaitFormDescription(fileDetail.FileName);
                        SelectedDocumentMedia.FileExtension = Path.GetExtension(fileDetail.FileExtension.ToString().ToLower());
                        SelectedDocumentMedia.DocumentData = fileDetail.Data as byte[];
                        SelectedDocumentMedia.ContentType = fileDetail.ContentType.ToString();
                        if (fileDetail.FilePath != null)
                            SelectedDocumentMedia.SourcePath = fileDetail.FilePath.ToString();
                        SelectedDocumentMedia.Created = DateTime.Now;
                        SelectedDocumentMedia.CreatedBy = Globals.LoggedPersonnel.PersonnelId;
                        if (DocumentId != 0)
                            SelectedDocumentMedia.DocumentId = DocumentId;

                        if (fileDetail.DatabaseName!=null)
                            SelectedDocumentMedia.SourceDatabaseName = fileDetail.DatabaseName.ToString();


                        if (ContactId != null)
                            SelectedDocumentMedia.ContactId = this.ContactId;
                        if (CustomerId != null)
                            SelectedDocumentMedia.CustomerId = this.CustomerId;
                        if (PersonnelId != null)
                            SelectedDocumentMedia.PersonnelId = this.PersonnelId;
                        if (ProviderId != null)
                            SelectedDocumentMedia.ProviderId = this.ProviderId;
                        if (BranchId != null)
                            SelectedDocumentMedia.BranchId = this.BranchId;
                        if (MemberId != null)
                            SelectedDocumentMedia.MemberId = this.MemberId;
                        if (ClientId != null)
                            SelectedDocumentMedia.ClientId = this.ClientId;
                        if (SubsidiaryAccountId != null)
                            SelectedDocumentMedia.SubsidiaryAccountId = this.SubsidiaryAccountId;

                        SelectedDocumentMedia.Save();
                        SelectedDocumentMedia.Reload();
                    }
                    else
                    {
                        if (Convert.ToInt32(fileDetail.MediaId) > 0)
                        {
                            SelectedDocumentMedia.Delete();
                            isDelete = true;
                        }
                    }

                }
            }

            if (isDelete)
            {
                this.SetWaitFormDescription("Purging Deleted items");
                session.PurgeDeletedObjects();
            }

            this.CloseWaitForm();

        }


        XPCollection MediaDocs = null;
        private void xdlgDocumentMedia_Load(object sender, EventArgs e)
        {
            RestoreLayout();
            this.mcGridControl1.AllowDrop = true;
            this.winExplorerView1.OptionsBehavior.Editable = true;
            if (DocumentId > 0)
            {
                if (Globals.DataSessions != null)
                    if (Globals.DataSessions.SessionDocs != null)
                        MediaDocs = DocumentMedia.GetByDocumentId((int)DocumentId, session: Globals.DataSessions.SessionDocs);
                    else
                        MediaDocs = DocumentMedia.GetByDocumentId((int)DocumentId);
               
                if (MediaDocs != null)
                {
                    if (MediaDocs.Count > 0)
                    {
                        string[] photoExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".tif" };

                        if (DocumentAttacmentFileDetails == null)
                            DocumentAttacmentFileDetails = new List<FileDetail>();

                        foreach (DocumentMedia mediaDoc in MediaDocs)
                        {

                            // FileDetail fileDetail = { mediaDoc.SourcePath, mediaDoc.FileExtension, mediaDoc.ContentType, mediaDoc.DocumentData, mediaDoc.DocumentMediaId, false };

                            FileDetail fileDetail = new FileDetail();
                            fileDetail.FileName = Path.GetFileName(mediaDoc.SourcePath);
                            fileDetail.FilePath = mediaDoc.SourcePath;
                            fileDetail.FileExtension = mediaDoc.FileExtension;
                            fileDetail.ContentType = mediaDoc.ContentType;
                            fileDetail.Data = mediaDoc.DocumentData;
                            fileDetail.MediaId = mediaDoc.DocumentMediaId;
                            fileDetail.IsModified = false;
                            fileDetail.IsEnabled = true;
                            fileDetail.DatabaseName = mediaDoc.SourceDatabaseName;

                            if (Array.IndexOf(photoExtensions, mediaDoc.FileExtension.Trim()) != -1)
                            {
                                // Create a thumbnail
                                // Load the image
                                Bitmap originalImage = new Bitmap(McREAD.Utilities.CFunctions.ConvertToImage(mediaDoc.DocumentData));


                                // Create a thumbnail
                                fileDetail.ThumbNail = CreateThumbnail(originalImage, thumbnailWidth, thumbnailHeight);


                                //  this.pictureEditContents.Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(mediaDoc.DocumentData);
                                //  this.textEditFileName.EditValue = mediaDoc.SourcePath;


                            }
                            else
                            {
                                Icon icon = GetIconForContentType(mediaDoc.ContentType, mediaDoc.FileExtension.Trim());

                                // Create a thumbnail
                                fileDetail.ThumbNail = new Bitmap(ConvertIconToThumbnail(icon, thumbnailWidth, thumbnailHeight)); // CreateThumbnail(originalImage, thumbnailWidth, thumbnailHeight);


                            }
                            DocumentAttacmentFileDetails.Add(fileDetail);


                        }

                        //this.winExplorerView1.RefreshData();
                        // fileDetails.Add(fileDetail);
                        this.mcGridControl1.DataSource = DocumentAttacmentFileDetails;
                        this.winExplorerView1.RefreshData();



                    }
                }

            }

        }

        private void pictureEditContents_MouseHover(object sender, EventArgs e)
        {

        }

        private void iCapturePhoto_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            TakePictureDialog pictureDialog = new TakePictureDialog();
            if (pictureDialog.ShowDialog() == DialogResult.OK)
            {
                if (DocumentAttacmentFileDetails == null)
                    DocumentAttacmentFileDetails = new List<FileDetail>();

                // FileDetail fileDetail = new FileDetail(); // { null, ".jpg", "image/jpeg", pictureDialog.Image, 0, true };

                FileDetail fileDetail = new FileDetail();
                fileDetail.FilePath = null;
                fileDetail.FileExtension = ".jpg";
                fileDetail.ContentType = "image/jpeg";
                fileDetail.Data = ImageToByteArray(pictureDialog.Image);
                fileDetail.MediaId = 0;
                fileDetail.IsModified = true;
                fileDetail.DatabaseName = Globals.LocalDatabaseName;
                // Create a thumbnail

                // Create a thumbnail
                Bitmap originalImage = new Bitmap(pictureDialog.Image);

                fileDetail.ThumbNail = CreateThumbnail(originalImage, thumbnailWidth, thumbnailHeight);

                DocumentAttacmentFileDetails.Add(fileDetail);

                //this.pictureEditContents.Image = pictureDialog.Image;

                this.winExplorerView1.RefreshData();

            }

        }


        public Bitmap CreateThumbnail(Bitmap original, int width, int height)
        {
            // Create a thumbnail with the specified size
            Bitmap thumbnail = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(thumbnail))
            {
                g.DrawImage(original, 0, 0, width, height);
            }
            return thumbnail;
        }


        public byte[] ImageToByteArray(Image image)
        {
            // Convert image to byte array
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // You can choose a different image format if needed
                return ms.ToArray();
            }
        }



        public Image ConvertIconToThumbnail(Icon icon, int thumbnailWidth, int thumbnailHeight)
        {
            // Convert the Icon to a Bitmap
            Bitmap iconBitmap = icon.ToBitmap();

            // Resize the Bitmap to create a thumbnail
            Image thumbnail = ResizeImage(iconBitmap, thumbnailWidth, thumbnailHeight);

            return thumbnail;
        }

        public Image ResizeImage(Image image, int width, int height)
        {
            // Create a new Bitmap with the specified width and height
            Bitmap resizedImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                // Set the interpolation mode for better quality
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                // Draw the original image onto the new Bitmap with the specified size
                g.DrawImage(image, 0, 0, width, height);
            }

            return resizedImage;
        }


        public void OpenDocument(string filePath)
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

        public byte[] OpenDocument(byte[] documentBytes, string contentType, string fileExtension)
        {
            bool isWait = false;
            // Create a temporary file with the specified file extension
            string tempFilePath = Path.GetTempFileName().Replace(".tmp", fileExtension);

            try
            {
                // Write the byte array to the temporary file
                File.WriteAllBytes(tempFilePath, documentBytes);

                ProcessStartInfo startInfo = new ProcessStartInfo(tempFilePath);
                Process process = Process.Start(startInfo);

                if (process != null)
                    if (!contentType.Contains("stream") || !contentType.Contains("image"))
                    {
                        isWait = true;
                        process.WaitForExit(); // This pauses the code until the application (e.g., Word) is closed
                    }


                // Open the document using its default application
                // Process.Start(tempFilePath);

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
                if (isWait)
                {
                    // Delete the temporary file
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
            }
        }

        public bool IsDocumentModified(byte[] originalDocumentBytes, byte[] currentDocumentBytes)
        {
            // byte[] originalDocumentBytes = // Original document content
            // byte[] currentDocumentBytes = // Current document content

            using (MD5 md5 = MD5.Create())
            {
                byte[] originalChecksum = md5.ComputeHash(originalDocumentBytes);
                byte[] currentChecksum = md5.ComputeHash(currentDocumentBytes);

                bool isModified = !StructuralComparisons.StructuralEqualityComparer.Equals(originalChecksum, currentChecksum);

                return isModified;
            }
        }

        private void winExplorerView1_ItemDoubleClick(object sender, DevExpress.XtraGrid.Views.WinExplorer.WinExplorerViewItemDoubleClickEventArgs e)
        {
            FileDetail fileDetail;

            WinExplorerItemViewInfo itemInfo = (WinExplorerItemViewInfo)e.ItemInfo;
            fileDetail = ((FileDetail)itemInfo.Row.RowKey);

            byte[] currentDocumentByteData = OpenDocument(fileDetail.Data, fileDetail.ContentType, fileDetail.FileExtension);

            if (fileDetail.Equals(currentFileDetail))
            {
                if (IsDocumentModified(fileDetail.Data, currentDocumentByteData))
                {
                    currentFileDetail.Data = currentDocumentByteData;
                    currentFileDetail.IsModified = true;
                }
            }

        }

        FileDetail currentFileDetail;
        private void xdlgDocumentMedia_OnDeleteEntryActivatedEvent(object sender, EventArgs e)
        {
            if (currentFileDetail != null)
                if (MessageBox.Show("About to mark for removal selected document media", "Mark Delete Document Attachment", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    int fdIndex = DocumentAttacmentFileDetails.IndexOf(currentFileDetail);
                    ((FileDetail)DocumentAttacmentFileDetails[fdIndex]).Data = null;
                    ((FileDetail)DocumentAttacmentFileDetails[fdIndex]).IsEnabled = false;
                    ((FileDetail)DocumentAttacmentFileDetails[fdIndex]).IsModified = true;

                    GrayOutThumbnail(fdIndex);

                }
        }

        private void winExplorerView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            currentFileDetail = this.winExplorerView1.GetFocusedRow() as FileDetail;
        }

        public Bitmap ConvertToGrayscale(Bitmap original)
        {
            // Create a blank bitmap with the same dimensions
            Bitmap newBitmap = new Bitmap(original.Width, original.Height);

            // Loop through each pixel in the image
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    // Get the color of the original pixel
                    Color originalColor = original.GetPixel(x, y);

                    // Calculate the grayscale value using the luminance formula
                    int grayscale = (int)(originalColor.R * 0.3 + originalColor.G * 0.59 + originalColor.B * 0.11);

                    // Create a new color with the grayscale value
                    Color newColor = Color.FromArgb(grayscale, grayscale, grayscale);

                    // Set the pixel in the new bitmap to the grayscale color
                    newBitmap.SetPixel(x, y, newColor);
                }
            }

            return newBitmap;
        }

        private void GrayOutThumbnail(int fdIndex)
        {
            if (currentFileDetail != null)
            {
               // int fdIndex = DocumentAttacmentFileDetails.IndexOf(currentFileDetail);
                ((FileDetail)DocumentAttacmentFileDetails[fdIndex]).ThumbNail = ConvertToGrayscale(((FileDetail)DocumentAttacmentFileDetails[fdIndex]).ThumbNail);
            }
        }


        private static string GetIconPath(string filename, string contentType)
        {
            string iconPath = null;

            // Try to find the icon using the file type association database
            if (contentType != null)
            {
                iconPath = GetIconPathFromFileTypeAssociationDatabase(contentType);
            }

            // Try to find the icon using a heuristic algorithm
            if (iconPath == null)
            {
                iconPath = GetIconPathFromHeuristicAlgorithm(filename);
            }

            // Try to find the icon using a third-party tool
            if (iconPath == null)
            {
               // iconPath = GetIconPathFromThirdPartyTool(filename);
            }

            return iconPath;
        }

        private static string GetIconPathFromFileTypeAssociationDatabase(string contentType)
        {
            string iconPath = null;

            // Use the IANA file type association database
            if (contentType.StartsWith("image/"))
            {
                iconPath = GetIconPathFromIANA(contentType);
            }

            // Use the Freedesktop.org file type association database
            else if (contentType.StartsWith("application/"))
            {
                iconPath = GetIconPathFromFreedesktop(contentType);
            }

            return iconPath;
        }

        private static string GetIconPathFromIANA(string contentType)
        {
            string iconPath = null;

            // Get the file extension from the content type
            string extension = contentType.Split('/')[1];

            // Use the IANA file type association database to get the icon path
            try
            {
               // string iconName = MimeMapping.GetExtension(extension).Split(';')[0];
              //  iconPath = GetIconPathFromResource(iconName + ".ico");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error getting icon path from IANA: " + e.Message);
            }

            return iconPath;
        }

        private static string GetIconPathFromFreedesktop(string contentType)
        {
            string iconPath = null;

            // Get the file extension from the content type
            string extension = contentType.Split('/')[1];

            // Use the Freedesktop.org file type association database to get the icon path
            try
            {
                string iconPathBase = Path.GetFullPath(Environment.GetFolderPath(Environment.SpecialFolder.System) + @"\..\" + Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + @"\freedesktop.org\share\icons");
                string[] iconFiles = Directory.GetFiles(iconPathBase, extension + "*.ico");

                if (iconFiles.Length > 0)
                {
                    iconPath = iconFiles[0];
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error getting icon path from Freedesktop: " + e.Message);
            }

            return iconPath;
        }

        private static string GetIconPathFromHeuristicAlgorithm(string filename)
        {
            string iconPath = null;

            // Try to guess the content type of the file using a heuristic algorithm
            string contentType = GetContentTypeFromHeuristicAlgorithm(filename);

            if (contentType != null)
            {
                iconPath = GetIconPathFromFileTypeAssociationDatabase(contentType);
            }

            return iconPath;
        }

        private static string GetContentTypeFromHeuristicAlgorithm(string filename)
        {
            string contentType = null;

            // Try to guess the content type of the file by looking at its extension
            string extension = Path.GetExtension(filename);

            if (extension != null)
            {
                contentType = System.Web.MimeMapping.GetMimeMapping(filename);
            }

            return contentType;
        }


        private Icon GetIcon(string filePath)
        {         
            string contentType = System.Web.MimeMapping.GetMimeMapping(filePath);

            return System.Drawing.Icon.FromHandle(System.Drawing.Icon.ExtractAssociatedIcon(contentType).Handle);
        }

        private void xdlgDocumentMedia_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }
        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "." + Application.ProductName + this.Name, this);
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }


        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        private void xdlgDocumentMedia_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        private void mcGridControl1_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void mcGridControl1_DragDrop(object sender, DragEventArgs e)
        {
            // Check if the data is in the correct format
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                // Get the dropped data
                string droppedData = (string)e.Data.GetData(DataFormats.Text);

                // Add the data to your grid
                // Example: gridView1.AddNewRow();
                // Example: gridView1.SetRowCellValue(gridView1.FocusedRowHandle, "ColumnName", droppedData);
            }
        }
    }
}





