using ERP.DataModel;
using ERP.Counter.Repo;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Base;
using ERP.Counter.Helper;

namespace ERP.Counter.Service
{
    public class CounterService : Service<Counter_>, ICounterService
    {
        private readonly ICounter_Repository _counterRepo;

        public CounterService(IUnitOfWork<Counter_> iUoW)
            : base(iUoW)
        {
            if (iUoW.EntityRepository<Counter_Repository>() is IRepository<Counter_> counterRepository)
            {
                _counterRepo = counterRepository as ICounter_Repository;
            }
        }

        // A_LayDanhSachCongTo (Common.vb)
        public IEnumerable<Counter_> LayDanhSachCounter()
        {
            var counters = (IQueryable<Counter_>)UoW.EntityRepository<Counter_Repository>().GetAll();

            return counters;
        }

        //A_LayCongto(where tenForm) (in Common.vb)
        public IEnumerable<Counter_> GetCounterWithDoiTuong(string tenForm)
        {
            //e.g tenForm = E03F_ChuyenKho
            var counters = UoW.EntityRepository<Counter_Repository>().GetAll();

            UnitOfWork<Counter_Doituong> counterDoituongUoW = new(UoW.context);
            var counterDoituongs = counterDoituongUoW.EntityRepository<Counter_DoituongRepository>().GetAll();

            var result = (from ct in counters
                          join ctdt in counterDoituongs
                          on ct.DoiTuong equals ctdt.DoiTuong
                          where ctdt.TenForm == tenForm && ct.SuDung == true
                          select new Counter_
                          {
                              Id = ct.Id,
                              TenCounter = ct.TenCounter,
                              KyHieu = ct.KyHieu,
                              SoCuoi = ct.SoCuoi,
                              ChieuDaiSo = ct.ChieuDaiSo,
                              DoiTuong = ctdt.DoiTuong,
                              SuDung = ct.SuDung
                          });

            return result;
        }

        //A_GhiTangSoCuoi(ByVal maCongTo As String) (in Common.vb)
        public StatusResponse GhiTangSoCuoi(string maCounter)
        {
            string sql = $"Counter_TangSoCuoi {maCounter}";

            try
            {
                var res = _counterRepo.ExcSql(sql);
                return new StatusResponse() { 
                    StatusCode=0,
                    Message = $"{res.SoCuoi}",
                    Module = "CounterService_GhiTangSoCuoi",
                    Detail = "success"
                };
            }
            catch(Exception ex)
            {
                return new StatusResponse()
                {
                    StatusCode = 1000,
                    Message = ex.Message,
                    Module = "CounterService_GhiTangSoCuoi",
                    Detail = "failed"
                };
            }
            
        }

        // A_TraCo(ByVal maCongTo As String)
        public StatusResponse TraCo(string maCounter)
        {
            string sql = $"Counter_TraCo @MaCounter";

            List<SqlParameter> parameters = new()
            {
                new SqlParameter("@MaCounter", SqlDbType.VarChar) { Value = maCounter },
            };

            try
            {
                UoW.EntityRepository<Counter_Repository>().ExcSql(parameters, sql);
                return new StatusResponse()
                {
                    StatusCode = 0,
                    Message = $"Tra counter {maCounter} thanh cong",
                    Module = "CounterService_TraCo",
                    Detail = "success"
                };
            }
            catch (Exception ex)
            {
                return new StatusResponse()
                {
                    StatusCode = 1000,
                    Message = ex.Message,
                    Module = "CounterService_TraCo",
                    Detail = "failed"
                };
            }
        }

        // A_GetNextCode(ByVal maCongTo As String)
        public StatusResponse GetNextCode(string maCounter)
        {
            try
            {
                List<SqlParameter> parameters = new()
                {
                    new SqlParameter("@MaCongTo", SqlDbType.VarChar) { Value = maCounter },
                    new SqlParameter("@Key", SqlDbType.NVarChar) { Direction = ParameterDirection.Output, Size = 50 }
                };

                string sql = "EXEC Counter_GetNextCode @MaCongTo, @Key OUTPUT";

                var res = _counterRepo.GetProdMess(parameters, "@Key", sql);

                return new StatusResponse()
                {
                    StatusCode = 0,
                    Message = res,
                    Module = "CounterService_GetNextCode",
                    Detail = "success"
                };
            }
            catch(Exception ex)
            {
                if(ex.Message == "The required column 'MaCounter' was not present in the results of a 'FromSql' operation.")
                {
                    return new StatusResponse()
                    {
                        StatusCode = 1200,
                        Message = $"Counter with Id {maCounter} is being used! Cannot access.",
                        Module = "CounterService_GetNextCode",
                        Detail = "failed"
                    };
                }

                return new StatusResponse()
                {
                    StatusCode = 1000,
                    Message = ex.Message,
                    Module = "CounterService_GetNextCode",
                    Detail = "failed"
                };
            }
        }

        //A_GetCongto(ByVal maCongTo As String)
        public StatusResponse GetCounter(string maCounter)
        {
            try
            {
                List<SqlParameter> parameters = new()
                {
                    new SqlParameter("@MaCongTo", SqlDbType.VarChar) { Value = maCounter },
                    new SqlParameter("@Key", SqlDbType.NVarChar) { Direction = ParameterDirection.Output, Size = 50 }
                };

                string sql = "exec Counter_GetCounter @MaCongTo, @Key OUTPUT";

                string res = _counterRepo.GetProdMess(parameters, "@Key", sql);

                return new StatusResponse()
                {
                    StatusCode = 0,
                    Message = res,
                    Module = "CounterService_GetCounter",
                    Detail = "success"
                };

            }
            catch(Exception ex)
            {
                return new StatusResponse()
                {
                    StatusCode = 1000,
                    Message = ex.Message,
                    Module = "CounterService_GetCounter",
                    Detail = "failed"
                };
            }
        }

        // btnF6_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        public StatusResponse RemoveCounter(string maCounter)
        {
            try
            {
                var counter = UoW.EntityRepository<Counter_Repository>().Get(maCounter);
                var res = UoW.EntityRepository<Counter_Repository>().Remove(counter);
                
                return new StatusResponse()
                {
                    StatusCode = 0,
                    Message = $"Counter Id = {maCounter} deleted successfully",
                    Module = "CounterService_RemoveCounter",
                    Detail = "success"
                };

            }
            catch (Exception)
            {
                return new StatusResponse()
                {
                    StatusCode = 1000,
                    Message = "MaCounter is empty or wrong!",
                    Module = "CounterService_RemoveCounter",
                    Detail = "failed"
                };
            }
        }
    }
}
