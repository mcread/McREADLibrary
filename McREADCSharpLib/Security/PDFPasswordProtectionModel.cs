using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using DevExpress.Pdf;
using System.ComponentModel;

namespace McREAD.Utilities.Security.PDFDocument
{

    public class PdfPasswordProtectionModel
    {

        public PdfPasswordProtectionModel(string ownerPassword)
        {
            AllowPrinting = PdfDocumentPrintingPermissions.Allowed;
            AllowExtraction = PdfDocumentDataExtractionPermissions.Allowed;
            AllowModification = PdfDocumentModificationPermissions.Allowed;
            AllowInteractivity = PdfDocumentInteractivityPermissions.Allowed;

            EncryptionAlgorithm = PdfEncryptionAlgorithm.AES128;
            OwnerPassword = ownerPassword;
        }

        [DisplayName("Owner password")]
        public string OwnerPassword { get; set; }

        [DisplayName("User password")]
        public string UserPassword { get; set; }

        [DisplayName("Algorithm")]
        public PdfEncryptionAlgorithm EncryptionAlgorithm { get; set; }

        [DisplayName("Interactivity")]
        public PdfDocumentInteractivityPermissions AllowInteractivity { get; set; }

        [DisplayName("Modification")]
        public PdfDocumentModificationPermissions AllowModification { get; set; }

        [DisplayName("Data extraction")]
        public PdfDocumentDataExtractionPermissions AllowExtraction { get; set; }

        [DisplayName("Printing")]
        public PdfDocumentPrintingPermissions AllowPrinting { get; set; }

        public Stream PasswordProtect(string file)
        {
            using (PdfDocumentProcessor processor = new PdfDocumentProcessor())
            {
                processor.LoadDocument(file);
                PdfEncryptionOptions encryptionOptions = new PdfEncryptionOptions()
                {
                    OwnerPasswordString = OwnerPassword,
                    UserPasswordString = UserPassword,
                    Algorithm = EncryptionAlgorithm,
                    DataExtractionPermissions = AllowExtraction,
                    PrintingPermissions = AllowPrinting,
                    ModificationPermissions = AllowModification,
                    InteractivityPermissions = AllowInteractivity
                };
                MemoryStream stream = new MemoryStream();
                processor.SaveDocument(stream, new PdfSaveOptions() { EncryptionOptions = encryptionOptions });
                return stream;
            }
        }

    }
}
