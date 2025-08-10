using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public class DistrictRepository : Repository<E00T_District>, IDistrictRepository
    {
        public DistrictRepository() : base() { }
        public DistrictRepository(E00TContext iContext)
            : base(iContext)
        { 
        }

        public void Hello()
        {
            Console.WriteLine("Hello world!");
        }
    }
}
