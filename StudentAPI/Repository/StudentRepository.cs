using Dapper;
using Microsoft.Data.SqlClient;
using StudentAPI.Interface;
using StudentAPI.Models;
using System.Data;

namespace StudentAPI.Repository
{
    public class StudentRepository : IStudentInterface
    {
        private readonly string _connectionString;
        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Constr")!;
        }
    
    #region Create Student API
    public async Task<CreateStudentResponse> CreateStudent(CreateStudentRequest request)
        {
            var response = new CreateStudentResponse();
            try
            {
                #region Adding Parameters
                var parameters = new DynamicParameters();
                parameters.Add("Name", request.Name, DbType.String);
                parameters.Add("Email", request.Email, DbType.String);
                parameters.Add("Dob", request.Dob, DbType.String);
                parameters.Add("Branch", request.Branch, DbType.String);
                parameters.Add("Mobile", request.Mobile, DbType.String);
                parameters.Add("IsActive", request.IsActive, DbType.Boolean);

                #endregion
                using (IDbConnection con = new SqlConnection(_connectionString))
                {
                    response = await con.QueryFirstAsync<CreateStudentResponse>("sp_InsertStudent", parameters, null, null, CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Code = 999;
                response.Success = false;
            }
            return response;
        }

        #endregion

        #region Student List
        public async Task<StudentListResponse> StudentList()
        {
            var response=new StudentListResponse();
            response.StudentData=new List<StudentData>();
            try
            {
                using(IDbConnection con=new SqlConnection(_connectionString))
                {
                    var responseAllData=await con.QueryAsync<BasicStudentData>("sp_SelectAllStudent",null,null,null,CommandType.StoredProcedure);
                    bool RunOnce = true;
                    foreach(var item in responseAllData)
                    {
                        if (RunOnce)
                        {
                            response.Message=item.Message;
                            response.Success=item.Success;
                            response.Code=item.Code;
                            RunOnce=false;
                        }
                        StudentData studentData = new StudentData();
                        studentData.Name=item.Name;
                        studentData.Email=item.Email;
                        studentData.Id=item.Id;
                        studentData.Mobile=item.Mobile;
                        studentData.Branch=item.Branch;
                        studentData.Dob=item.Dob;
                        studentData.IsActive=item.IsActive;
                        response.StudentData.Add(studentData);
                    }
                    return response;
                }
            }
            catch(Exception ex)
            {
                response.Code = 999;
                response.Message = ex.Message;
                response.Success=false;
                return response;
            }
        }
        #endregion

        #region Update Student
        public async Task<CommonResponse> UpdateStudent(UpdateStudentRequest request)
        {
            var response = new CommonResponse();
            try
            {
                using (IDbConnection con = new SqlConnection(_connectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Id", request.Id, DbType.Int32);
                    parameters.Add("Name", request.Name, DbType.String);
                    parameters.Add("Dob", request.Dob, DbType.String);
                    parameters.Add("Branch", request.Dob, DbType.String);
                    parameters.Add("Mobile", request.Mobile, DbType.String);
                    parameters.Add("IsActive", request.IsActive, DbType.Boolean);
                    parameters.Add("Email", request.Email, DbType.String);
                    response = await con.QueryFirstAsync<CommonResponse>("sp_UpdateStudent", parameters, null, null, CommandType.StoredProcedure);
                    return response;
                }
            }
            catch(Exception ex)
            {
                response.Code = 999;
                response.Message = ex.Message;
                response.Success = false;
                return response;
            }
           
        }
        #endregion

        #region Select One Student
        public async Task<BasicStudentData> SelectOneStudent(int? Id)
        {
            var response = new BasicStudentData();
            try
            {
                using (IDbConnection con = new SqlConnection(_connectionString))
                {
                    var parameter = new DynamicParameters();
                    parameter.Add("Id", Id);
                    response = await con.QueryFirstAsync<BasicStudentData>("sp_SelectSingleStudent", parameter, null, null, CommandType.StoredProcedure);
                    return response;
                }
            }
            catch (Exception ex)
            {

                response.Message = ex.Message;
                response.Code = 999;
                response.Success = false;
                return response;
            }
        }

        #endregion
        #region Delete Student
        public async Task<CommonResponse> DeleteStudent(int? Id)
        {
            var res=new CommonResponse();
            try
            {
                using (IDbConnection con = new SqlConnection(_connectionString))
                {
                    var parameter = new DynamicParameters();
                    parameter.Add("Id", Id);
                    res = await con.QueryFirstAsync<CommonResponse>("sp_DeleteStudent", parameter, null, null, CommandType.StoredProcedure);

                }
            }
            catch(Exception ex)
            {
                res.Message = ex.Message;
                res.Code = 999;
                res.Success = false;
            }
            return res;
        }
        #endregion
    }
}
