using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DbCraftTool.GitHubUpdateIP
{
    /// <summary>
    /// GitHub  更新 IP
    /// </summary>
    public class GitHubUpdateIP
    {


        /// <summary>
        /// 读取文件的每一行 
        /// </summary>
        /// <param name="filePath">文件路径</param> 
        /// <returns>逐行内容的可枚举集合</returns>
        /// <exception cref="FileNotFoundException">文件不存在时抛出</exception>
        /// <exception cref="IOException">文件读取错误时抛出</exception>
        static IEnumerable<string> ReadLines(string filePath = "C:\\Windows\\System32\\drivers\\etc\\hosts")
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"文件不存在: {filePath}");
              
            foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
            {
                yield return line;
            }
        }


        /// <summary>
        /// 将字符串列表逐行写入文件
        /// </summary>
        /// <param name="lines">要写入的字符串列表</param>
        /// <param name="filePath">目标文件路径</param> 
        /// <param name="append">是否追加到文件（默认覆盖）</param>
        /// <exception cref="ArgumentNullException">lines为null时抛出</exception>
        /// <exception cref="IOException">文件写入失败时抛出</exception>
        static void WriteLinesToFile(
            List<string> lines,
            string filePath,
            bool append = false)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines), "列表不能为null"); 
            FileMode mode = append ? FileMode.Append : FileMode.Create; 
            try
            {
                using (FileStream fs = new FileStream(filePath, mode, FileAccess.Write, FileShare.Read))
                using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
                {
                    foreach (string line in lines)
                    {
                        writer.WriteLine(line); 
                    }
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"写入文件失败: {ex.Message}", ex);
            }
        }


        /// <summary>
        /// 更新IP
        /// </summary>
        /// <returns></returns>
        public static string UpdateGitHubIP(string com = "github.com", string filePath = "C:\\Windows\\System32\\drivers\\etc\\hosts")
        {
            try
            {
                var arr = ReadLines().ToList();
                var ips = StringTool.GetIpAddresses(com); 
                var arr2 = new List<string>();
                for (int i = 0; i < arr.Count; i++)
                {
                    if (arr[i].Contains(com)) continue;
                    arr2.Add(arr[i]);
                }
                arr2.AddRange(ips.Select(x =>
                {
                    return x + "              " + com;
                }));

                WriteLinesToFile(arr2, filePath);
                return "OK";
            }
            catch (Exception ex) { 
                return ex.Message; 
            }

        } 

    }
}
