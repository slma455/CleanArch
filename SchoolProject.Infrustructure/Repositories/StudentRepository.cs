using Microsoft.EntityFrameworkCore;
using SchoolProject.Data.Entities;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Infrustructure.Data;
using SchoolProject.Infrustructure.InfraStructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infrustructure.Repositories
{
    public class StudentRepository :GenericRepositoryAsync<Student>, IStudentRepository
    {
        #region fields
        private readonly DbSet<Student> _students;
        #endregion
        #region constructor
        public StudentRepository(ApplicationDbContext dbContext):base(dbContext) {
            _students = dbContext.Set<Student>();
        }
        #endregion
        #region methods
        public async Task<List<Student>> GetStudentsListAsync()
        {
            return await _students.Include(X=>X.Department).ToListAsync();
        }
        #endregion
    }
}
