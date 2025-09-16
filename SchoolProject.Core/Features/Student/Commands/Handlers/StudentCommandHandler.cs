using AutoMapper;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Student.Commands.Models;
using SchoolProject.Service.Abstracts;
using StudentEntity = SchoolProject.Data.Entities.Student;

using SchoolProject.Service.Implementaions;
using SchoolProject.Data.Entities; // Add this using directive
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Core.Features.Student.Commands.Handlers
{
    public class StudentCommandHandler : ResponseHandler, IRequestHandler<AddStudentCommand, Response<string>>
    {
        #region fields
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        #endregion


        #region ctor
        public StudentCommandHandler(IStudentService studentService , IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;

        }
        #endregion

        #region handle functions 
        #endregion
        public async Task<Response<string>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate request
                if (request == null)
                    return BadRequest<string>("Request cannot be null");

                // Mapping between request and response 
                var studentmapper = _mapper.Map<StudentEntity>(request);

                // Validate mapping result
                if (studentmapper == null)
                    return BadRequest<string>("Mapping failed - check AutoMapper configuration");

                var result = await _studentService.AddAsync(studentmapper);

                // Check condition and return appropriate response
                if (result == "Exist")
                    return UnprocessableEntity<string>("Name already exists");

                if (result == "success")
                    return Success("Added successfully");

                return BadRequest<string>("Operation failed");
            }
            catch (Exception ex)
            {
                return BadRequest<string>($"Error: {ex.Message}");
            }
        }
    }
}
