using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DBapplication
{
    public partial class Controller
    {
        public DataTable AdminQuery(string sql) { return dbMan.Fill(sql); }

        private static SqlParameter[] ToParams(string prefix, List<object> values)
        {
            return values.Select((v, i) => new SqlParameter("@" + prefix + i, v)).ToArray();
        }

        // Table and column names come from the program's own schema list; values are always parameters
        public int AdminInsert(string table, List<string> cols, List<object> values)
        {
            string sql = "INSERT INTO [" + table + "] (" + string.Join(", ", cols.Select(c => "[" + c + "]"))
                       + ") VALUES (" + string.Join(", ", cols.Select((c, i) => "@v" + i)) + ");";
            return dbMan.Execute(sql, ToParams("v", values));
        }

        public int AdminUpdate(string table, List<string> cols, List<object> values, List<string> keys, List<object> keyValues)
        {
            string sql = "UPDATE [" + table + "] SET " + string.Join(", ", cols.Select((c, i) => "[" + c + "] = @v" + i))
                       + " WHERE " + string.Join(" AND ", keys.Select((c, i) => "[" + c + "] = @k" + i)) + ";";
            return dbMan.Execute(sql, ToParams("v", values).Concat(ToParams("k", keyValues)).ToArray());
        }

        public int AdminDelete(string table, List<string> keys, List<object> keyValues)
        {
            string sql = "DELETE FROM [" + table + "] WHERE "
                       + string.Join(" AND ", keys.Select((c, i) => "[" + c + "] = @k" + i)) + ";";
            return dbMan.Execute(sql, ToParams("k", keyValues));
        }
    }
}
