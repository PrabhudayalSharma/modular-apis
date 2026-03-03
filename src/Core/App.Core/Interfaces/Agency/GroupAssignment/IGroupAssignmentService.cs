using App.Common.Models;
using App.Core.Models.Agency.GroupAssignment;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.GroupAssignment
{
    public interface IGroupAssignmentService
    {
        Task<AppResponse<GroupAssignmentRequestDto>> AddUpdateGroupAssignment(GroupAssignmentRequestDto request);
        Task<PagedResultDto<GroupAssignmentResponseDto>> GetAllGroupAssignment(GroupAssignmentFilterDto request);
        Task<AppResponse<GroupAssignmentResponse>> GetGroupAssignmmentById(int Id);
        Task<AppResponse<string>> ActiveInactiveGroupAssignmment(GroupAssignmentActiveDto request);
        Task<AppResponse<string>> DeleteGroupAssignmment(GroupAssignmentActiveDto request);

        //Enrollment
        Task<AppResponse<string>> AddUpdateEnrollement(EnrollmentRequestDto request);
        Task<AppResponse<string>> DeleteEnrollment(EnrollmentActiveDto enrollmentActiveDto);
        Task<PagedResultDto<EnrollementResponseDto>> GetAllEnrollement(EnrollmentFilterDto enrollmentFilterDto);

    }
}
