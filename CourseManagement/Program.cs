using System;
using CourseManagement.Models;
using CourseManagement.Repositories;

class Program
{
    static void Main()
    {
        CourseRepository repository = new CourseRepository();

        while (true)
        {
            Console.Clear();

            Console.WriteLine("1 - Add Course");
            Console.WriteLine("2 - Show Courses");
            Console.WriteLine("3 - Delete Course");
            Console.WriteLine("4 - Update Course");
            Console.WriteLine("5 - Search Course");
            Console.WriteLine("6 - Exit");


            Console.Write("Select: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:

                    Course course = new Course();

                    Console.Write("Title: ");
                    course.Title = Console.ReadLine();

                    Console.Write("Teacher: ");
                    course.Teacher = Console.ReadLine();

                    Console.Write("Price: ");
                    decimal price;

                    if (!decimal.TryParse(Console.ReadLine(), out price))
                    {
                        Console.WriteLine("Invalid Price");
                        Console.ReadKey();
                        break;
                    }

                    course.Price = price;

                    if (string.IsNullOrWhiteSpace(course.Title))
                    {
                        Console.WriteLine("Title cannot be empty");
                        Console.ReadKey();
                        break;
                    }

                    if (course.Price < 0)
                    {
                        Console.WriteLine("Price cannot be negative");
                        Console.ReadKey();
                        break;
                    }

                    repository.Add(course);

                    Console.WriteLine("Course Added Successfully");
                    Console.ReadKey();

                    break;

                case 2:

                    var courses = repository.GetAll();

                    foreach (var item in courses)
                    {
                        Console.WriteLine(
                            item.Id + " - " +
                            item.Title + " - " +
                            item.Teacher + " - " +
                            item.Price);
                    }

                    Console.ReadKey();

                    break;

                case 3:

                    Console.Write("Course Id: ");

                    int id;

                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Invalid Id");
                        Console.ReadKey();
                        break;
                    }

                    repository.Delete(id);

                    Console.WriteLine("Course Deleted");

                    Console.ReadKey();

                    break;

                case 4:

                    Course updatedCourse = new Course();

                    Console.Write("Id: ");
                    int updateId;

                    if (!int.TryParse(Console.ReadLine(), out updateId))
                    {
                        Console.WriteLine("Invalid Id");
                        Console.ReadKey();
                        break;
                    }

                    updatedCourse.Id = updateId;

                    Console.Write("New Title: ");
                    updatedCourse.Title = Console.ReadLine();

                    Console.Write("New Teacher: ");
                    updatedCourse.Teacher = Console.ReadLine();

                    Console.Write("New Price: ");
                    decimal updatePrice;

                    if (!decimal.TryParse(Console.ReadLine(), out updatePrice))
                    {
                        Console.WriteLine("Invalid Price");
                        Console.ReadKey();
                        break;
                    }

                    updatedCourse.Price = updatePrice;

                    if (string.IsNullOrWhiteSpace(updatedCourse.Title))
                    {
                        Console.WriteLine("Title cannot be empty");
                        Console.ReadKey();
                        break;
                    }

                    if (updatedCourse.Price < 0)
                    {
                        Console.WriteLine("Price cannot be negative");
                        Console.ReadKey();
                        break;
                    }

                    repository.Update(updatedCourse);

                    Console.WriteLine("Course Updated Successfully");

                    Console.ReadKey();

                    break;

                case 5:

                    Console.Write("Course Title: ");

                    string title = Console.ReadLine();

                    var result = repository.Search(title);

                    foreach (var item in result)
                    {
                        Console.WriteLine(
                            item.Id + " - " +
                            item.Title + " - " +
                            item.Teacher + " - " +
                            item.Price);
                    }

                    Console.ReadKey();

                    break;

                case 6:
                    return;




            }
        }
    }
}