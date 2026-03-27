using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class BIRDigitalSignatureService
    {
        public string SignTransaction(BIRTransactionLog log)
        {
            var dataToSign = $"{log.LogId}|{log.VoucherId}|{log.TransactionDate:yyyyMMddHHmmss}|" +
                             $"{log.TotalAmount}|{log.TaxAmount}|{log.TIN}";

            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(GetPrivateKey());

                byte[] dataBytes = Encoding.UTF8.GetBytes(dataToSign);
                byte[] signatureBytes = rsa.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                return Convert.ToBase64String(signatureBytes);
            }
        }

        public bool VerifySignature(BIRTransactionLog log)
        {
            var dataToVerify = $"{log.LogId}|{log.VoucherId}|{log.TransactionDate:yyyyMMddHHmmss}|" +
                              $"{log.TotalAmount}|{log.TaxAmount}|{log.TIN}";

            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(GetPublicKey());

                byte[] dataBytes = Encoding.UTF8.GetBytes(dataToVerify);
                byte[] signatureBytes = Convert.FromBase64String(log.DigitalSignature);

                return rsa.VerifyData(dataBytes, signatureBytes,
                    HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }
    }
}
