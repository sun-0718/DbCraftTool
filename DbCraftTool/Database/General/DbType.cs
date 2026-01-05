 

namespace DbCraftTool.General
{
    /// <summary>
    /// 数据库类型
    /// </summary>
    public enum DbType
    {

        MYSQL,

        /// <summary>
        /// NuGet Microsoft.Data.SqlClient  
        /// </summary>
        SQLServer,

        PostgreSQL,

        /// <summary>
        /// 依赖 e_sqlite3 
        /// </summary>
        SQLite
    }
}
