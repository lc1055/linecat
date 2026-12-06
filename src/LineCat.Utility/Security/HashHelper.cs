using LineCat.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;

namespace LineCat.Utility.Security
{
    /// <summary>
    /// 字符串Hash操作类
    /// </summary>
    public static class HashHelper
    {
        /// <summary>
        /// 获取字符串的MD5哈希值，默认编码为<see cref="Encoding.UTF8"/>
        /// </summary>
        public static string GetMd5(string value, Encoding? encoding = null, int lower0_upper1 = 0)
        {
            Check.NotNullOrEmpty(value);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] bytes = encoding.GetBytes(value);
            return GetMd5(bytes, lower0_upper1);
        }

        /// <summary>
        /// 获取字节数组的MD5哈希值
        /// </summary>
        public static string GetMd5(byte[] bytes, int lower0_upper1 = 0)
        {
            Check.NotNull(bytes);

            MD5 hash = MD5.Create();
            bytes = hash.ComputeHash(bytes);

            if (lower0_upper1 == 0)
            {
                return _GetShaString(bytes).ToLower();
            }
            else if (lower0_upper1 == 1)
            {
                return _GetShaString(bytes).ToUpper();
            }
            return _GetShaString(bytes);
        }

        /// <summary>
        /// 获取字符串的SHA1哈希值，默认编码为<see cref="Encoding.UTF8"/>
        /// </summary>
        public static string GetSha1(string value, Encoding? encoding = null)
        {
            Check.NotNullOrEmpty(value);

            SHA1 hash = SHA1.Create();
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] bytes = hash.ComputeHash(encoding.GetBytes(value));

            return _GetShaString(bytes);
        }

        static string _GetShaString(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.AppendFormat("{0:x2}", b);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 获取字符串的Sha256哈希值，默认编码为<see cref="Encoding.UTF8"/>
        /// </summary>
        public static string GetSha256(string value, Encoding? encoding = null)
        {
            Check.NotNullOrEmpty(value);

            SHA256 hash = SHA256.Create();
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] bytes = hash.ComputeHash(encoding.GetBytes(value));

            return _GetShaString(bytes);
        }

        /// <summary>
        /// 获取字符串的Sha512哈希值，默认编码为<see cref="Encoding.UTF8"/>
        /// </summary>
        public static string GetSha512(string value, Encoding? encoding = null)
        {
            Check.NotNullOrEmpty(value);

            SHA512 hash = SHA512.Create();
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            byte[] bytes = hash.ComputeHash(encoding.GetBytes(value));
            
            return _GetShaString(bytes);
        }
    }
}
