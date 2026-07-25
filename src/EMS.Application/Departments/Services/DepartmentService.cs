using EMS.Application.Departments.DTOs;
using EMS.Application.Departments.Interfaces;

namespace EMS.Application.Departments.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentReadRepository _departmentReadRepository;

        public DepartmentService(
            IDepartmentReadRepository departmentReadRepository)
        {
            _departmentReadRepository = departmentReadRepository;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            return await _departmentReadRepository.GetAllAsync();
        }
    }
}