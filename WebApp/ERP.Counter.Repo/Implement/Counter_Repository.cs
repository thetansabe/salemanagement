using ERP.Base;
using ERP.DataModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Counter.DataConnect;

namespace ERP.Counter.Repo
{
    public class Counter_Repository:Repository<Counter_>, ICounter_Repository
    {
        public Counter_Repository() : base() { }

        public Counter_Repository(CounterContext iContext)
            : base(iContext)
        {

        }

        public Counter_ ExcSql(string sql)
        {
            var res = dbSet.FromSqlRaw(sql).AsEnumerable().FirstOrDefault();
            return res;
        }

        public string GetProdMess(List<SqlParameter> parameters, string key,  string sql)
        {
            var keyParam = parameters.Single(p => p.ParameterName == key);

            var obj = dbSet
                .FromSqlRaw(
                    sql,
                    parameters.ToArray()).ToList();

            return keyParam.Value.ToString();
        }
    }
}
