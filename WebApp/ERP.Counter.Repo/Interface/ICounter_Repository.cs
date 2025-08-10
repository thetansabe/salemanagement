using ERP.DataModel;
using Microsoft.Data.SqlClient;
using ERP.Base;

namespace ERP.Counter.Repo
{
    public interface ICounter_Repository:IRepository<Counter_>
    {
        public Counter_ ExcSql(string sql);

        public string GetProdMess(List<SqlParameter> parameters, string key, string sql);
    }
}
