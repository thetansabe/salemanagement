using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;

namespace ERP.E00T.Service
{
    public class GioiThieuCTService : Service<E00T_GioiThieu_CT>, IGioiThieuCTService
    {
        private IGioiThieuCTRepository _gioiThieuCTRepository;
        // ko nên tạo instance mà inject IGioiThieuCTRepository vào 
        //public GioiThieuCTService(IUnitOfWork<E00T_GioiThieu_CT> iUoW, IGioiThieuCTRepository gioiThieuCTRepository)
        //    : base(iUoW)
        //{
        //    _gioiThieuCTRepository = gioiThieuCTRepository;
        //}

        public GioiThieuCTService(IUnitOfWork<E00T_GioiThieu_CT> iUoW) : base(iUoW)
        {
            if(iUoW.EntityRepository<GioiThieuCTRepository>() is IRepository<E00T_GioiThieu_CT> gioiThieuCTRepository)
            {
                _gioiThieuCTRepository = gioiThieuCTRepository as IGioiThieuCTRepository;
            }
        }

        public void Delete(Guid id)
        {
            //IGioiThieuCTRepository gioiThieuCTRepo = (IGioiThieuCTRepository)this.UoW.EntityRepository;
            //gioiThieuCTRepo.Delete(id);

            //IGioiThieuCTRepository gioiThieuCTRepo = new GioiThieuCTRepository(this.UoW.context);
            //gioiThieuCTRepo.Delete(id);

            _gioiThieuCTRepository.Delete(id);
        }

        public E00T_GioiThieu_CT GetOneItem(Guid id)
        {
            //ko dùng as vì gioiThieuCTRepo ra null
            //IGioiThieuCTRepository gioiThieuCTRepo = this.UoW.EntityRepository as GioiThieuCTRepo/IGioiThieuCTRepository;
            var gioiThieuCT = _gioiThieuCTRepository.GetOneItem(id);
            return gioiThieuCT;

            //IGioiThieuCTRepository gioiThieuCTRepo = new GioiThieuCTRepository(this.UoW.context);
            //return gioiThieuCTRepo.GetOneItem(id);
        }
    }
}
