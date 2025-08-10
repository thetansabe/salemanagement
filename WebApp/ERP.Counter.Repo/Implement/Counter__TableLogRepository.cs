using ERP.Base;
using ERP.DataModel;
using ERP.Counter.DataConnect;

namespace ERP.Counter.Repo
{
    public class Counter__TableLogRepository : Repository<Counter__TableLog>, ICounter__TableLogRepository
    {
        public Counter__TableLogRepository(CounterContext iContext)
            :base(iContext)
        {

        }
    }
}
