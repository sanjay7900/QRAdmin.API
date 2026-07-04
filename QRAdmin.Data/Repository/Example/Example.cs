using Azure.Core;
using Dapper;
using QRAdmin.Common.Common;
using QRAdmin.Common.Constents;
using QRAdmin.Data.DbContexts;
using QRAdmin.Data.Entities;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.Repository.Example
{
    public class Example : IExample
    {
        private readonly DapperContext _dapperContext;

        public Example(DapperContext dapperContext)
        {
            _dapperContext=dapperContext;   
            
        }
        public async Task<RepositoryResult<TblUser>> GetUser(TblUser request)
        {
            try
            {
                using var connection = _dapperContext.CreateConnection();
                var parameters = _dapperContext.AddCommandOutputParameter(request);// this will add the output parameters to the request object and return the parameters object
                var result = await connection.QueryFirstOrDefaultAsync<TblUser>(ProcedureConstent.GetUser, parameters, commandType: CommandType.StoredProcedure);
                var outputParameters = _dapperContext.GetProcedureStatus(parameters); // this will get the output parameters from the parameters object and return the output parameters object
                
                return  RepositoryResult<TblUser>.Result(outputParameters, result);

                
            }
            catch (Exception ex)
            {

                throw;
            }
        }   

        public async Task<RepositoryResult<TblUser>> getUser()
        {
            using var connection = _dapperContext.CreateConnection();
            var parameters = _dapperContext.AddCommandOutputParameter();// this will add the output parameters to the request object and return the parameters object
            var result = await connection.QueryFirstOrDefaultAsync<TblUser>(ProcedureConstent.GetUser, parameters, commandType: CommandType.StoredProcedure);
            var outputParameters = _dapperContext.GetProcedureStatus(parameters); // this will get the output parameters from the parameters object and return the output parameters object

            return RepositoryResult<TblUser>.Result(outputParameters, result);

        }
    }
}
