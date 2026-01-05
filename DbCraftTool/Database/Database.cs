using Dapper;
using MySqlConnector;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq; 

namespace DbCraftTool
{
    /// <summary> 
    /// 数据库操作 CRUD
    /// </summary>
    public class Database 
    {

        /// <summary>
        /// 连接字符串
        /// </summary>
        public static string SQLConn = @"";

        /// <summary>
        /// 数据库类型
        /// </summary>
        public static General.DbType DbSQLType = General.DbType.MYSQL;

        public static Type SqlServerType = null;

        static IDbConnection dbConnection()
        {
            if (DbSQLType == General.DbType.SQLServer)
            {
                // data source=localhost;initial catalog=s1;user id=sa;password=123456;connection timeout=5 
                return (IDbConnection)TypeTool.InstantiationType(SqlServerType,SQLConn); 
            }
            else if (DbSQLType == General.DbType.PostgreSQL)
            {
                // "Host=localhost;Username=postgres;Password=123456;Database=s1;Pooling=true;Minimum Pool Size=5;Maximum Pool Size=20;Connection Idle Lifetime=300;";
                return new NpgsqlConnection(SQLConn);
            }
            else if (DbSQLType == General.DbType.SQLite)
            {
                // "Data Source=D:\eman_qita\1.db;Version=3;";
                return new SQLiteConnection(SQLConn);
            }
            // Database=s1;Data Source=localhost;Port=3306;User Id=root;Password=123456;SslMode = none;Charset=utf8;
            return new MySqlConnection(SQLConn);
        }


        /// <summary>
        /// 执行指定查询语句 sql
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <returns></returns>
        public static List<T> SelRunSQL<T>(string t1, object t2 = null)
        {
            using (IDbConnection connection = dbConnection())
            {
                var a1 = connection.Query<T>(t1, t2);
                if (a1 != null && a1.AsList().Count > 0)
                {
                    return a1.AsList();
                }
                return new List<T>();
            }
        }

        /// <summary>
        /// 执行指定增加/修改/删除 sql
        /// </summary> 
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <returns></returns>
        public static int ExRunSQL(string t1, object t2 = null)
        {
            using (IDbConnection connection = dbConnection())
            {

                return connection.Execute(t1, t2);
            }
        }



        /// <summary>
        /// 增加
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity">参数</param>
        /// <returns></returns>
        public static bool Add<T>(object entity = null)
        {
            using (IDbConnection connection = dbConnection())
            {
                DatabaseSQL.SetDbCraft(typeof(T));
                int query = connection.Execute(DatabaseSQL.Insert(), entity);

                if (query > 0)
                {
                    return true;
                }

                return false;
            }
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t1">条件参数</param>
        /// <param name="t2">条件</param>
        /// <returns></returns>
        public static bool Del<T>(object t1 = null, string t2 = "id = @id")
        {
            using (IDbConnection connection = dbConnection())
            {
                DatabaseSQL.SetDbCraft(typeof(T));
                int query = connection.Execute(DatabaseSQL.Delete(t2), t1);

                if (query > 0)
                {
                    return true;
                }

                return false;
            }
        }



        /// <summary>
        /// 修改
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t1">条件参数</param>
        /// <param name="t2">条件</param>
        /// <returns></returns>
        public static bool Update<T>(object t1 = null, string t2 = "id = @id")
        {
            using (IDbConnection connection = dbConnection())
            {
                DatabaseSQL.SetDbCraft(typeof(T));
                int query = connection.Execute(DatabaseSQL.Update(t2), t1);

                if (query > 0)
                {
                    return true;
                }

                return false;
            }
        }



        /// <summary>
        /// 查询
        /// </summary>
        /// <typeparam name="T">实体</typeparam> 
        /// <param name="t1">条件</param>
        /// <param name="t2">条件参数</param>
        /// <returns></returns>
        public static List<T> Select<T>(string t1 = "", object t2 = null)
        {
            using (IDbConnection connection = dbConnection())
            {
                DatabaseSQL.SetDbCraft(typeof(T));
                IEnumerable<T> query = connection.Query<T>(DatabaseSQL.Select(t1), t2);

                if (query != null && query.Any())
                {
                    return query.ToList();
                }

                return new List<T>();
            }
        }




        /// <summary>
        /// 事务操作
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t1">sql 集合</param>
        /// <param name="t2">值 集合</param>
        /// <returns></returns>
        public static int TranV1<T>(List<string> t1 = null, List<object> t2 = null)
        {
            var IRunNum = 0;

            IDbConnection conn = null;
            IDbTransaction trans = null;
            try
            {
                conn = dbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                trans = conn.BeginTransaction();

                if (t1 != null && t1.Count() > 0 && t2 != null && t2.Count() > 0)
                {
                    if (t1.Count() == t2.Count())
                    {
                        var d1 = 0;
                        foreach (var item in t1)
                        {
                            IRunNum += conn.Execute(item, t2[d1], trans);
                            d1++;
                        }
                    }
                }

                trans.Commit();
                trans.Dispose();
                conn.Close();
                conn.Dispose();
                return IRunNum;
            }
            catch (Exception ex)
            {
                if (trans != null)
                {
                    trans.Rollback();
                    trans.Dispose();
                }
                conn.Close();
                conn.Dispose();
                throw ex;
            }


        }




    }
}
