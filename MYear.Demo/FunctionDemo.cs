using MYear.ODA;
using System.Security.Cryptography;
using System.Text;

namespace MYear.Demo
{
    public class FunctionDemo
    {
        [Demo(Demo = FuncType.Function, MethodName = "Function", MethodDescript = " 数据库函数")]
        public static object Function()
        {
            ///ODA提供数据库常用的通用系统函数：MAX, MIN,  COUNT, SUM, AVG, LENGTH, LTRIM, RTRIM, TRIM, ASCII, UPPER,  LOWER 
            ///这些函数由字段直接带出，如：USER_ACCOUNT.Count
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                .Groupby(U.USER_ACCOUNT)
                 .Select(U.Function.Count.As("CountAll"), U.USER_ACCOUNT.Count.As("CountOne"), U.USER_ACCOUNT.Upper.As("UPPER_ACC"), U.USER_ACCOUNT.Trim.Ltrim.As("TRIM_ACC"));
            return data;
        }
        [Demo(Demo = FuncType.Function, MethodName = "Express ", MethodDescript = "表达式")]
        public static object Express()
        {
            ////Express方法, 用户可在 SELECT 字段中注入自定义的一段SQL脚本。
            ////因为ODA 的表达式,是应用者注入的一段SQL语句，所以SQL注入的风险及是否可以跨数据库，就用开发者掌握了。
            ODAParameter p1 = new ODAParameter() { ColumnName = "Params1", DBDataType = ODAdbType.OVarchar, Direction = System.Data.ParameterDirection.Input, ParamsName = ODAParameter.ODAParamsMark + "Params1", ParamsValue = "我是第一个参数的值", Size = 2000 };
            ODAParameter p2 = new ODAParameter() { ColumnName = "Params2", DBDataType = ODAdbType.OVarchar, Direction = System.Data.ParameterDirection.Input, ParamsName = ODAParameter.ODAParamsMark + "Params2", ParamsValue = "这是SQL语句注入", Size = 2000 };
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.Function.Express("1+1").As("COMPUTED"),
                 U.Function.Express(" null ").As("NULL_COLUMN"), 
                 U.Function.Express(" 'Function( + " + ODAParameter.ODAParamsMark + "Params1, " + ODAParameter.ODAParamsMark + "Params2)' ", p1, p2).As("SQL_Injection"));
            return data;
        }

