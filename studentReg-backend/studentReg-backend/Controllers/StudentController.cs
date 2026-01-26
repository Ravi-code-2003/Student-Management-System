using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using studentReg_backend.Model;
using studentReg_backend.Repo;

namespace studentReg_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepo repo;

        public StudentController(IStudentRepo repo)
        {
            this.repo = repo;
        }

        [HttpGet("GetAll")]

        public async Task <ActionResult> GetAll()
        {
            var list = await this.repo.GetAll();
            if (list != null)
            {
                return Ok(list);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("GetById/{Id}")]

        public async Task<ActionResult> GetById(int Id)
        {
            var list = await this.repo.GetbyId(Id);
            if (list != null)
            {
                return Ok(list);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpGet("GetByTelephone/{telephone}")]

        public async Task<ActionResult> GetByTelephone(string telephone)
        {
            var student = await this.repo.GetByTelephone(telephone);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            else
            {
                return Ok(student);
            }
        }


        [HttpPost("Create")]
        public async Task<ActionResult> Create([FromBody] Student student)
        {
            var result = await this.repo.Create(student);
            return Ok(result);
        }



        [HttpPut("Update")]
        public async Task<ActionResult> Update([FromBody] Student student, int Id)
        {
            var result = await this.repo.Update(student, Id);
            return Ok(result);
        }


        [HttpDelete("Remove")]
        public async Task<ActionResult> Remove(int Id)
        {
            var result = await this.repo.Remove(Id);
            return Ok(result);
        }
    }

}
