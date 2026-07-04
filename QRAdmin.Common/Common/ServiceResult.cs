using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QR.Common.Common
{
    public class ServiceResult<T>:ResultStatus
    {
        public T? Data { get; set; }

        public static ServiceResult<T> Result(ResultStatus procedureStatus, T Data)
        {
            return new ServiceResult<T>
            {
                StatusCode = procedureStatus.StatusCode,
                Message = procedureStatus.Message,
                IsSuccess = procedureStatus.IsSuccess,
                Data = Data
            };



        }



    }
}
