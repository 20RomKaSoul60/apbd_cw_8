using Microsoft.EntityFrameworkCore;

namespace APBD8.Contexts;

public class AppDBContext : DbContext
{
    protected AppDBContext()
    {
        
    }

    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
        
    }

    
}