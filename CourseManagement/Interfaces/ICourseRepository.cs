using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseManagement.Models;

namespace CourseManagement.Interfaces
{
    public interface ICourseRepository
    {
        void Add(Course course);

        List<Course> GetAll();

        void Delete(int id);

        void Update(Course course);

        List<Course> Search(string title);
    }
}
