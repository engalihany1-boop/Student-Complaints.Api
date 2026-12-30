using Microsoft.EntityFrameworkCore;
using StudentComplaints.Api.Models;

namespace StudentComplaints.Api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Complaint> Complaints => Set<Complaint>();
}