        [Demo(Demo = FuncType.Function, MethodName = "VisualColumn", MethodDescript = "虚拟字段、临时字段")]
        public static object VisualColumn()
        {
            ///VisualColumn 方法是对 Express 方法的再次封装，为应用提供方便，免出数据转换麻烦、避免SQL注入风险、保证数据库通用。
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.Function.VisualColumn("HELLO , I am MYear software").As("STRING_COLUMN"), U.Function.VisualColumn(DateTime.Now).As("APPLICATION_DATETIME"), U.Function.VisualColumn(0).As("DIGIT_COLUMN"));
            return data;
        }
        [Demo(Demo = FuncType.Function, MethodName = "UserDefined ", MethodDescript = "用户自定义的函数")]
        public static object UserDefined()
        {
            ///CreateFunc 方法,用可在 SELECT 字段中加入自定义的数据库函数，但不同的数据库对调用自定义函数的方法差异太大，ODA无法将其统一。
            ///所以若要ODA Function.CreateFunc方法也要以跨数据库，则需要在创建数据库时，特殊处理数据库的schema,user,dbowner,database等对象的名称。 
            ODAContext ctx = BizContext.GetContext();
            var RS = ctx.SYS_RESOURCE();
            object data = RS.Where(RS.STATUS == "O",RS.RESOURCE_TYPE =="MENU") 
                 .Select(RS.AllColumn,RS.Function.CreateFunc("dbo.GET_RESOURCE_PATH", RS.ID).As("RESOURCE_PATH"));
            return data;
        }

        [Demo(Demo = FuncType.Function, MethodName = "CaseWhen", MethodDescript = "数据转内容转换CaseWhen")]
        public static object CaseWhen()
        {
            ////SQL 语句： case when  条件 then  值 when 条件 then 值 else 默认值 end 
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();

            Dictionary<ODAColumns, object> Addr = new Dictionary<ODAColumns, object>();
            Addr.Add(U.ADDRESS.IsNull, "无用户地址数据...");
            Addr.Add(U.ADDRESS.Like("%公安局%"), "被抓了?");

            Dictionary<ODAColumns, object> phone = new Dictionary<ODAColumns, object>();
            phone.Add(U.PHONE_NO.IsNull, "这个家伙很懒什么都没有留下");
            phone.Add(U.PHONE_NO == "110", "小贼快跑");
            phone.Add(U.ADDRESS.NotLike("%公安局%"), "被抓了?");

            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.Function.CaseWhen(Addr, U.ADDRESS).As("ADDRESS"), U.Function.CaseWhen(phone, "110").As("PHONE_NO"));
            return data;
        }


        [Demo(Demo = FuncType.Function, MethodName = "CaseWhenExt", MethodDescript = "数据转内容转换CaseWhen扩展写法")]
        public static object CaseWhenExt()
        {
            ////SQL 语句： case when  条件 then  值 when 条件 then 值 else 默认值 end 
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();

            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.CaseWhen(U.ADDRESS.IsNull).Then("无用户地址数据..")
                 .When(U.ADDRESS.Like("%公安局%")).Then("被抓了?")
                 .Else(U.ADDRESS).End().As("ADDRESS"),
                 U.CaseWhen(U.PHONE_NO.IsNull).Then("这个家伙很懒什么都没有留下")
                 .When(U.PHONE_NO == "110").Then("小贼快跑")
                 .When(U.ADDRESS.NotLike("%公安局%")).Then("被抓了?")
                 .Else(U.ADDRESS).End().As("PHONE_NO"));
            return data;
        }


        [Demo(Demo = FuncType.Function, MethodName = "NullDefault", MethodDescript = "空值转换")]
        public static object NullDefault()
        {
            ///NullDefault 是对CaseWhen方法的再次封装，以方便应用
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.Function.NullDefault(U.ADDRESS, "无用户地址数据...").As("ADDRESS"), U.Function.NullDefault(U.PHONE_NO,110).As("PHONE_NO"));
            return data;
        }


        [Demo(Demo = FuncType.Function, MethodName = "NullDefaultExt", MethodDescript = "空值转换")]
        public static object NullDefaultExt()
        {
            ///NullDefault 是对CaseWhen方法的再次封装，以方便应用
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.ADDRESS.NullDefault("无用户地址数据...").As("ADDRESS"), U.PHONE_NO.NullDefault(110).As("PHONE_NO"));
            return data;
        }

        [Demo(Demo = FuncType.Function, MethodName = "Case", MethodDescript = "数据转内容转换Case")]
        public static object Case()
        {
            ////SQL 语句： case 字段 when  对比值 then 值 when 对比值 then 值 else 默认值 end 
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER();

            Dictionary<object, object> Addr = new Dictionary<object, object>();
            Addr.Add(U.Function.Express(" NULL "), "无用户地址数据...");
            Addr.Add("天堂", "人生最终的去处");

            Dictionary<object, object> phone = new Dictionary<object, object>();
            phone.Add(U.Function.Express(" NULL "), "这个家伙很懒什么都没有留下");
            phone.Add( "110", "小贼快跑");
            phone.Add(U.ADDRESS, "资料有误，电话与地址相同");

            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.Function.Case(U.ADDRESS,Addr, U.ADDRESS).As("ADDRESS"), U.Function.Case(U.PHONE_NO,phone, U.PHONE_NO).As("PHONE_NO"));
            return data;
        }

        [Demo(Demo = FuncType.Function, MethodName = "CaseExt", MethodDescript = "数据转内容转换Case扩展方法")]
        public static object CaseExt()
        {
            ////SQL 语句： case 字段 when  对比值 then 值 when 对比值 then 值 else 默认值 end 
            ODAContext ctx = BizContext.GetContext();
            var U = ctx.SYS_USER(); 
            object data = U.Where(U.STATUS == "O", U.IS_LOCKED == "N")
                 .Select(U.ADDRESS.Case().When(DBNull.Value).Then("无用户地址数据...").When("天堂").Then("人生最终的去处").Esle(U.ADDRESS).End().As("ADDRESS"),
                  U.PHONE_NO.Decode(U.PHONE_NO, "110", U.ADDRESS, "119","拿水来").As("PHONE_NO"));
            return data;
        }
        [Demo(Demo = FuncType.Function, MethodName = "Decode", MethodDescript = "数据转内容转换Decode")]
        public static object Decode()
        {
            ///ODA Decode方法 模拟Oracle内置Decode函数,对Case方法的再次封装，以方便应用
            ODAContext ctx = BizContext.GetContext();
            var RS = ctx.SYS_RESOURCE();
            object data = RS.Where(RS.STATUS == "O", RS.RESOURCE_TYPE == "MENU")
                 .Select(RS.Function.Decode(RS.RESOURCE_TYPE, "未知类型", "WEB", "网页资源", "WFP_PAGE", "WPF页面资源", "WPF_WIN", "WPF程序窗口", "WIN_FORM", "FORM窗口").As("RESOURCE_TYPE")
                 , RS.AllColumn); 
            return data;
        }


        [Demo(Demo = FuncType.Function, MethodName = "DecodeExt", MethodDescript = "数据转内容转换Decode")]
        public static object DecodeExt()
        {
            ///ODA Decode方法 模拟Oracle内置Decode函数,对Case方法的再次封装，以方便应用
            ODAContext ctx = BizContext.GetContext();
            var RS = ctx.SYS_RESOURCE();
            object data = RS.Where(RS.STATUS == "O", RS.RESOURCE_TYPE == "MENU")
                 .Select(RS.RESOURCE_TYPE.Decode("未知类型", "WEB", "网页资源", "WFP_PAGE", "WPF页面资源", "WPF_WIN", "WPF程序窗口", "WIN_FORM", "FORM窗口").As("RESOURCE_TYPE")
                 , RS.AllColumn);
            return data;
        }


        [Demo(Demo = FuncType.Function, MethodName = "MD5", MethodDescript = "MD5的性能测试")]
        public static object Md5Performance()
        {
            string sql = "已启动重新生成...\r\n1>------ 已启动全部重新生成: 项目: MYear.ODA, 配置: Debug Any CPU ------\r\n已还原 E:\\SourceCode\\MYear.ODA\\MYear.ODA\\MYear.ODA.csproj (用时 33 毫秒)。\r\n1>D:\\Program\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\amd64\\Microsoft.Common.CurrentVersion.targets(2364,5): warning MSB3270: 所生成项目的处理器架构“MSIL”与引用“C:\\Users\\Robin\\.nuget\\packages\\ibm.data.db2.core\\2.2.0.100\\lib\\netstandard2.0\\IBM.Data.DB2.Core.dll”的处理器架构“AMD64”不匹配。这种不匹配可能会导致运行时失败。请考虑通过配置管理器更改您的项目的目标处理器架构，以使您的项目与引用间的处理器架构保持一致，或者为引用关联一个与您的项目的目标处理器架构相符的处理器架构。\r\n1>D:\\Program\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\amd64\\Microsoft.Common.CurrentVersion.targets(3605,5): warning MSB3491: 未能向文件“obj\\Debug\\netstandard2.0\\.NETStandard,Version=v2.0.AssemblyAttributes.cs”写入命令行。对路径“E:\\SourceCode\\MYear.ODA\\MYear.ODA\\obj\\Debug\\netstandard2.0\\.NETStandard,Version=v2.0.AssemblyAttributes.cs”的访问被拒绝。\r\n1>MYear.ODA -> E:\\SourceCode\\MYear.ODA\\MYear.ODA\\bin\\Debug\\netstandard2.0\\MYear.ODA.dll\r\n1>已完成生成项目“MYear.ODA.csproj”的操作。\r\n1>D:\\Program\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\amd64\\Microsoft.Common.CurrentVersion.targets(2364,5): warning MSB3270: 所生成项目的处理器架构“MSIL”与引用“C:\\Users\\Robin\\.nuget\\packages\\ibm.data.db2.core\\2.2.0.100\\lib\\netstandard2.0\\IBM.Data.DB2.Core.dll”的处理器架构“AMD64”不匹配。这种不匹配可能会导致运行时失败。请考虑通过配置管理器更改您的项目的目标处理器架构，以使您的项目与引用间的处理器架构保持一致，或者为引用关联一个与您的项目的目标处理器架构相符的处理器架构。\r\n1>已完成生成项目“MYear.ODA.csproj”的操作。\r\n1>包 MYear.ODA.2.0.0 缺少自述文件。转到 https://aka.ms/nuget/authoring-best-practices/readme 了解为什么包阅读主题很重要。\r\n1>已成功创建包“E:\\SourceCode\\MYear.ODA\\MYear.ODA\\bin\\Debug\\MYear.ODA.2.0.0.nupkg”。\r\n2>------ 已启动全部重新生成: 项目: MYear.PerformanceTest, 配置: Debug Any CPU ------\r\n3>------ 已启动全部重新生成: 项目: MYear.Demo, 配置: Debug Any CPU ------\r\n2>  请考虑使用 app.config 将程序集“System.Data.SQLite, Culture=neutral, PublicKeyToken=db937bc2d44ff139”从版本“1.0.109.0”[]重新映射到版本“1.0.115.0”[]，以解决冲突并消除警告。\r\n2>D:\\Program\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\amd64\\Microsoft.Common.CurrentVersion.targets(2484,5): warning MSB3836: “System.Data.SQLite, Culture=neutral, PublicKeyToken=db937bc2d44ff139”上的显式绑定重定向与自动生成的绑定重定向冲突。请考虑将其从应用程序配置文件中删除或者禁用自动生成的绑定重定向。生成会将其替换为:“<bindingRedirect oldVersion=\"0.0.0.0-1.0.115.0\" newVersion=\"1.0.115.0\" xmlns=\"urn:schemas-microsoft-com:asm.v1\" />”。\r\n2>D:\\Program\\Microsoft Visual Studio\\2022\\Community\\MSBuild\\Current\\Bin\\amd64\\Microsoft.Common.CurrentVersion.targets(2484,5): warning MSB3836: “MySql.Data, Culture=neutral, PublicKeyToken=c5687fc88969c44d”上的显式绑定重定向与自动生成的绑定重定向冲突。请考虑将其从应用程序配置文件中删除或者禁用自动生成的绑定重定向。生成会将其替换为:“<bindingRedirect oldVersion=\"0.0.0.0-8.0.27.0\" newVersion=\"8.0.27.0\" xmlns=\"urn:schemas-microsoft-com:asm.v1\" />”。\r\n3>E:\\SourceCode\\MYear.ODA\\MYear.Demo\\SessionStart.cs(133,25,133,30): warning CS0162: 检测到无法访问的代码\r\n2>  MYear.PerformanceTest -> E:\\SourceCode\\MYear.ODA\\MYear.PerformanceTest\\bin\\Debug\\MYear.PerformanceTest.exe";

            int h1= sql.GetHashCode();

            sql += "22";

            int h2 = sql.GetHashCode();



            string start = System.DateTime.Now.ToString("yyyyMMdd hh:mm:ss.ffffff");

            for (int i = 0; i < 50000; i++)
            {
                MD5 mD5 = MD5.Create();
               // MD5CryptoServiceProvider mD5 = new MD5 MD5CryptoServiceProvider();

                System.IO.MemoryStream mms = new System.IO.MemoryStream();

                byte[] bSql = Encoding.UTF8.GetBytes(sql);
                string sMD5 = Encoding.ASCII.GetString(mD5.ComputeHash(bSql));
            }
            string end = System.DateTime.Now.ToString("yyyyMMdd hh:mm:ss.ffffff");


            return string.Format("strat {0}  ---- end {1}", start, end);
        }


    }
}
