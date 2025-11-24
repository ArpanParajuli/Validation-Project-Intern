using validator.Models;
using validator.Repositories;

namespace validator.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Students = new GenericRepository<Student>(_context);
            PersonalInfos = new GenericRepository<PersonalInfo>(_context);
            Addresses = new GenericRepository<Address>(_context);
            Parents = new GenericRepository<ParentInfo>(_context);
            Guardians = new GenericRepository<GuardianInfo>(_context);
            Academics = new GenericRepository<AcademicInfo>(_context);
            Financials = new GenericRepository<FinancialInfo>(_context);
            Extracurriculars = new GenericRepository<Extracurriculars>(_context);
            DocumentUploads = new GenericRepository<DocumentUploads>(_context);
            Qualifications = new GenericRepository<Qualification>(_context);
            Awards = new GenericRepository<Award>(_context);
        }

        public IGenericRepository<Student> Students { get; private set; }
        public IGenericRepository<PersonalInfo> PersonalInfos { get; private set; }
        public IGenericRepository<Address> Addresses { get; private set; }
        public IGenericRepository<ParentInfo> Parents { get; private set; }
        public IGenericRepository<GuardianInfo> Guardians { get; private set; }
        public IGenericRepository<AcademicInfo> Academics { get; private set; }
        public IGenericRepository<FinancialInfo> Financials { get; private set; }
        public IGenericRepository<Extracurriculars> Extracurriculars { get; private set; }
        public IGenericRepository<DocumentUploads> DocumentUploads { get; private set; }
        public IGenericRepository<Qualification> Qualifications { get; private set; }
        public IGenericRepository<Award> Awards { get; private set; }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose(); // only required if i am not using dependency injection
    }
}
