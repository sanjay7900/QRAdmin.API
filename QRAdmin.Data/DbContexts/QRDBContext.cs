using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.DbContexts
{
    public class QRDBContext:DbContext
    {
        public QRDBContext(DbContextOptions<QRDBContext> dbContextOption): base(dbContextOption)
        {
            
        }
    }
}
