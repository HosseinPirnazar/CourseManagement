using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagement.Data
{
    public static class DbHelper
    {
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=CourseManagementDB;Trusted_Connection=True;";
    }
}