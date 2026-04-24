using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class DepartmentService
    {
        private readonly DepartmentRepository _repo;

        public DepartmentService()
        {
            _repo = new DepartmentRepository();
        }

        public void AddDepartment(Department department)
        {
            _repo.AddDepartment(department);
        }

        public Department GetDepartmentById(int id)
        {
            return _repo.GetDepartmentById(id);
        }

        public List<Department> GetAllDepartments()
        {
            return _repo.GetAllDepartments();
        }

        public void UpdateDepartment(Department department)
        {
            _repo.UpdateDepartment(department);
        }

        public void DeleteDepartment(int id)
        {
            _repo.DeleteDepartment(id);
        }
    }
}
