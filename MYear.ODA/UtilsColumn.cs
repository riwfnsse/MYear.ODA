using System; 

namespace MYear.ODA
{
    [Serializable()]
    public enum CmdFuntion
    {
        NONE,
        MAX,
        MIN,
        COUNT,
        SUM,
        AVG,
        LENGTH,
        LTRIM,
        RTRIM,
        TRIM,
        ASCII,
        UPPER,
        LOWER
    }

    [Serializable()]
    public enum CmdConditionSymbol
    {
        NONE,
        EQUAL,
        NOTEQUAL,
        ISNULL,
        ISNOTNULL,
        BIGGER,
        NOTBIGGER,
        SMALLER,
        NOTSMALLER,
        IN,
        NOTIN,
        LIKE,
        NOTLIKE,
        ADD,
        REDUCE,
        TAKE,
        REMOVE,
        STAY,
    }

    public class SqlColumnScript
    {
        public IODAColumns SqlColumn { get; set; }
        public string ConnScript { get; set; }
    }

}
