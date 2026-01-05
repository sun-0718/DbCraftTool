using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DbCraftTool
{
    /// <summary>
    /// 字符串工具类
    /// </summary>
    public class StringTool
    {




        /// <summary>
        ///  MD5加密方法  
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string StringMD5Hash(string input)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sBuilder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }
                return sBuilder.ToString();
            }
        }

        /// <summary>
        /// 判断当前字符串与MD5加密后的字符串是否一致的方法
        /// </summary>
        /// <param name="input">未加密字符串</param>
        /// <param name="storedHash">加密字符串</param>
        /// <returns></returns>
        public static bool StringIsMD5Hash(string input, string storedHash)
        {
            string computedHash = StringMD5Hash(input);
            return computedHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }


        /// <summary>
        /// 判断字符串是否包含大小写字母和数字，且长度大于7 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool StringIsValid(string input)
        {
            if (input == null || input.Length <= 7)
            {
                return false;
            }
            bool hasUpper = input.Any(char.IsUpper);
            bool hasLower = input.Any(char.IsLower);
            bool hasDigit = input.Any(char.IsDigit);
            return hasUpper && hasLower && hasDigit;
        }

        /// <summary>
        /// 判断字符串是否为url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool StringIsValidUrl(string url)
        {
            // 如果字符串为空或只包含空白字符，则返回false  
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            Regex UrlRegex = new Regex(@"^http://(\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}):(\d{1,5})$", RegexOptions.IgnoreCase);

            return UrlRegex.IsMatch(url);
        }


        /// <summary>
        /// 判断字符串是否为url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool StringIsPossibleUrlWithIpAndPort(string url)
        {
            // 如果字符串为空或只包含空白字符，则返回false  
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            Regex UrlRegex = new Regex(@"^(http(?:s)?://)?(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?))(?::\d+)?(/[\w ./-]*)?$");
            return UrlRegex.IsMatch(url);
        }
        /// <summary>
        /// 匹配IPv4地址
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool StringIsValidIPv4(string ip)
        {
            // 如果字符串为空或只包含空白字符，则返回false  
            if (string.IsNullOrWhiteSpace(ip))
            {
                return false;
            }
            Regex Ipv4Regex = new Regex(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$");
            return Ipv4Regex.IsMatch(ip);
        }


        /// <summary>
        /// 判断字符串是否为路径
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool StringIsValidPath(string path)
        {
            try
            {
                // 检查路径是否为null或空
                if (string.IsNullOrWhiteSpace(path))
                    return false;

                // 检查路径是否包含无效字符
                if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                    return false;

                // 尝试获取完整路径（会验证路径格式）
                string fullPath = Path.GetFullPath(path);

                // 可选：检查路径是否过长（Windows最大路径通常为260字符）
                if (fullPath.Length > 260)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 截取字符串前缀为数字(包含小数点)
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static decimal GetNumbersAtStart(string input)
        {
            string pattern = @"(-?(?:\d+(\.\d*)?|\.\d+))";
            Match match = Regex.Match(input, pattern);
            return match.Success ? decimal.Parse(match.Value) : 0;
        }

        /// <summary>
        /// 判断ip是否通讯
        /// </summary>
        /// <param name="ipAddress">http://199.1.1.1:8080/api</param>
        /// <returns></returns>
        public static bool CanPingIp(string ipAddress)
        {
            List<string> hsotport = ExtractIpAndPortFromUrl(ipAddress);
            var pinger = new Ping();
            try
            {
                PingReply reply = pinger.Send(hsotport[0]);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取ip 端口
        /// </summary> 
        private static List<string> ExtractIpAndPortFromUrl(string url)
        {
            Uri uri = new Uri(url);
            string host = uri.Host; // 获取主机名（IP地址或域名）  
            int port = uri.Port; // 获取端口号，如果没有指定端口，默认为80  

            // 如果端口是默认的HTTP端口（80）或HTTPS端口（443），并且URL中没有显式指定端口，则返回-1  
            if ((uri.Scheme == Uri.UriSchemeHttp && port == 80) || (uri.Scheme == Uri.UriSchemeHttps && port == 443))
            {
                port = -1; // 表示端口未显式指定  
            }

            return new List<string>() { host, port.ToString() };
        }



        /// <summary>
        /// 异步解析域名到 IP 地址（返回字符串数组，包含 IPv4/IPv6）
        /// </summary>
        /// <param name="domain">要解析的域名（例如 "example.com"）</param>
        /// <returns>IP 地址字符串数组</returns>
        static async Task<string[]> GetIpAddressesAsync(string domain)
        {
            try
            {
                var addresses = await Dns.GetHostAddressesAsync(domain).ConfigureAwait(false);
                return addresses.Select(a => a.ToString()).ToArray();
            }
            catch (Exception)
            {
                return Array.Empty<string>();
            }
        }
        public static string[] GetIpAddresses(string domain)
        {
            return GetIpAddressesAsync(domain).GetAwaiter().GetResult();
        }  

    }
}
