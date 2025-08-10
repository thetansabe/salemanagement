using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;

namespace ERP.E00T.Service
{
    public class GioiThieuService : Service<E00T_GioiThieu>, IGioiThieuService
    {
        private IGioiThieuRepository _gioiThieuRepository;
        public GioiThieuService(IUnitOfWork<E00T_GioiThieu> iUoW)
            : base(iUoW)
        {
            if(iUoW.EntityRepository<GioiThieuRepository>() is IRepository<E00T_GioiThieu> gioiThieuRepository)
            {
                _gioiThieuRepository = gioiThieuRepository as IGioiThieuRepository;
            }

        }

        public E00T_GioiThieu GetOneItem(Guid id)
        {
            //Lỗi invalid cast
            //IGioiThieuRepository gioiThieuRepo = (IGioiThieuRepository)this.UoW.EntityRepository;
            //return gioiThieuRepo.GetOneItem(id);

            //using (IGioiThieuRepository gioiThieuRepo = new GioiThieuRepository(this.UoW.context))
            //{
            //    return gioiThieuRepo.GetOneItem(id);
            //}

            //IGioiThieuRepository gioiThieuCTRepo = new GioiThieuRepository(this.UoW.context);
            //return gioiThieuCTRepo.GetOneItem(id);
            var gioiThieu = _gioiThieuRepository.GetOneItem(id);
            return gioiThieu;
        }

    }
}
