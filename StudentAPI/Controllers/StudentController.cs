using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Interface;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Authorize]
    //[Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentInterface _studentInterface;
        public StudentController(IStudentInterface studentInterface)
        {
           _studentInterface = studentInterface; 
        }
        [Route("Api/CreateStudent"),HttpPost]
        public async Task<IActionResult> CreateStudent(CreateStudentRequest request)
        {
            var res=await _studentInterface.CreateStudent(request);
            return  Ok(res);
        }

        [Route("Api/SelectAllStudent"),HttpPost]
        public async Task<IActionResult> StudentList()
        {
            var res = await _studentInterface.StudentList();
            return Ok(res);
        }

        [Route("Api/UpdateStudent"),HttpPost]
        public async Task<IActionResult> UpdateStudent(UpdateStudentRequest request)
        {
            var res = await _studentInterface.UpdateStudent(request);
            return Ok(res);
        }

        [Route("Api/SelectOneStudent"),HttpPost]
        public async Task<IActionResult> SelectOneStudent(int? id)
        {
            var res = await _studentInterface.SelectOneStudent(id);
            return Ok(res);
        }

        [Route("Api/DeleteStudent"),HttpPost]
        public async Task<IActionResult> DeleteStudent(int? id)
        {
            var res= await _studentInterface.DeleteStudent(id);
            return Ok(res);
        }
    }
}
