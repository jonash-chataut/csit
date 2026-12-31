
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

// IdentityDbContext provides Identity user and role tables
public class JonashDb : IdentityDbContext
{
    public JonashDb(DbContextOptions<JonashDb> options)
        : base(options)
    {
    }
}
