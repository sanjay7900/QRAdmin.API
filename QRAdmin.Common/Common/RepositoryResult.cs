using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using Dapper;

namespace QRAdmin.Common.Common
{
    public class RepositoryResult<T> : ProcedureStatus
    {
        public T? Data { get; set; }

        public static RepositoryResult<T> Result(ProcedureStatus procedureStatus, T Data)
        {
            return new RepositoryResult<T>
            {
                StatusCode = procedureStatus.StatusCode,
                Message = procedureStatus.Message,
                IsSuccess = procedureStatus.IsSuccess,
                Data = Data
            };



        }

        public static RepositoryResult<T> Failure(ProcedureStatus procedureStatus)
        {
            return new RepositoryResult<T>
            {
                StatusCode = procedureStatus.StatusCode,
                Message = procedureStatus.Message,
                IsSuccess = procedureStatus.IsSuccess,

            };


        }


       

       
    }
}
