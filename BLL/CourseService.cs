using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class CourseService
    {
        private readonly CourseRepository _repo;

        public CourseService()
        {
            _repo = new CourseRepository();
        }

        public void AddCourse(Course course)
        {
            _repo.AddCourse(course);
        }

        public Course GetCourseById(int id)
        {
            return _repo.GetCourseById(id);
        }

        public List<Course> GetAllCourses()
        {
            return _repo.GetAllCourses();
        }

        public void UpdateCourse(Course course)
        {
            _repo.UpdateCourse(course);
        }

        public void DeleteCourse(int id)
        {
            _repo.DeleteCourse(id);
        }
    }
}
