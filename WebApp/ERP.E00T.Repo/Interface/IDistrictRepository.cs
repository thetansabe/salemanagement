using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

namespace ERP.E00T.Repo
{
    public interface IDistrictRepository: IRepository<E00T_District>
    {
        // xay dung nhung ham dac thu cho entity nay
        void Hello();
    }
}
