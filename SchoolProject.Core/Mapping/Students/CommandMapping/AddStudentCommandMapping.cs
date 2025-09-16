using AutoMapper;
using SchoolProject.Core.Features.Student.Commands.Models;
using SchoolProject.Core.Features.Student.Queries.Results;
using SchoolProject.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Core.Mapping.Students
{
    public partial class StudentProfile 
    {
        public void AddStudentCommandMapping()
        {
            CreateMap<AddStudentCommand, Student>().ForMember(x => x.DID, opt => opt.MapFrom(src => src.DepartmentId));

        }
    }
}
