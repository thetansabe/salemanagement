using ERP.DataModel;
using ERP.E00T.Repo;
using ERP.Base;

namespace ERP.E00T.Service
{
    public class DistrictAndProvince: BaseDataModel<Guid>
    {
        public E00T_District district { get; set; }
        public E00T_Province province { get; set; }
    }
    public class DistrictService:Service<E00T_District>, IDistrictService
    {
        private IDistrictRepository _districtRepository;
        public DistrictService(IUnitOfWork<E00T_District> iUoW)
            : base(iUoW)
        {
            // Demo code call custom method
            // why??
            // IRepository<E00T_District> -> Repository<E00T_District> -> DistrictRepository
            // IRepository<E00T_District> -> IDistrictRepository -> DistrictRepository
            if (iUoW.EntityRepository<DistrictRepository>() is IRepository<E00T_District> districtRepository)
                //_districtRepository = _districtRepository as IDistrictRepository; ban đầu
                _districtRepository = districtRepository as IDistrictRepository;
            _districtRepository.Hello();// Demo here



        }

        public IEnumerable<DistrictAndProvince> DistrictWithProvince()
        {
            var districtList = (IQueryable<E00T_District>)UoW.EntityRepository<DistrictRepository>().GetAll();
            UnitOfWork<E00T_Province> provinceUOW = new UnitOfWork<E00T_Province>(UoW.context);
            var provinceList = (IQueryable<E00T_Province>)provinceUOW.EntityRepository<ProvinceRepository>().GetAll();
            var result = (from districtElement in districtList
                          join provinceElement in provinceList
                          on districtElement.ProvinceCode equals provinceElement.Id
                          select new DistrictAndProvince
                          {
                              Id = new Guid(),
                              CreatedBy=1,
                              district=districtElement,
                              province=provinceElement
                          });
            return result;
        }
    }
}
