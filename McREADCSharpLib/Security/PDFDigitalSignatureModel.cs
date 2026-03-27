using DevExpress.Office.DigitalSignatures;
using DevExpress.Office.Tsp;
using DevExpress.Pdf;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace McREAD.Utilities.Security
{
    public class PDFDigitalSignatureModel
    {
        public string Reason { get; set; }
        public string Location { get; set; }
        public string ContactInfo { get; set; }
        public HashAlgorithmType HashAlgorithm { get; set; }
        public PdfCertificationLevel CertificationLevel { get; set; }
        public Uri TSAServer { get; set; }
        public string ErrorText { get; set; }

        public string PdfFilePath
        {
            get; set;
        }

        public string imageSignatureFilePath
        {
            get;
            set;
        }

        public string pdfPasswword
        {
            get;
            set;
        }

        public string PersonalCertificateFilePath
        {
            get;
            set;
        }

        public byte[] SignatureImage
        {
            get;
            set;
        }

        public double Top
        {
            get;
            set;
        }
           
        public double Bottom
        {
            get;
            set;
        }
         
        public double Left
        {
            get;
            set;
        }

        public double Right
        {
            get;
            set;
        }


        public PDFDigitalSignatureModel(string pdfFilePath, string personalCertificateFilePath, string personalPassword)
        {
            PdfFilePath = pdfFilePath;
            PersonalCertificateFilePath = personalCertificateFilePath;
            pdfPasswword = personalPassword;
            HashAlgorithm = HashAlgorithmType.SHA256;
            TSAServer = new Uri("https://freetsa.org/tsr");
        }
        public Stream Sign()
        {
            // HttpServerUtility server = HttpContext.Current.Server;
            using (PdfDocumentSigner documentSigner = new PdfDocumentSigner(PdfFilePath, pdfPasswword))
            {
                TsaClient tsa;
                if (TSAServer != null)
                    tsa = new TsaClient(TSAServer, HashAlgorithmType.SHA256);
                else
                    tsa = null;
                var signer = new Pkcs7Signer(PersonalCertificateFilePath, pdfPasswword, HashAlgorithm, tsa);
                // byte[] imageData = File.ReadAllBytes(imageSignatureFilePath);
                var fieldInfo = new PdfSignatureFieldInfo(1);
                fieldInfo.SignatureBounds = new PdfRectangle(394, 254, 482, 286);
                PdfSignatureBuilder signature = new PdfSignatureBuilder(signer, fieldInfo);
                signature.SetImageData(SignatureImage);
                signature.Location = Location;
                signature.ContactInfo = ContactInfo;
                signature.Reason = Reason;
                signature.CertificationLevel = CertificationLevel;
                Stream stream = new MemoryStream();
                documentSigner.SaveDocument(stream, signature);
                return stream;
            }
        }
    }
}