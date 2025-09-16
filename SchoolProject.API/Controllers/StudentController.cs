using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.API.Base;
using SchoolProject.Core.Features.Student.Commands.Models;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Data.AppMetaData;

namespace SchoolProject.API.Controllers
{
    [ApiController]
    public class StudentController : AppControllerBase
    {
       
        [HttpGet(Router.StudentRouting.List)]
        public async Task<IActionResult> GetStudentList()
        {
            return NewResult(await Mediator.Send(new GetStudentListQuery()));
        }
        [HttpGet(Router.StudentRouting.GetByID)]

        public async Task<IActionResult> GetStudentById( int id)
        {
            return NewResult(await Mediator.Send(new GetStudentByIdQuery() { Id = id }));
        }
    
        [HttpPost(Router.StudentRouting.Create)]
        public async Task<IActionResult> Create([FromBody] AddStudentCommand addStudentCommand)
        {
            return NewResult(await Mediator.Send(addStudentCommand));
        }

    }
}
