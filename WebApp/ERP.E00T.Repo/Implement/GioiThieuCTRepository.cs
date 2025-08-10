using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;
using ERP.DataModel;
using Microsoft.EntityFrameworkCore;

namespace ERP.E00T.Repo
{
    public class GioiThieuCTRepository : Repository<E00T_GioiThieu_CT>, IGioiThieuCTRepository
    {
        public GioiThieuCTRepository() : base() { }
        public GioiThieuCTRepository(DbContext iContext)
            : base(iContext)
        {

        }

        public E00T_GioiThieu_CT GetOneItem(Guid id)
        {
            var gioiThieu_CT =  this.DbSet.FromSqlInterpolated($"Execute dbo.E00S_GetGioiThieu_Item @ID = {id}").AsEnumerable().SingleOrDefault();
            return gioiThieu_CT;
            //default is null since E00T_GioiThieu_CT, a class is return
            //tất cả các cột cần được có trong select vì trả về model
            //nếu ko cung cấp id thì procedure được gọi mà ko có giá trị mặc định, kq ra status 204
        }

        public void Delete(Guid id)
        {
            E00T_GioiThieu_CT toDelete = this.DbSet.Where(g => g.Id == id).Single();
            base.Remove(toDelete);
        }
    }
}
