namespace StudentAPI.Models
{
    #region Request Response Create API
    public class CreateStudentRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Dob { get; set; }
        public string Branch { get; set; }
        public string Mobile { get; set; }
        public bool IsActive {  get; set; }
    }

    public class CreateStudentResponse
    {
        public string Message {  get; set; }
        public bool Success {  get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Dob { get; set; }
        public string Branch { get; set; }
        public string Mobile { get; set; }
        public bool IsActive { get; set; }

    }

    public class CommonResponse
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public int Code { get; set; }
    }

    #endregion

    #region Request Of Student List
    public class StudentListResponse
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public int Code { get; set; }
        public List<StudentData> StudentData { get; set; }
    }

    public class StudentData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Dob { get; set; }
        public string Branch { get; set; }
        public string Mobile { get; set; }
        public bool IsActive { get; set; }
    }

    public class BasicStudentData
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public int Code { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Dob { get; set; }
        public string Branch { get; set; }
        public string Mobile { get; set; }
        public bool IsActive { get; set; }
    }
    #endregion

    #region Update Student Request Model
    public class UpdateStudentRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Dob { get; set; }
        public string Branch { get; set; }
        public string Mobile { get; set; }
        public bool IsActive { get; set; }
    }
    #endregion
}
