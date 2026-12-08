using Microsoft.AspNetCore.Mvc;
using StudentUnitOfWork.Models;
using StudentUnitOfWork.UnitOfWork;

namespace StudentUnitOfWork.Controllers
{
    public class StudentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // DISPLAY ALL STUDENTS
        public IActionResult Index()
        {
            var students = _unitOfWork.Students.GetAll();

            return View(students);
        }

        // DISPLAY STUDENT DETAILS
        public IActionResult Details(int id)
        {
            var student = _unitOfWork.Students.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Students.Add(student);

                _unitOfWork.Complete();

                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var student = _unitOfWork.Students.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Students.Update(student);

                _unitOfWork.Complete();

                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var student = _unitOfWork.Students.GetById(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _unitOfWork.Students.GetById(id);

            if (student == null)
                return NotFound();

            _unitOfWork.Students.Delete(student);

            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }
    }
}