using EMS.Application.Departments.DTOs;

namespace EMS.Application.Departments.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllAsync();
    }
}