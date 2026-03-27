using StudentAPI.Models;

namespace StudentAPI.Interface
{
    public interface IStudentInterface
    {
        Task<CreateStudentResponse> CreateStudent(CreateStudentRequest request);
        Task<StudentListResponse> StudentList();
        Task<CommonResponse> UpdateStudent(UpdateStudentRequest request);
        Task<BasicStudentData> SelectOneStudent(int? Id);
        Task<CommonResponse> DeleteStudent(int? Id);
    }
}
