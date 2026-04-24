using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class InstructorService
    {
        private readonly InstructorRepository _repo;

        public InstructorService()
        {
            _repo = new InstructorRepository();
        }

        public void AddInstructor(Instructor instructor)
        {
            _repo.AddInstructor(instructor);
        }

        public Instructor GetInstructorById(int id)
        {
            return _repo.GetInstructorById(id);
        }

        public List<Instructor> GetAllInstructors()
        {
            return _repo.GetAllInstructors();
        }

        public void UpdateInstructor(Instructor instructor)
        {
            _repo.UpdateInstructor(instructor);
        }

        public void DeleteInstructor(int id)
        {
            _repo.DeleteInstructor(id);
        }
    }
}
