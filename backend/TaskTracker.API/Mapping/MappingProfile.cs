// =============================================================================
// MappingProfile.cs — AutoMapper configuration
// =============================================================================
// 💡 WHY WE USE AUTOMAPPER: Without AutoMapper, you'd write code like this
// for EVERY entity:
//     var dto = new EmployeeDto {
//         Id = employee.Id,
//         FirstName = employee.FirstName,
//         LastName = employee.LastName,
//         FullName = employee.FirstName + " " + employee.LastName,
//         Email = employee.Email,
//         DepartmentId = employee.DepartmentId,
//         DepartmentName = employee.Department?.Name ?? "",
//         // ... 10 more properties
//     };
//
// AutoMapper does this automatically by matching property names.
// For properties that DON'T match (like DepartmentName from Department.Name),
// you create explicit mappings below.
//
// ⚠️ COMMON MISTAKE: Mapping navigation properties into DTOs, which causes
// circular references and huge JSON responses. Only map the fields you need.
// =============================================================================

using AutoMapper;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;

namespace TaskTracker.API.Mapping
{
    /// <summary>
    /// Defines how entity models map to DTOs and vice versa.
    /// AutoMapper uses this profile at startup to compile mapping functions.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==================== DEPARTMENT MAPPINGS ====================

            // Department → DepartmentDto
            // MapFrom tells AutoMapper how to compute EmployeeCount
            CreateMap<Department, DepartmentDto>()
                .ForMember(
                    dest => dest.EmployeeCount,
                    opt => opt.MapFrom(src => src.Employees != null
                        ? src.Employees.Count(e => e.IsActive)
                        : 0)
                );

            // CreateDepartmentDto → Department (for POST requests)
            CreateMap<CreateDepartmentDto, Department>();

            // UpdateDepartmentDto → Department (for PUT requests)
            CreateMap<UpdateDepartmentDto, Department>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            // ==================== EMPLOYEE MAPPINGS ====================

            CreateMap<Employee, EmployeeDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
                .ForMember(
                    dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : ""));

            CreateMap<CreateEmployeeDto, Employee>();

            CreateMap<UpdateEmployeeDto, Employee>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            // ==================== TASK MAPPINGS ====================

            CreateMap<TaskItem, TaskDto>()
                .ForMember(
                    dest => dest.PriorityName,
                    opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(
                    dest => dest.StatusName,
                    opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(
                    dest => dest.AssignedToEmployeeName,
                    opt => opt.MapFrom(src => src.AssignedToEmployee != null
                        ? src.AssignedToEmployee.FirstName + " " + src.AssignedToEmployee.LastName
                        : ""))
                .ForMember(
                    dest => dest.IsOverdue,
                    opt => opt.MapFrom(src =>
                        src.Status != Models.Enums.TaskItemStatus.Completed &&
                        src.DueDate < DateTime.UtcNow));

            CreateMap<CreateTaskDto, TaskItem>();

            CreateMap<UpdateTaskDto, TaskItem>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            // ==================== USER MAPPINGS ====================

            CreateMap<User, UserDto>()
                .ForMember(
                    dest => dest.EmployeeName,
                    opt => opt.MapFrom(src => src.Employee != null
                        ? src.Employee.FirstName + " " + src.Employee.LastName
                        : null));

            // ==================== ACTIVITY MAPPINGS ====================

            CreateMap<TaskStatusLog, ActivityDto>()
                .ForMember(
                    dest => dest.TaskTitle,
                    opt => opt.MapFrom(src => src.TaskItem != null ? src.TaskItem.Title : ""))
                .ForMember(
                    dest => dest.EmployeeName,
                    opt => opt.MapFrom(src => src.TaskItem != null && src.TaskItem.AssignedToEmployee != null
                        ? src.TaskItem.AssignedToEmployee.FirstName + " " + src.TaskItem.AssignedToEmployee.LastName
                        : ""))
                .ForMember(
                    dest => dest.OldStatus,
                    opt => opt.MapFrom(src => src.OldStatus.ToString()))
                .ForMember(
                    dest => dest.NewStatus,
                    opt => opt.MapFrom(src => src.NewStatus.ToString()));
        }
    }
}
