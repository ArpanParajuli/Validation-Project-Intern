using Microsoft.EntityFrameworkCore;
using validator.Models;



public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

public DbSet<Student> Students { get; set; }
public DbSet<PersonalInfo> PersonalInfos { get; set; }
public DbSet<Address> Addresses { get; set; }
public DbSet<ParentInfo> ParentInfos { get; set; }
public DbSet<GuardianInfo> GuardianInfos { get; set; }
public DbSet<AcademicInfo> AcademicInfos { get; set; }
public DbSet<Qualification> Qualifications { get; set; }
public DbSet<Award> Awards { get; set; }
public DbSet<FinancialInfo> FinancialInfos { get; set; }
public DbSet<Extracurriculars> Extracurriculars { get; set; }
public DbSet<DocumentUploads> DocumentUploads { get; set; }
}