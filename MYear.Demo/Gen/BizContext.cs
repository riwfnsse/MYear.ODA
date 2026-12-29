using MYear.ODA;
using MYear.ODA.Cmd;
using MYear.ODA.Adapter; 

namespace MYear.ODA
{
    internal class Context : ODAContext
    {
        static Context()
        {
            // ODAContext执行每一条SQL语句后触发，可以做审计日志。
            ODAContext.OnSQLExecuted += (s, r) =>
            {
            };
        }
        public Context()
        {
            // 给ODAContext访问数据库，安装主适配器
            // To use another database, supply its connection string from a local
            // environment variable or secret store; never commit real credentials.

            this.DBAccess = new MYear.ODA.Adapter.SQLite2("Data Source=./MYEAR.db;Version=3;Pooling=true;Max Pool Size=100;");
            // ODACmd 生成DML事件，在事件中可以修改生产DML的参数,如：补充字段值，纵向分表，修改语句等。（SQLCmd的DML有用户编写，不会触事件）
            this.OnGenerateSql += (s, r) =>
            {
            };

            // ODAContext 下发DML事件，在事件中可以修改DML的执行等方式，如：读写分离
            this.OnIssueSql += (s, r) =>
            {
                /// 读写分离示例，查询SYS_USER表时，使用SQLite2数据库访问代理
                if (r.SqlParams.ScriptType == DMLType.Select && r.SqlParams.TableList.Contains("SYS_USER"))
                {
                    r.DBAccess = new SQLite2("Data Source=./MYEAR.db;Version=3;Pooling=true;Max Pool Size=100;");
                }
            };
        }
    }
    internal static class BizContext  
    {
        internal static Context GetContext()
		{
            return  new Context();
		}
        internal static SysDataDictionary SYS_DATA_DICTIONARY(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysDataDictionary>();
        }
        //internal static JoinCmd<SysDataDictionary> SYS_DATA_DICTIONARY(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysDataDictionary>();
        //}
        internal static SysResource SYS_RESOURCE(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysResource>();
        }
        //internal static JoinCmd<SysResource> SYS_RESOURCE(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysResource>();
        //}
        internal static SysRole SYS_ROLE(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysRole>();
        }
        //internal static JoinCmd<SysRole> SYS_ROLE(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysRole>();
        //}
        internal static SysRoleAuthorization SYS_ROLE_AUTHORIZATION(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysRoleAuthorization>();
        }
        //internal static JoinCmd<SysRoleAuthorization> SYS_ROLE_AUTHORIZATION(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysRoleAuthorization>();
        //}
        internal static SysUser SYS_USER(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysUser>();
        }
        //internal static JoinCmd<SysUser> SYS_USER(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysUser>();
        //}
        internal static SysUserAuthorization SYS_USER_AUTHORIZATION(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysUserAuthorization>();
        }
        //internal static JoinCmd<SysUserAuthorization> SYS_USER_AUTHORIZATION(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysUserAuthorization>();
        //}
        internal static SysUserRole SYS_USER_ROLE(this ODAContext Ctx)
        {
            return Ctx.GetCmd<SysUserRole>();
        }
        //internal static JoinCmd<SysUserRole> SYS_USER_ROLE(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<SysUserRole>();
        //}
        internal static VSysUserResource V_SYS_USER_RESOURCE(this ODAContext Ctx)
        {
            return Ctx.GetCmd<VSysUserResource>();
        }
        //internal static JoinCmd<VSysUserResource> V_SYS_USER_RESOURCE(this ODAContext Ctx)
        //{
        //    return Ctx.GetJoinCmd<VSysUserResource>();
        //}
    }
}
