using System; 
using System.IO;
using System.Security.Cryptography; 

namespace DbCraftTool
{

    /// <summary>
    /// 加密与解密
    /// </summary>
    public class EncryptionAndDecryption
    {

        /// <summary>
        /// 密钥
        /// </summary>
        public static string passPhrase = "DbCraft";

        /// <summary>
        /// 加密方法
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException("参数1错误");
            if (string.IsNullOrEmpty(passPhrase))
                throw new ArgumentNullException("参数2错误");

            var salt = GenerateSalt();

            // 使用Rijndael算法(AES前身)
            using (var algorithm = new RijndaelManaged())
            {
                algorithm.KeySize = 256; // 256位密钥
                algorithm.BlockSize = 128; // 128位块大小

                // 使用PBKDF2派生密钥
                var key = new Rfc2898DeriveBytes(passPhrase, salt, 1000);
                algorithm.Key = key.GetBytes(algorithm.KeySize / 8);
                algorithm.IV = key.GetBytes(algorithm.BlockSize / 8);
                algorithm.Padding = PaddingMode.PKCS7;
                algorithm.Mode = CipherMode.CBC;

                // 创建加密器
                using (var encryptor = algorithm.CreateEncryptor(algorithm.Key, algorithm.IV))
                using (var ms = new MemoryStream())
                {
                    // 先写入盐值(不保密)
                    ms.Write(salt, 0, salt.Length);

                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// 解密方法
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentNullException("参数1错误");
            if (string.IsNullOrEmpty(passPhrase))
                throw new ArgumentNullException("参数2错误");

            var cipherBytes = Convert.FromBase64String(cipherText);

            // 从密文前部读取盐值
            var salt = new byte[16];
            Array.Copy(cipherBytes, 0, salt, 0, salt.Length);

            using (var algorithm = new RijndaelManaged())
            {
                algorithm.KeySize = 256;
                algorithm.BlockSize = 128;

                // 使用相同的PBKDF2参数派生密钥
                var key = new Rfc2898DeriveBytes(passPhrase, salt, 1000);
                algorithm.Key = key.GetBytes(algorithm.KeySize / 8);
                algorithm.IV = key.GetBytes(algorithm.BlockSize / 8);
                algorithm.Padding = PaddingMode.PKCS7;
                algorithm.Mode = CipherMode.CBC;

                // 创建解密器
                using (var decryptor = algorithm.CreateDecryptor(algorithm.Key, algorithm.IV))
                using (var ms = new MemoryStream(cipherBytes, salt.Length, cipherBytes.Length - salt.Length))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// 生成盐值
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        static byte[] GenerateSalt(int size = 16)
        {
            var salt = new byte[size];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

    }
}
