using ERP.DataModel;
using ERP.Counter.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Base;

namespace ERP.Counter.Service
{
    public class CounterDoiTuongService : Service<Counter_Doituong>, ICounterDoiTuongService
    {
        private ICounter_DoituongRepository _counterDoiTuongRepo;

        public CounterDoiTuongService(IUnitOfWork<Counter_Doituong> iUoW)
            : base(iUoW)
        {
            if (iUoW.EntityRepository<Counter_DoituongRepository>() is IRepository<Counter_Doituong> counterDoiTuongRepository)
            {
                _counterDoiTuongRepo = counterDoiTuongRepository as ICounter_DoituongRepository;
            }
        }

        // A_LayDanhSachDoituong (Common.vb)
        public IEnumerable<Counter_Doituong> LayDanhSachDoituong()
        {
            var counters = (IQueryable<Counter_Doituong>)UoW.EntityRepository<Counter_DoituongRepository>().GetAll();

            return counters;
        }
    }
}
