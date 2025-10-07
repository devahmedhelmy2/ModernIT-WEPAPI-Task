using Microsoft.EntityFrameworkCore;
using ModernIT_WEPAPI_Task.Core.Entities;


namespace ModernIT_WEPAPI_Task.Core.Interface
{
    public interface IModernItDBContext
    {
        DbSet<Applicant> Applicants { get; set; }



        int SaveChanges();
        Task SaveChangesAsync();
    }
}
