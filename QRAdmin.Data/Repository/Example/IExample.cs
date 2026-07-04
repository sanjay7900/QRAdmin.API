using QR.Common.Common;
using QR.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QR.Data.Repository.Example
{
    public interface IExample
    {
        Task<RepositoryResult<TblUser>> GetUser(TblUser tblUser);
        Task<RepositoryResult<TblUser>> getUser();
        Task<RepositoryResult<dynamic>> Sanjay();    
    }
}
