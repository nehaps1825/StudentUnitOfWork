using StudentUnitOfWork.Data;
using StudentUnitOfWork.Repositories;

namespace StudentUnitOfWork.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IStudentRepository Students { get; private set; }

        public UnitOfWork(
            AppDbContext context,
            IStudentRepository studentRepository)
        {
            _context = context;
            Students = studentRepository;
        }

        // Save all changes
        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}