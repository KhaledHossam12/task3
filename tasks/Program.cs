using SchoolStudentManager;

namespace SchoolStudentManager
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();//class has all the methods 
            manager.Menu();
        }
    }
    // Student Class
    public class Student
    {
        public int StudentId;
        public string Name;
        public int Age;
        public List<Course> Courses;

        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Courses = new List<Course>();
        }
        public bool Enroll(Course course)
        {
            foreach (Course c in Courses)
            {
                if (c.CourseId == course.CourseId)
                {
                    return false;
                }
            }

            Courses.Add(course);
            return true;
        }
        public string PrintDetails()
        {
            string text = $"StudentId is :{StudentId}\n Name is :{Name}\n Age is :{Age}";
            return text;
        }
    }

    // Instructor Class  
    public class Instructor
    {
        public int InstructorId;
        public string Name;
        public string Specialization;

        public Instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;
        }
        public string PrintDetails()
        {
            string text = $"InstructorId is :{InstructorId}\n Name is :{Name}\n Specialization is :{Specialization}";
            return text;
        }
    }

    // Course Class  
    public class Course
    {
        public int CourseId;
        public string Title;
        public Instructor Instructor;

        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;
            Title = title;
            Instructor = instructor;
        }
        public string PrintDetails()
        {
            string text = $"coureid is :{CourseId}\n title is :{Title}\n instructor is :{Instructor.Name}";
            return text;
        }
    }

    // StudentManager Class  
    public class StudentManager
    {
        public void Menu() {
            int Selection;

            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find the student by id or name");
                Console.WriteLine("9. Fine the course by id or name");
                Console.WriteLine("10. Check if the student enrolled in specific course");// Bonus
                Console.WriteLine("11. Return the instructor name by course name");// Bonus
                Console.WriteLine("12. delete student");
                Console.WriteLine("13. Update student information");
                Console.WriteLine("14. Exit");
                Selection = Convert.ToInt32(Console.ReadLine());
                switch (Selection)
                {
                    case 1:
                        Console.WriteLine("enter the studentId");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter the studentage");
                        int age = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter the studentname");
                        string name = Console.ReadLine();

                        bool f = true;
                        foreach (Student student3 in Students)
                        {
                            if (id == student3.StudentId)
                            {
                                f = false;
                            }
                        }
                        if (f)
                        {
                            Student student3 = new Student(id, name, age);
                            AddStudent(student3);
                            Console.WriteLine("Added successfully");
                        }
                        else
                        {
                            Console.WriteLine("already existed");
                        }
                        break;
                    case 2:
                        Console.WriteLine("enter the instructorId");
                        int id1 = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter the instructorspecialization");
                        string specialization1 = Console.ReadLine();
                        Console.WriteLine("enter the instructorname");
                        string name1 = Console.ReadLine();
                        bool f1 = true;
                        foreach (Instructor instructor in Instructors)
                        {
                            if (id1 == instructor.InstructorId)
                            {
                                f1 = false;
                            }
                        }
                        if (f1)
                        {
                            Instructor instructor = new Instructor(id1, name1, specialization1);
                            AddInstructor(instructor);
                            Console.WriteLine("Added successfully");
                        }
                        else
                        {
                            Console.WriteLine("already existed");
                        }
                        break;
                    case 3: 

                        Console.WriteLine("Enter Course ID:");
                        int id2 = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter Course Title:");
                        string title = Console.ReadLine();

                        Console.WriteLine("Enter Instructor ID:");
                        int id3 = Convert.ToInt32(Console.ReadLine());


                        bool courseExists = false;

                        foreach (Course course in Courses)
                        {
                            if (course.CourseId == id2)
                            {
                                courseExists = true;
                                break;
                            }
                        }


                        if (courseExists)
                        {
                            Console.WriteLine("Course already exists.");
                            break;
                        }


                        Instructor instructor1 = null;


                        foreach (Instructor instructor in Instructors)
                        {
                            if (instructor.InstructorId == id3)
                            {
                                instructor1 = instructor;
                                break;
                            }
                        }


                        if (instructor1 == null)
                        {
                            Console.WriteLine("Instructor not found.");
                        }
                        else
                        {
                            Course course = new Course(id2, title, instructor1);
                            AddCourse(course);
                            Console.WriteLine("Added successfully.");
                        }

                        break;
                    case 4:
                        Console.WriteLine("Enter Student ID:");
                        int studentId = Convert.ToInt32(Console.ReadLine());
                        bool k1 = false;
                       foreach(Student student1 in Students)
                        {
                            if (studentId == student1.StudentId)
                            {
                                k1 = true;  
                            }
                        }

                        Console.WriteLine("Enter Course ID:");
                        int courseId = Convert.ToInt32(Console.ReadLine());

                        bool k2 = false;
                        foreach (Course course in Courses)
                        {
                            if (courseId == course.CourseId)
                            {
                                k2 = true;
                            }
                        }

                        if (!k1)
                        {
                            Console.WriteLine("Student not found.");
                        }
                        else if (!k2)
                        {
                            Console.WriteLine("Course not found.");
                        }
                        else
                        {
                            if (EnrollStudentInCourse(studentId, courseId))
                            {
                                Console.WriteLine("Added successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Student already enrolled in this course.");
                            }
                        }

                        break;
                        /* ai function is good
                          
                         case 4:

                        Console.WriteLine("Enter Student ID:");
                        int studentId = Convert.ToInt32(Console.ReadLine());


                        Student student = FindStudent(studentId);


                        if (student == null)
                        {
                            Console.WriteLine("Student not found.");
                            break;
                        }


                        Console.WriteLine("Enter Course ID:");
                        int courseId = Convert.ToInt32(Console.ReadLine());


                        Course course = FindCourse(courseId);


                        if (course == null)
                        {
                            Console.WriteLine("Course not found.");
                            break;
                        }


                        if (student.Enroll(course))
                        {
                            Console.WriteLine("Student enrolled successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Student already enrolled in this course.");
                        }


                        break;*/
                    case 5:
                        if (Students.Count == 0)
                        {
                            Console.WriteLine("No students found.");
                        }
                        else
                        {
                            foreach (Student student22 in Students)
                            {
                                Console.WriteLine($"Name: {student22.Name}");
                                Console.WriteLine($"ID: {student22.StudentId}");
                                Console.WriteLine($"Age: {student22.Age}");
                                Console.WriteLine("=======================");
                            }
                        }
                        break;
                    case 6:
                        if (Courses.Count == 0)
                        {
                            Console.WriteLine("No courses found.");
                        }
                        else
                        {
                            foreach (Course course in Courses)
                            {
                                Console.WriteLine($"Title: {course.Title}");
                                Console.WriteLine($"ID: {course.CourseId}");
                                Console.WriteLine($"Instructor: {course.Instructor.Name}");
                                Console.WriteLine("=======================");
                            }
                        }
                        break;
                    case 7:
                        if (Instructors.Count == 0)
                        {
                            Console.WriteLine("No instructors found.");
                        }
                        else
                        {
                            foreach (Instructor instructor in Instructors)
                            {
                                Console.WriteLine($"Name: {instructor.Name}");
                                Console.WriteLine($"ID: {instructor.InstructorId}");
                                Console.WriteLine($"Specialization: {instructor.Specialization}");
                                Console.WriteLine("=======================");
                            }
                        }
                        break;
                    case 8:

                        Console.WriteLine("Enter Student ID or Name:");
                        string input = Console.ReadLine();

                        bool found = false;

                        foreach (Student stu in Students)
                        {
                            if (stu.StudentId.ToString() == input || stu.Name == input)
                            {
                                Console.WriteLine(stu.PrintDetails());
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Student not found.");
                        }

                        break;
                    case 9:

                        Console.WriteLine("Enter Course ID or Name:");
                        string input1 = Console.ReadLine();

                        bool found1 = false;

                        foreach (Course course in Courses)
                        {
                            if (course.CourseId.ToString() == input1 || course.Title == input1)
                            {
                                Console.WriteLine(course.PrintDetails());
                                found1 = true;
                                break;
                            }
                        }

                        if (!found1)
                        {
                            Console.WriteLine("Course not found.");
                        }

                        break;
                    case 10:
                        Console.WriteLine("enter the courseid");
                        int Coid= Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter the studentid");
                        int stid= Convert.ToInt32(Console.ReadLine());
                        Student student = FindStudent(stid);
                        if (student == null)
                        {
                            Console.WriteLine("Student not found.");
                            break;
                        }
                        bool enrolled= false;
                        foreach(Course course in student.Courses)
                        {
                            if (course.CourseId == Coid)
                            {
                                enrolled = true;
                                break;
                            }
                        }
                        if (enrolled)
                        {
                            Console.WriteLine("This student is enrolled in this course.");
                        }
                        else
                        {
                            Console.WriteLine("This student is not enrolled in this course.");
                        }


                        break;
                    case 11:
                        Console.WriteLine("enter the coursename");
                        string cooname= Console.ReadLine();
                        string s = null;
                        bool b= false;
                        foreach(Course course in Courses)
                        {
                            if(cooname == course.Title)
                            {
                                s=course.Instructor.Name;
                                b=true; 
                                break;
                            }
                        }
                        if (b)
                        {
                            Console.WriteLine($"the instructor name is {s}");
                        }
                        else
                        {
                            Console.WriteLine("not found");
                        }

                            break;
                    case 12:
                        Console.WriteLine("enter the studentid");
                        int stuid1 = Convert.ToInt32(Console.ReadLine());
                        Student stude1 = FindStudent(stuid1);
                        if (stude1 == null)
                        {
                            Console.WriteLine("student not found");
                        }
                        else
                        {
                            stude1.Courses.Clear();
                            Students.Remove(stude1);
                            Console.WriteLine("removed succeded");
                        }

                            break;
                    case 13:
                        Console.WriteLine("enter the studentid");
                        int stuid=Convert.ToInt32 (Console.ReadLine());
                        Student stude= FindStudent(stuid);
                        if (stude == null)
                        {
                            Console.WriteLine("student not found");
                        }
                        else
                        {
                            Console.WriteLine("enter new name");
                            string newName=Console.ReadLine();
                            stude.Name = newName;

                            Console.WriteLine("enter new age");
                            int newAge=Convert.ToInt32 (Console.ReadLine());
                            stude.Age = newAge;

                            Console.WriteLine("Updated successfully.");
                        }
                            break;

                    case 14:
                        Console.WriteLine("end of the program");

                        break;


                }
            } while (Selection != 14);
        }  
        public List<Student> Students;
        public List<Course> Courses;
        public List<Instructor> Instructors;

        public StudentManager()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<Instructor>();
        }
        public bool AddStudent(Student student)
        {
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }
        public Student? FindStudent(int studentId)
        {
            foreach (Student student in Students)
            {
                if (student.StudentId == studentId)
                {
                    return student;
                }

            }
            return null;

        }
        public Course? FindCourse(int courseId)
        {
            foreach (Course course in Courses)
            {
                if (course.CourseId == courseId)
                {
                    return course;
                }

            }
            return null;
        }
        public Instructor? FindInstructor(int instructorId)
        {
            foreach (Instructor instructor in Instructors)
            {
                if (instructor.InstructorId == instructorId)
                {
                    return instructor;
                }
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student == null || course == null)
            {
                return false;
            }
            return student.Enroll(course);


        }
    }
}
