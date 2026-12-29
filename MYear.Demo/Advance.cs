using MYear.ODA;
using MYear.ODA.Cmd;
using MYear.ODA.Model;
using System.Data;

namespace MYear.Demo
{
    public class Advance
    {

        [Demo(Demo = FuncType.Advance, MethodName = "TransactionSucc", MethodDescript = "成功事务")]
        public static object TransactionSuccess()
        {
            ODAContext ctx = BizContext.GetContext();
            var U1 = ctx.GetCmd<SysUser>();
            var U = ctx.GetCmd<SysUser>();
            string USER_ACCOUNT = Guid.NewGuid().ToString("N"); 
            U1.Insert(U.STATUS == "O",
                U1.USER_ACCOUNT == USER_ACCOUNT,
                   U1.CREATED_BY == "User1",
                   U1.LAST_UPDATED_BY == "User1",
                   U1.LAST_UPDATED_DATE == DateTime.Now,
                   U1.CREATED_DATE == DateTime.Now,
                   U1.USER_NAME == "TransactionSuccess, 无事务Insert",
                   U1.USER_PASSWORD == "123",
                   U1.FE_MALE == "M",
                   U1.FAIL_TIMES == 0,
                   U1.IS_LOCKED == "N");

            string USER_ACCOUNT1 = Guid.NewGuid().ToString("N");
            List<SYS_USER> data = null;
            ctx.BeginTransaction();
            
            try
            {
                ////成功事务
                U1.Insert(U.STATUS == "O",
                    U1.CREATED_BY == "User1", 
                    U1.LAST_UPDATED_BY == "事务里Insert，成功事务",
                    U1.LAST_UPDATED_DATE == DateTime.Now,
                    U1.CREATED_DATE == DateTime.Now,
                    U1.USER_ACCOUNT == USER_ACCOUNT1,
                    U1.USER_NAME == "事务里Insert，成功事务",
                    U1.USER_PASSWORD == "123", 
                    U1.FE_MALE == "M",
                    U1.FAIL_TIMES == 0,
                    U1.IS_LOCKED == "N");

                U.Where(U.USER_ACCOUNT == USER_ACCOUNT, 
                    U.IS_LOCKED == "N", 
                    U.STATUS == "O",
                    U.EMAIL_ADDR.IsNotNull)
                 .Update( U.USER_NAME == "TransactionSuccess  测试 Update", U.IS_LOCKED == "Y");


                data = U1.Where(U1.USER_NAME.ContainLeft("TransactionSuccess") & U1.CREATED_DATE > DateTime.Now.AddSeconds(-2)).SelectM();
                ctx.Commit();
            }
            catch
            {
                ctx.RollBack(); 
            } 
            return data;
        }

        [Demo(Demo = FuncType.Advance, MethodName = "TransactionFail", MethodDescript = "失败事务")]
        public static object TransactionFail()
        {
            ODAContext ctx = BizContext.GetContext();
            var U1 = ctx.GetCmd<SysUser>();
            var U = ctx.GetCmd<SysUser>();
            var SU = ctx.GetCmd<SysUser>();

            string USER_ACCOUNT = Guid.NewGuid().ToString("N"); 
            U1.Insert(U.STATUS == "O",
                U1.USER_ACCOUNT == USER_ACCOUNT,
                   U1.CREATED_BY == "User1",
                   U1.LAST_UPDATED_BY == "TransactionFail 无事务",
                   U1.LAST_UPDATED_DATE == DateTime.Now,
                   U1.CREATED_DATE == DateTime.Now,
                   U1.USER_NAME == "无事务Insert , " + USER_ACCOUNT,
                   U1.USER_PASSWORD == "123",
                   U1.FE_MALE == "M",
                   U1.FAIL_TIMES == 0,
                   U1.IS_LOCKED == "N");


            List<SYS_USER> data = null;
            ctx.BeginTransaction();
            try
            {
                string USER_ACCOUNT1 = Guid.NewGuid().ToString("N");
                ////失败事务
                U1.Insert(U1.STATUS == "O",
                    U1.CREATED_BY == "User1",
                    U1.LAST_UPDATED_BY == "User1",
                    U1.LAST_UPDATED_DATE == DateTime.Now,
                    U1.CREATED_DATE == DateTime.Now,
                    U1.USER_ACCOUNT == USER_ACCOUNT1,
                    U1.USER_NAME == "TransactionFail 事务中，能正常插入",
                    U1.USER_PASSWORD == "123",
                    U1.FE_MALE == "M",
                    U1.FAIL_TIMES == 0,
                    U1.IS_LOCKED == "N");

                ////失败事务
                U.Insert(U.STATUS == "O",
                    U.CREATED_BY == "User1",
                    U.LAST_UPDATED_BY == "User1",
                    U.LAST_UPDATED_DATE == DateTime.Now,
                    U.CREATED_DATE == DateTime.Now,
                    U.USER_ACCOUNT == USER_ACCOUNT,
                    U.USER_NAME == "TransactionFail 事务中，主键冲突失败",
                    U.USER_PASSWORD == "123",
                    U.FE_MALE == "M",
                    U.FAIL_TIMES == 0,
                    U.IS_LOCKED == "N");
                ctx.Commit();
            }
            catch
            {
                ctx.RollBack(); 
            }
            return data = SU.Where(SU.USER_NAME.ContainLeft("TransactionFail").And(U1.CREATED_DATE > DateTime.Now.AddSeconds(-2))).SelectM(); ;
        }

