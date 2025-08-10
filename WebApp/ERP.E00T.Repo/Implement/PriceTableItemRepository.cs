using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class PriceTableItemRepository : Repository<E00T_PriceTable_Item>, IPriceTableItemRepository
    {
        public PriceTableItemRepository() : base() { }
        public PriceTableItemRepository(E00TContext iContext)
            : base(iContext)
        {
        }
    }
}
