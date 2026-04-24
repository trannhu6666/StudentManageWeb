using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repo;

        public StudentService()
        {
            _repo = new StudentRepository();
        }

        public void AddStudent(Student student)
        {
            _repo.AddStudent(student);
        }

        public Student GetStudentById(int id)
        {
            return _repo.GetStudentById(id);
        }

        public List<Student> GetAllStudents()
        {
            return _repo.GetAllStudents();
        }

        public void UpdateStudent(Student student)
        {
            _repo.UpdateStudent(student);
        }

        public void DeleteStudent(int id)
        {
            _repo.DeleteStudent(id);
        }
    }
}