        [Demo(Demo = FuncType.Advance, MethodName = "ColumnJoin", MethodDescript = "字段连接")]
        public static object ColumnJoin()
        {
            ////字符串的连接，不同数据库的处理差异太大，ODA没有提供字符串连接的方法.
            ////但可以用户DataTable方法或通能过实体属性实现
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("COL_ID", typeof(string)));
            dt.Columns.Add(new DataColumn("COL_NUM", typeof(int)));
            dt.Columns.Add(new DataColumn("COL_TEST", typeof(string)));
            dt.Columns.Add(new DataColumn("COL_NUM2", typeof(int)));

            for (int i = 0; i < 100; i++) 
            {
                if(i%3==1)
                dt.Rows.Add(Guid.NewGuid().ToString("N").ToUpper(), i + 1, string.Format("this is {0} Rows", i + 1), null);
                else
                    dt.Rows.Add(Guid.NewGuid().ToString("N").ToUpper(), i + 1, string.Format("this is {0} Rows", i + 1), 1000);
            } 

            dt.Columns.Add("CONNECT_COL", typeof(string), "COL_ID+'  +  '+COL_TEST");
            dt.Columns.Add("ADD_COL", typeof(decimal), "COL_NUM+COL_NUM2");
            return dt;
        }

        [Demo(Demo = FuncType.Advance, MethodName = "ConvertModel", MethodDescript = "转List")]
        public static object ConvertModel()
        {
            DataTable data = new DataTable();
            data.Columns.Add(new DataColumn("ADDRESS"));
            data.Columns.Add(new DataColumn("CREATED_BY"));
            data.Columns.Add(new DataColumn("CREATED_DATE", typeof(DateTime)));
            data.Columns.Add(new DataColumn("EMAIL_ADDR"));
            data.Columns.Add(new DataColumn("LAST_UPDATED_BY"));
            data.Columns.Add(new DataColumn("LAST_UPDATED_DATE", typeof(DateTime)));
            data.Columns.Add(new DataColumn("FAIL_TIMES", typeof(decimal)));
            data.Columns.Add(new DataColumn("STATUS"));
            data.Columns.Add(new DataColumn("DUMMY"));
            data.Columns.Add(new DataColumn("USER_ACCOUNT"));
            data.Columns.Add(new DataColumn("USER_NAME"));
            data.Columns.Add(new DataColumn("USER_PASSWORD"));
            data.Columns.Add(new DataColumn("IS_LOCKED"));

            for (int i = 0; i < 10000; i++)
            {
                object[] dr = new object[]
                {
                    "自由国度",
                    "User1" ,
                    DateTime.Now,
                    "riwfnsse@163.com",
                    "User1" ,
                    DateTime.Now,
                    0,
                    "O",
                     "Dummy",
                    "ImportUser" + i.ToString(),
                    "导入的用户" + i.ToString(),
                    "123",
                    "N"
                };
                data.Rows.Add(dr);
            }
            List<SYS_USER> DataList = ODADataReader.ConvertToList<SYS_USER>(data); 
            return DataList;
        }

        /// <summary>
        /// 自定义SQL
        /// </summary>
        /// <returns></returns>
        [Demo(Demo = FuncType.Advance, MethodName = "UserSQL", MethodDescript = "自定义SQL")]
        public static object UserSQL()
        {
            ///如果SQL语可以重复使用，或者为有程序更规范，推荐派生 ODACmd 类重写SQL生成方法
            ODAContext ctx = BizContext.GetContext();
            var sql = ctx.GetCmd<SQLCmd>();
            var data = sql.Select("SELECT * FROM SYS_USER WHERE USER_ACCOUNT = @T1",  ODAParameter.CreateParam("@T1","User1"));

            var data1 = sql.Select<DataColumn>(0, 100, "SELECT * FROM SYS_USER WHERE USER_ACCOUNT = @T1","", ODAParameter.CreateParam("@T1", "User1"));
            return data;
        }

        /// <summary>
        /// 自定义SQL
        /// </summary>
        /// <returns></returns>
        [Demo(Demo = FuncType.Advance, MethodName = "Procedure", MethodDescript = "自定义存储过程")]
        public static object Procedure()
        {
            ///如果SQL语可以重复使用，或者为有程序更规范，推荐派生 ODACmd 类 重写SQL生成方法
            ODAContext ctx = BizContext.GetContext();
            var sql = ctx.GetCmd<SQLCmd>();
            var data = sql.Procedure("");
            return data;
        }

       
        [Demo(Demo = FuncType.Advance, MethodName = "RecommendProcedure", MethodDescript = "自定义存储过程")]
        public static object RecommendProcedure()
        {
            /// 推荐派生 ODACmd 类 重写SQL生成方法
            ODAContext ctx = BizContext.GetContext();
            var sql = ctx.GetCmd<SQLCmd>();
            var data = sql.Procedure("");
            return data;
        }
    } 
}
