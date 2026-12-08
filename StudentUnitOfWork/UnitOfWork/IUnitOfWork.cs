using StudentUnitOfWork.Repositories;

namespace StudentUnitOfWork.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }

        int Complete();
    }
}