using DbCraftTool.DbCraftDocument.PDF;
using DbCraftTool.Vo;
using System; 
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.Protocols;
using System.Linq;
using System.Net; 
using System.Runtime.InteropServices;
namespace DbCraftTool
{
    /// <summary>
    /// 域控功能
    /// </summary>
    public class DomainController
    {
        public static DomainControllerVo WinYK(DomainControllerVo yKCls)
        {
            var version = RuntimeInformation.FrameworkDescription;
            if (version.Contains(".NET Framework"))
            {
                return WinYK_NETFramework(yKCls);
            }
            else if (version.Contains(".NET"))
            {
                return WinYK_NET(yKCls);
            }
            return null;
        }

        private static DomainControllerVo WinYK_NETFramework(DomainControllerVo yKCls)
        {

            using (PrincipalContext context = new PrincipalContext(ContextType.Domain, yKCls.YKName))
            {

                bool isValid = context.ValidateCredentials(yKCls.UserName, yKCls.PassWord);

                if (isValid)
                {
                    List<string> list = new List<string>();

                    Principal accountInfo = Principal.FindByIdentity(context, yKCls.UserName);

                    yKCls.IsLogin = true;

                    if (accountInfo.GetGroups() != null)
                    {
                        if (yKCls.YKRoleList == null || yKCls.YKRoleList.Count() < 1)
                        {
                            list = new List<string>();
                        }
                        else
                        {
                            foreach (var item in accountInfo.GetGroups())
                            {
                                List<string> list2 = yKCls.YKRoleList.Where((string x) => item.SamAccountName.Contains(x)).ToList();
                                if (list2.Count() > 0)
                                {
                                    list.Add(list2[0]);
                                }
                            }
                        }
                        if (list.Count() > 0)
                        {
                            yKCls.RoleName = string.Join(",", list.Select(x=> yKCls.RoleList[x]));
                        }
                        else
                        {
                            // 无权限
                            yKCls.RoleName = "";
                        }
                    }
                    else
                    {
                        // 无权限
                        yKCls.RoleName = "";
                    }

                }
                else
                {
                    // 域控登录失败
                    yKCls.RoleName = "";
                    yKCls.IsLogin = false;
                }

                return yKCls;
            }
        }

        private static DomainControllerVo WinYK_NET(DomainControllerVo yKCls)
        {
            try
            {
                // 1. 构建 LDAP 连接
                var ldapUri = $"LDAP://{yKCls.YKName}";
                var credential = new NetworkCredential(yKCls.UserName, yKCls.PassWord);
                var serverId = new LdapDirectoryIdentifier(yKCls.YKName);

                using (var connection = new LdapConnection(serverId, credential))
                {
                    connection.AuthType = AuthType.Basic; // 使用基本认证
                    connection.Bind(); // 验证凭据

                    yKCls.IsLogin = true;

                    // 2. 查询用户所属组（memberOf）
                    var searchFilter = $"(&(objectClass=user)(sAMAccountName={yKCls.UserName}))";
                    var searchRequest = new SearchRequest(
                        ldapUri,
                        searchFilter,
                        SearchScope.Subtree,
                        new[] { "memberOf" } // 只查询 memberOf 属性
                    );

                    var response = (SearchResponse)connection.SendRequest(searchRequest);
                    var userEntry = response.Entries[0];

                    // 3. 解析用户所属组
                    var roles = new List<string>();
                    foreach (var groupDn in userEntry.Attributes["memberOf"].GetValues(typeof(string)))
                    {
                        // 提取 CN=GroupName 部分
                        var groupName = groupDn.ToString().Split(',')[0].Replace("CN=", "").Trim();

                        // 检查是否匹配预定义的域角色列表
                        if (yKCls.YKRoleList?.Any(x => groupName.Contains(x)) == true)
                        {
                            var matchedRole = yKCls.YKRoleList.First(x => groupName.Contains(x));
                            if (yKCls.RoleList.TryGetValue(matchedRole, out var roleDisplayName))
                                roles.Add(roleDisplayName);
                        }
                    }

                    yKCls.RoleName = roles.Count > 0 ? string.Join(",", roles) : "";
                }
            }
            catch (LdapException ex) when (ex.ErrorCode == 49) // 无效凭据
            {
                yKCls.IsLogin = false;
                yKCls.RoleName = "";
            }
            catch (Exception)
            {
                yKCls.IsLogin = false;
                yKCls.RoleName = "";
            }

            return yKCls;
        }





    }
}
