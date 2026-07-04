using QRAdmin.Common.Common;
using QRAdmin.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.Repository.Example
{
    public interface IExample
    {
        Task<RepositoryResult<TblUser>> GetUser(TblUser tblUser);
        Task<RepositoryResult<TblUser>> getUser();
    }
}
