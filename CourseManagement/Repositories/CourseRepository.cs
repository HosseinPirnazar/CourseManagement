using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseManagement.Interfaces;
using CourseManagement.Models;
using System.Data.SqlClient;
using CourseManagement.Data;

namespace CourseManagement.Repositories
{
    public class CourseRepository : ICourseRepository
    {

        public void Add(Course course)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbHelper.ConnectionString))
            {
                string query =
                    "INSERT INTO Courses (Title, Teacher, Price) VALUES (@Title, @Teacher, @Price)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Title", course.Title);
                command.Parameters.AddWithValue("@Teacher", course.Teacher);
                command.Parameters.AddWithValue("@Price", course.Price);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public List<Course> GetAll()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection connection =
                   new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "SELECT * FROM Courses";

                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Course course = new Course();

                    course.Id = (int)reader["Id"];
                    course.Title = reader["Title"].ToString();
                    course.Teacher = reader["Teacher"].ToString();
                    course.Price = (decimal)reader["Price"];

                    courses.Add(course);
                }
            }

            return courses;
        }


        public void Delete(int id)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "DELETE FROM Courses WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }


        public void Update(Course course)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbHelper.ConnectionString))
            {
                string query =
                    "UPDATE Courses SET Title = @Title, Teacher = @Teacher, Price = @Price WHERE Id = @Id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", course.Id);
                command.Parameters.AddWithValue("@Title", course.Title);
                command.Parameters.AddWithValue("@Teacher", course.Teacher);
                command.Parameters.AddWithValue("@Price", course.Price);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }


        public List<Course> Search(string title)
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection connection =
                   new SqlConnection(DbHelper.ConnectionString))
            {
                string query =
                    "SELECT * FROM Courses WHERE Title LIKE @Title";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Title", "%" + title + "%");

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Course course = new Course();

                    course.Id = (int)reader["Id"];
                    course.Title = reader["Title"].ToString();
                    course.Teacher = reader["Teacher"].ToString();
                    course.Price = (decimal)reader["Price"];

                    courses.Add(course);
                }
            }

            return courses;
        }
      
    }
}
