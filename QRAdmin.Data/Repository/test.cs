using Dapper;
using QRAdmin.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.Repository
{
    public class test
    {
        private readonly DapperContext _context;

        public test(DapperContext dapperContext)
        {
            _context=dapperContext;
            
        }
        public async Task<dynamic> GetDataAsync()
        {
            using (var context =  _context.Connection)
            {
                var data = await context.QueryAsync<dynamic>("sanjay", commandType: CommandType.StoredProcedure);
                return data;
            }
        }
    }
}
