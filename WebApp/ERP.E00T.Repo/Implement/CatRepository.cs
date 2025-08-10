using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.E00T.Repo
{
    public class CatRepository : Repository<E00T_Cat>, ICatRepository
    {
        public CatRepository() : base() { }
        public CatRepository(E00TContext iContext)
            : base(iContext)
        {
        }
    }
}
