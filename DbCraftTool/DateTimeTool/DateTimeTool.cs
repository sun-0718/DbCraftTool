using System; 

namespace DbCraftTool
{
    /// <summary>
    /// DateTime 工具类
    /// </summary>
    public class DateTimeTool
    {
        /// <summary>
        /// 计算差  s
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static int DateTimeSecondDifference(DateTime startTime, DateTime endTime)
        {
            TimeSpan difference = endTime - startTime;
            int seconds = (int)difference.TotalSeconds;
            return seconds;
        }

        /// <summary>
        /// 获取与当前日期相差多少天
        /// </summary>
        /// <param name="otherTime"></param>
        /// <param name="t">默认当前时间</param>
        /// <returns></returns>
        public static double DateTimeDaysDifference(DateTime otherTime, DateTime? t = null)
        {
            DateTime currentTime = t.HasValue?(DateTime)t:DateTime.Now;
            TimeSpan timeSpan = currentTime.Subtract(otherTime);
            double daysDifference = timeSpan.TotalDays;
            return daysDifference;
        }
        /// <summary>
        /// 获取当前时间戳（Unix时间戳）  
        /// </summary>
        /// <returns></returns>
        public static long DateTimeCurrentUnixTimestamp()
        {
            DateTimeOffset offset = DateTimeOffset.UtcNow;
            return Convert.ToInt64((offset - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);
        }

        /// <summary>
        /// 将Unix时间戳转换为DateTime 
        /// </summary>
        /// <param name="unixTimestamp"></param>
        /// <returns></returns>
        public static DateTime DateTimeUnixTimestampToDateTime(long unixTimestamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimestamp).ToLocalTime();
            return dateTime;
        }
    }
}
