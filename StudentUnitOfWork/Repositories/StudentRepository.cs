using StudentUnitOfWork.Data;
using StudentUnitOfWork.Models;

namespace StudentUnitOfWork.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all students
        public IEnumerable<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        // Get student by ID
        public Student GetById(int id)
        {
            return _context.Students.Find(id);
        }

        // Add student
        public void Add(Student student)
        {
            _context.Students.Add(student);
        }

        // Update student
        public void Update(Student student)
        {
            _context.Students.Update(student);
        }

        // Delete student
        public void Delete(Student student)
        {
            _context.Students.Remove(student);
        }
    }
}