using MYear.ODA;
using MYear.ODA.Cmd;
using MYear.ODA.Model;

namespace MYear.Demo
{
    public class LambdaExpress
    {
        [Demo(Demo = FuncType.Lambda, MethodName = "Lambda", MethodDescript = "Lambda语法支持")]
        public static object Lambda()
        {
            ///Lambda语法支持最多九个表连接查询
            int total = 0;
            var data = new Context().From<SysUser>()
                .InnerJoin<SysUserRole>((u, ur) => u.USER_ACCOUNT == ur.USER_ACCOUNT & ur.STATUS == "O")
                 .InnerJoin<SysRole>((u, ur, r) => ur.ROLE_CODE == r.ROLE_CODE & r.STATUS == "O")
                 .InnerJoin<SysRoleAuthorization>((u, ur, r, ra) => r.ROLE_CODE == ra.ROLE_CODE & ra.IS_FORBIDDEN == "O" & ra.STATUS == "O")
                 .Where((u, ur, r, ra) => u.STATUS == "O" & (r.ROLE_CODE == "Administrator" | r.ROLE_CODE == "Admin") & u.IS_LOCKED == "N")
                 .Groupby((u, ur, r, ra) => [r.ROLE_CODE, u.USER_ACCOUNT])
                 .Having((u, ur, r, ra) => ra.RESOURCE_ID.Count > 10)
                 .OrderbyAsc((u, ur, r, ra) => [ra.RESOURCE_ID.Count])
                 .Select(0, 20, out total, (u, ur, r, ra) => [r.ROLE_CODE, u.USER_ACCOUNT, ra.RESOURCE_ID.Count.As("ResourceCount")]);
            return data;
        }

        [Demo(Demo = FuncType.Lambda, MethodName = "Select", MethodDescript = "简单内连接语法支持")]
        public static object Select()
        {
            ///Lambda语法支持最多九个表连接查询
            int total = 0;
            var data = BizContext.GetContext().From<SysUser, SysUserRole, SysRole, SysRoleAuthorization>()
                 .Where((u, ur, r, ra) => u.USER_ACCOUNT == ur.USER_ACCOUNT & ur.STATUS == "O"
                 & (ur.ROLE_CODE == r.ROLE_CODE | r.STATUS == "O")
                 & r.ROLE_CODE == ra.ROLE_CODE & ra.IS_FORBIDDEN == "O" & ra.STATUS == "O"
                 & u.STATUS == "O" & (r.ROLE_CODE == "Administrator" | r.ROLE_CODE == "Admin") & u.IS_LOCKED == "N")
                 .Groupby((u, ur, r, ra) => new[] { r.ROLE_CODE, u.USER_ACCOUNT })
                 .Having((u, ur, r, ra) => ra.RESOURCE_ID.Count > 10)
                 .OrderbyAsc((u, ur, r, ra) => new[] { ra.RESOURCE_ID.Count })
                 .Select(0, 20, out total, (u, ur, r, ra) => new[] { r.ROLE_CODE, u.USER_ACCOUNT, ra.RESOURCE_ID.Count.As("ResourceCount") });
            return data;
        }

        [Demo(Demo = FuncType.Lambda, MethodName = "Insert", MethodDescript = "Insert 语句")]
        public static object Insert()
        {
            var USER_ACCOUNT1 = Guid.NewGuid().ToString("N");
            new Context().From<SysRole>().Insert(r => [r.ROLE_CODE == "USER_ACCOUNT1",
                r.ROLE_NAME == "系统角色",
                r.ROLE_DESC, r.CREATED_BY == "Insert",
                r.LAST_UPDATED_BY == "Insert",
                r.STATUS == "O",
                r.LAST_UPDATED_DATE == DateTime.Now,
                r.CREATED_DATE == DateTime.Now]);


            return new Context().From<SysRole>().Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-1));
        }


        [Demo(Demo = FuncType.Lambda, MethodName = "Update", MethodDescript = "Insert 语句")]
        public static object Update()
        {
            new Context().From<SysRole>()
                .Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-30))
                .Update(r => [r.LAST_UPDATED_BY == "update", r.ROLE_NAME == "Update系统角色", r.CREATED_DATE == DateTime.Now]);
            return new Context().From<SysRole>().Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-1)).Select<SYS_ROLE>(f=>[f.AllColumn]);
        }



        [Demo(Demo = FuncType.Lambda, MethodName = "Delete", MethodDescript = "Delete 语句")]
        public static object Delete()
        {
            new Context().From<SysRole>()
                .Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-30))
                .Delete();

            return new Context().From<SysRole>().Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-1)).Select<SYS_ROLE>(f => [f.AllColumn]);
        }

        [Demo(Demo = FuncType.Lambda, MethodName = "Transaction", MethodDescript = "事务")]
        public static object Transaction()
        {
            Context ctx = BizContext.GetContext();
            List<SYS_ROLE> data = null;
            ctx.BeginTransaction();
            try
            {
                var USER_ACCOUNT1 = Guid.NewGuid().ToString("N");
                ////成功事务
                ctx.From<SysUser>().Insert(U1 => [
                U1.STATUS == "O",
                    U1.CREATED_BY == "User1",
                    U1.LAST_UPDATED_BY == "事务里Insert，成功事务",
                    U1.LAST_UPDATED_DATE == DateTime.Now,
                    U1.CREATED_DATE == DateTime.Now,
                    U1.USER_ACCOUNT == USER_ACCOUNT1,
                    U1.USER_NAME == "事务里Insert，成功事务",
                    U1.USER_PASSWORD == "123",
                    U1.FE_MALE == "M",
                    U1.FAIL_TIMES == 0,
                    U1.IS_LOCKED == "N"]);

                ctx.From<SysUser>().Where(U =>
                U.USER_ACCOUNT == USER_ACCOUNT1
                & U.IS_LOCKED == "N"
                & U.STATUS == "O"
                & U.EMAIL_ADDR.IsNotNull)
                 .Update(U => [U.USER_NAME == "TransactionSuccess  测试 Update", U.IS_LOCKED == "Y"]);
                data = ctx.From<SysUser>().Where(U1 => U1.USER_NAME.ContainLeft("TransactionSuccess") & U1.CREATED_DATE > DateTime.Now.AddSeconds(-2)).Select<SYS_ROLE>(R => [R.AllColumn]);
                ctx.Commit();
            }
            catch
            {
                ctx.RollBack();
            }
            return data;
        }
    }
}
