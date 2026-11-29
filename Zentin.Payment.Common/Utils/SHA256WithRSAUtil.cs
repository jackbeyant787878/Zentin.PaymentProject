using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Zentin.Payment.Common.Utils
{
    public class SHA256WithRSAUtil
    {
        #region Signing/Verification
        /// <summary>
        /// Sign
        /// </summary>
        /// <param name="contentForSign">the data to sign</param>
        /// <param name="privateKey">the private key</param>
        /// <param name="isHandleKey">whether the private key needs processing</param>
        /// <returns></returns>
        public static string Sign(string contentForSign, string privateKey, bool isHandleKey = false)
        {
            if (isHandleKey)
            {
                privateKey = RSAPrivateKeyJava2DotNet(privateKey);
            }

            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(privateKey);
            // Return the signature
            using (var sha256 = SHA256.Create())
            {
                var signData = rsa.SignData(Encoding.UTF8.GetBytes(contentForSign), sha256);
                return Convert.ToBase64String(signData);
            }
        }

        /// <summary>
        /// Signature verification
        /// </summary>
        /// <param name="sEncryptSource">the encrypted data</param>
        /// <param name="sCompareString">the original unencrypted data</param>
        /// <param name="sPublicKey">the public key</param>
        /// <param name="isHandleKey">whether the private key needs processing</param>
        /// <returns></returns>
        public static bool VerifySign(string sEncryptSource, string sCompareString, string sPublicKey, bool isHandleKey = false)
        {
            if (isHandleKey)
            {
                sPublicKey = RSAPublicKeyJava2DotNet(sPublicKey);
            }

            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(sPublicKey);
            rsa.PersistKeyInCsp = false;
            bool bVerifyResultOriginal = rsa.VerifyData(Encoding.UTF8.GetBytes(sCompareString), "SHA256", Convert.FromBase64String(sEncryptSource));
            return bVerifyResultOriginal;
        }
        #endregion

        #region Certificate signing/verification
        /// <summary>
        /// Sign
        /// </summary>
        /// <param name="contentForSign">the data to sign</param>
        /// <param name="certPath">the certificate path</param>
        /// <param name="certPassword">the certificate password</param>
        /// <returns></returns>
        public static string CertSign(string contentForSign, string certPath, string certPassword)
        {
            // Certificate
            var cert = new X509Certificate2(certPath, certPassword);
            // Create the RSA object and load the [public key]
            RSACryptoServiceProvider rsa = cert.GetRSAPrivateKey() as RSACryptoServiceProvider;
            rsa.ExportParameters(false);
            // Return the signature
            using (var sha256 = SHA256.Create())
            {
                var signData = rsa.SignData(Encoding.UTF8.GetBytes(contentForSign), sha256);
                return Convert.ToBase64String(signData);
            }
        }

        /// <summary>
        /// Signature verification
        /// </summary>
        /// <param name="sEncryptSource">the encrypted data</param>
        /// <param name="sCompareString">the original unencrypted data</param>
        /// <param name="certPath">the certificate path</param>
        /// <param name="certPassword">the certificate password</param>
        /// <returns></returns>
        public static bool CertVerifySign(string sEncryptSource, string sCompareString, string certPath, string certPassword)
        {
            // Certificate
            var cert = new X509Certificate2(certPath, certPassword);
            // Create the RSA object and load the [public key]
            RSACryptoServiceProvider rsa = cert.GetRSAPublicKey() as RSACryptoServiceProvider;
            rsa.PersistKeyInCsp = false;
            bool bVerifyResultOriginal = rsa.VerifyData(Encoding.UTF8.GetBytes(sCompareString), "SHA256", Convert.FromBase64String(sEncryptSource));
            return bVerifyResultOriginal;
        }
        #endregion

        /// <summary>
        /// RSA private key format conversion
        /// </summary>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public static string RSAPrivateKeyJava2DotNet(string privateKey)
        {
            var baseStr = Convert.FromBase64String(privateKey);
            RsaPrivateCrtKeyParameters privateKeyParam = (RsaPrivateCrtKeyParameters)PrivateKeyFactory.CreateKey(baseStr);

            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent><P>{2}</P><Q>{3}</Q><DP>{4}</DP><DQ>{5}</DQ><InverseQ>{6}</InverseQ><D>{7}</D></RSAKeyValue>",
            Convert.ToBase64String(privateKeyParam.Modulus.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.PublicExponent.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.P.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.Q.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.DP.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.DQ.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.QInv.ToByteArrayUnsigned()),
            Convert.ToBase64String(privateKeyParam.Exponent.ToByteArrayUnsigned()));
        }

        /// <summary>
        /// RSA public key format conversion
        /// </summary>
        /// <param name="publicKey">the public key generated by Java</param>
        /// <returns></returns>
        public static string RSAPublicKeyJava2DotNet(string publicKey)
        {
            var baseStr = Convert.FromBase64String(publicKey);
            RsaKeyParameters publicKeyParam = (RsaKeyParameters)PublicKeyFactory.CreateKey(baseStr);
            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent></RSAKeyValue>",
            Convert.ToBase64String(publicKeyParam.Modulus.ToByteArrayUnsigned()),
            Convert.ToBase64String(publicKeyParam.Exponent.ToByteArrayUnsigned()));
        }
    }
}
