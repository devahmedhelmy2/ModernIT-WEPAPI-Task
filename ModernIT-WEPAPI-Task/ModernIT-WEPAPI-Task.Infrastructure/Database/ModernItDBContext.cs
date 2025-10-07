using Microsoft.EntityFrameworkCore;
using ModernIT_WEPAPI_Task.Core.Entities;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Infrastructure.Database
{
    public class ModernItDBContext : DbContext, IModernItDBContext
    {
        public ModernItDBContext(DbContextOptions<ModernItDBContext> options)
           : base(options)
        {
        }

        public DbSet<Applicant> Applicants { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }


        public override int SaveChanges()
        {
            return base.SaveChanges();
        }

        public Task SaveChangesAsync()
        {
            return base.SaveChangesAsync();
        }
    }
}
