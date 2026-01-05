using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace DbCraftTool
{
    /// <summary>
    /// HTTP操作类
    /// </summary>
    public class HTTP
    {

        /// <summary>
        /// HTTP
        /// </summary>
        /// <param name="url">URL</param>
        /// <param name="method">请求方式</param>
        /// <param name="body">参数</param>
        /// <param name="contenttype">传输类型 默认 application/json</param>
        /// <param name="Headers">请求头</param>
        /// <param name="ISRemoveAE">Remove Accept-Encoding</param>
        /// <returns></returns>
        public static T HttpRequest<T>(string url, string method = "GET", string body = "", string contenttype = "", Dictionary<string,string> Headers = null,bool ISRemoveAE = false) where T : class
        {
            try
            {
                Encoding encoding = Encoding.UTF8;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = method;

                request.ContentType = string.IsNullOrEmpty(contenttype) ? "application/json" : contenttype;

                if (Headers!=null && Headers.Count > 0){
                    foreach (var item in Headers)
                    {
                        request.Headers.Add(item.Key, item.Value);
                    }
                }
                if(ISRemoveAE) request.Headers.Remove("Accept-Encoding");

                if (!string.IsNullOrEmpty(body))
                {
                    byte[] buffer = encoding.GetBytes(body);
                    request.ContentLength = buffer.Length;
                    request.GetRequestStream().Write(buffer, 0, buffer.Length);
                }
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                { 
                    return JSON.DeserializeJsonToObject<T>(reader.ReadToEnd());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
