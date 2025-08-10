using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.DataModel
{
    public interface IEntity<TType>
    {
        public TType Id { get; set; }
    }
    public interface IBaseDataModel
    {
        DateTime CreatedDate { get;set; }
        short CreatedBy { get; set; }
        DateTime? ModifiedDate{ get;set; }
        short? ModifiedBy { get; set; }
    }
    public class BaseDataModel<TType>: IBaseDataModel, IEntity<TType>
    {
        public virtual TType Id { get; set; }

        //virtual to map some model to timestamp type
        public virtual DateTime CreatedDate { get; set; }
        public short CreatedBy { get; set; }
        public virtual DateTime? ModifiedDate { get; set; }
        public short? ModifiedBy { get; set; }
    }
}
