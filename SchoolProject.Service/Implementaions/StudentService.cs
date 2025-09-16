using Microsoft.EntityFrameworkCore;
using SchoolProject.Data.Entities;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Service.Implementaions
{
    public class StudentService : IStudentService
    {
        #region fields
        private readonly IStudentRepository _StudentRepository;
        #endregion
        #region constructor
        public StudentService(IStudentRepository studentRepository)
        {
            _StudentRepository = studentRepository;
        }

        public async Task<Student> GetStudentByIdAsync(int Id)
        {
            var student = _StudentRepository.GetTableNoTracking().
                                                   Include(x => x.Department).Where(x => x.StudID.Equals(Id)).FirstOrDefault();
            return student;
        }
        #endregion
        #region methods
        public async Task<List<Student>> GetStudentsListAsync()
        {
         return  await _StudentRepository.GetStudentsListAsync();
        }

       public async Task<string> AddAsync(Student std)
        {
            //check if name exist or not 
            var student = _StudentRepository.GetTableNoTracking().Where(x => x.Name.Equals(std.Name)).FirstOrDefault();
            if (student != null) return "Exist";
            await _StudentRepository.AddAsync(std);
            return "success";

            //add user 
        }
        #endregion
    }
}
