using ERP.Base;
using ERP.DataModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Counter.DataConnect;

namespace ERP.Counter.Repo
{
    public class Counter_Doituong_ImportExcelRepository : Repository<Counter_Doituong_ImportExcel>, ICounter_Doituong_ImportExcelRepository
    {
        public Counter_Doituong_ImportExcelRepository(CounterContext iContext)
            : base(iContext)
        {

        }
    }
}
