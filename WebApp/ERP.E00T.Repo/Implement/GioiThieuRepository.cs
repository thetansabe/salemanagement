using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;
using Microsoft.EntityFrameworkCore;

namespace ERP.E00T.Repo
{
    public class GioiThieuRepository : Repository<E00T_GioiThieu>, IGioiThieuRepository
    {
        public GioiThieuRepository() : base() { }
        public GioiThieuRepository(DbContext iContext) 
            : base(iContext)
        {

        }

        public void Dispose()
        {
            this.Dispose();
        }

        public E00T_GioiThieu GetOneItem(Guid id)
        {
            var gioiThieu =  this.DbSet.FromSqlInterpolated($"Execute dbo.E00S_GetGioiThieu_Info @ID = {id}").AsEnumerable().SingleOrDefault();
            return gioiThieu;

            //do sử dụng Dispose => ko trả về kq được do context bị hủy
        }
    }
}
