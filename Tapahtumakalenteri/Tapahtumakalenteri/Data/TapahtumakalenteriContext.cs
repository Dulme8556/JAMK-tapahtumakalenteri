using System;
using System.Collections.Generic;
//using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tapahtumakalenteri.Models;
using Microsoft.Data.SqlClient;

namespace Tapahtumakalenteri.Data
{
    //Lisätty 8.10 koko luokka
    //public class AppServiceConfiguration : MicrosoftSqlDbConfiguration
    //{
    //    public AppServiceConfiguration()
    //    {
    //        SetProviderFactory("System.Data.SqlClient", Microsoft.Data.SqlClient.SqlClientFactory.Instance);
    //        SetProviderServices("System.Data.SqlClient", MicrosoftSqlProviderServices.Instance);
    //        SetExecutionStrategy("System.Data.SqlClient", () => new MicrosoftSqlAzureExecutionStrategy());


    //    }
    //}
    ////Lisätty 8.10
    //[DbConfigurationType(typeof(AppServiceConfiguration))]
    public class TapahtumakalenteriContext : Microsoft.EntityFrameworkCore.DbContext
    {
       

        public TapahtumakalenteriContext (DbContextOptions<TapahtumakalenteriContext> options)
            : base(options)
        {
        }

        public DbSet<Tapahtumakalenteri.Models.Event> Event { get; set; } = default!;
        public DbSet<Tapahtumakalenteri.Models.Category> Category { get; set; } = default!;
        public DbSet<Tapahtumakalenteri.Models.User> User { get; set; } = default!;
    }
}
