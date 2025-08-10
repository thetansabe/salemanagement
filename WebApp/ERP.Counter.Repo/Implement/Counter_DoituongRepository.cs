using ERP.Base;
using ERP.DataModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Counter.DataConnect;

namespace ERP.Counter.Repo
{
    public class Counter_DoituongRepository : Repository<Counter_Doituong>, ICounter_DoituongRepository
    {
        public Counter_DoituongRepository() : base() {}
        public Counter_DoituongRepository(CounterContext iContext)
            : base(iContext)
        {

        }


    }
}
