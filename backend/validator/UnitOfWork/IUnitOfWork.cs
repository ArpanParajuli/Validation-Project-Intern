using validator.Models;
using validator.Repositories;

namespace validator.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Student> Students { get; }
        IGenericRepository<PersonalInfo> PersonalInfos { get; }
        IGenericRepository<Address> Addresses { get; }
        IGenericRepository<ParentInfo> Parents { get; }
        IGenericRepository<GuardianInfo> Guardians { get; }
        IGenericRepository<AcademicInfo> Academics { get; }
        IGenericRepository<FinancialInfo> Financials { get; }
        IGenericRepository<Extracurriculars> Extracurriculars { get; }
        IGenericRepository<DocumentUploads> DocumentUploads { get; }
        IGenericRepository<Qualification> Qualifications { get; }
        IGenericRepository<Award> Awards { get; }

        Task<int> SaveAsync();
    }
}
