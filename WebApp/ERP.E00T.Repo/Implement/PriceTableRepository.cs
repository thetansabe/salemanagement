using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class PriceTableRepository : Repository<E00T_PriceTable_Info>, IPriceTableRepository
    {
        public PriceTableRepository() : base() { }

        public PriceTableRepository(E00TContext iContext)
            : base(iContext)
        {

        }
    }
}
