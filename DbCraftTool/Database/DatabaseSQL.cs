using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection; 

namespace DbCraftTool
{
    /// <summary> 
    /// SQL 生成
    /// </summary>
    public class DatabaseSQL
    { 

        /// <summary>
        /// 表名
        /// </summary>
        private static string _tableName;

        /// <summary>
        /// 所有属性
        /// </summary>
        private static List<PropertyInfo> _properties;

        /// <summary>
        /// 用于插入的属性
        /// </summary>
        private static List<PropertyInfo> _insertProperties;

        /// <summary>
        /// 生成sql前需要设置Type
        /// </summary>
        /// <param name="t"></param>
        public static void SetDbCraft(Type t)
        {
            // 获取表名
            var tableAttr = t.GetCustomAttribute<DbCraftTool.General.DbCraftTableAttribute>();
            _tableName = tableAttr != null ? tableAttr.Name : t.Name;

            // 获取所有属性，排除标记为IgnoreField的属性
            _properties = t.GetProperties()
                .Where(p => p.GetCustomAttribute<DbCraftTool.General.DbCraftIgnoreFieldAttribute>() == null)
                .ToList();

            // 获取用于插入的属性（排除自增ID等）
            _insertProperties = _properties
                .Where(p => p.Name.ToLower() != "id" || p.PropertyType != typeof(int))
                .ToList();
        }

        /// <summary>
        /// MySQL 创建表
        /// </summary>
        /// <returns></returns>
        public static string CreateTableMySQL()
        {
            var columns = new List<string>();

            foreach (var prop in _properties)
            {
                string columnType = "TEXT";

                // 跳过非标量属性和导航属性
                if (!prop.PropertyType.IsValueType && prop.PropertyType != typeof(string))
                    continue;

                if (prop.PropertyType == typeof(string)) columnType = "VARCHAR(255)";
                if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?)) columnType = "INT";
                if (prop.PropertyType == typeof(long) || prop.PropertyType == typeof(long?)) columnType = "BIGINT";
                if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?)) columnType = "DECIMAL(18,2)";
                if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?)) columnType = "DATETIME";
                if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?)) columnType = "TINYINT(1)";
                if (prop.PropertyType == typeof(Guid) || prop.PropertyType == typeof(Guid?)) columnType = "CHAR(36)";


                // 处理可空类型（如 int? → INT NULL）
                if (Nullable.GetUnderlyingType(prop.PropertyType) != null && prop.PropertyType != typeof(string))
                {
                    columnType += " NULL";
                }
                else
                {
                    columnType += " NOT NULL";
                }

                // 如果是Id字段且是int类型，设置为主键
                string columnDefinition = $"{prop.Name} {columnType}";
                if (prop.Name.ToLower() == "id" && prop.PropertyType == typeof(int))
                {
                    columnDefinition += " AUTO_INCREMENT PRIMARY KEY";
                }
                columns.Add(columnDefinition);
            }

            string sql = $"CREATE TABLE {_tableName} ({string.Join(", ", columns)})";

            return sql;
        }
        /// <summary>
        /// SQLServer 创建表
        /// </summary>
        /// <returns></returns>
        public static string CreateTableSQLServer()
        {
            var columns = new List<string>();

            foreach (var prop in _properties)
            {
                string columnType;

                if (prop.PropertyType == typeof(int))
                    columnType = "INT";
                else if (prop.PropertyType == typeof(string))
                    columnType = "NVARCHAR(MAX)";
                else if (prop.PropertyType == typeof(DateTime))
                    columnType = "DATETIME";
                else if (prop.PropertyType == typeof(bool))
                    columnType = "BIT";
                else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(double) || prop.PropertyType == typeof(float))
                    columnType = "DECIMAL(18,2)";
                else
                    columnType = "NVARCHAR(MAX)"; // 默认类型

                // 如果是Id字段且是int类型，设置为主键
                string columnDefinition = $"{prop.Name} {columnType}";
                if (prop.Name.ToLower() == "id" && prop.PropertyType == typeof(int))
                {
                    columnDefinition += " PRIMARY KEY IDENTITY(1,1)";
                }

                columns.Add(columnDefinition);
            }

            string sql = $"CREATE TABLE {_tableName} ({string.Join(", ", columns)})";

            return sql;
        }


        /// <summary>
        /// 插入数据
        /// </summary>
        /// <returns></returns>
        public static string Insert()
        {
            var columns = new List<string>();
            var values = new List<string>();

            foreach (var prop in _insertProperties)
            {
                var paramName = $"@{prop.Name}";
                columns.Add(prop.Name);
                values.Add(paramName);
            }

            string sql = string.Format($"INSERT INTO {_tableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)}); ");

            return sql;
        }

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="t1">默认值  id = @id</param>
        /// <returns></returns>
        public static string Update(string t1 = "id = @id")
        {
            var sets = new List<string>();


            foreach (var prop in _properties)
            {
                var paramName = $"@{prop.Name}";
                sets.Add($"{prop.Name} = {paramName}");
            }

            string sql = string.Format($"UPDATE {_tableName} SET {string.Join(", ", sets)} WHERE {(string.IsNullOrEmpty(t1) ? "id = @id" : t1)}");

            return sql;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="t1">默认值  id = @id</param>
        /// <returns></returns>
        public static string Delete(string t1 = "id = @id")
        {
            string sql = string.Format($"DELETE FROM {_tableName} WHERE {(string.IsNullOrEmpty(t1) ? "id = @id" : t1)}");

            return sql;
        }



        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="t1">默认值 ""</param>
        /// <returns></returns>
        public static string Select(string t1 = "")
        {
            var sets = new List<string>();

            foreach (var prop in _properties)
            {
                sets.Add($"{prop.Name}");
            }

            string sql = string.Format($"SELECT {string.Join(", ", sets)} FROM {_tableName} {(string.IsNullOrEmpty(t1) ? "" : (" where " + t1))}");

            return sql;
        }


    }
}
