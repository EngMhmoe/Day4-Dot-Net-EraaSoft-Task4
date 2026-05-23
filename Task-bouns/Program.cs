namespace Task_bouns
{
    #region Step 1 ==>  class Instructor
    class Instructor
    {
        //Step 1==>  Create Properties
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }



        

        //Step 2==>  Create Constructor
        public Instructor(int instructorId, string name, string specialization)
        {
            this.InstructorId = instructorId;
            this.Name = name;
            this.Specialization = specialization;
        }





        //Step 3==>  Create Methods
        public string PrintDetails()
        {
            return $"Instructor Details ==>  Id:{this.InstructorId}, Name:{this.Name}, Specialization:{this.Specialization}";
        }
    }
    #endregion





    #region Step 2 ==>  class Course
    class Course
    {
        //Step 1==>  Create Properties
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }





        //Step 2==>  Create Constructor
        public Course(int courseId, string title, Instructor instructor)
        {
            this.CourseId = courseId;
            this.Title = title;
            this.Instructor = instructor;
        }





        //Step 3==>  Create Methods
        public string PrintDetails()
        {
            return $"Course Details ==>  Id:{this.CourseId}, Title:{this.Title}, Instructor:{Instructor.Name}";
        }
    }
    #endregion





    #region Step 3 ==>  class Student
    class Student
    {
        //Step 1==>  Create Properties
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }





        //Step 2==>  Create Constructor
        public Student(int studentId, string name, int age)
        {
            this.StudentId = studentId;
            this.Name = name;
            this.Age = age;
            this.Courses = new List<Course>();
        }





        //Step 3==>  Create Methods
        public bool Enroll(Course course)    //تسجيل فى الكورس
        {
            //هل التسجيل نجح لا == ليه عشان موجود
            foreach (Course c in this.Courses)
            {
                if (c.CourseId == course.CourseId)
                    return false;
            }


            // Add course
            this.Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string coursesInfo = "";

            if (Courses.Count == 0)
            {
                coursesInfo = "No Courses";
            }
            else
            {
                foreach (Course course in this.Courses)
                {
                    coursesInfo += $"{course.Title} ";
                }
            }


            return $"Student Details ==>  Id:{this.StudentId}, Name:{this.Name}, Age:{this.Age}, Courses:{coursesInfo.ToUpper().Trim()}";
        }
    }
    #endregion





    #region Step 4 ==>  class StudentManager
    class StudentManager
    {
        //Step 1==>  Create Properties
        public List<Instructor> Instructors { get; set; }
        public List<Course> Courses { get; set; }
        public List<Student> Students { get; set; }





        //Step 2==>  Create Constructor
        public StudentManager()
        {
            this.Instructors = new List<Instructor>();
            this.Courses = new List<Course>();
            this.Students = new List<Student>();
        }





        //Step 3==>  Create Methods
        public bool AddInstructor(Instructor instructor)
        {
            foreach(Instructor i in this.Instructors)
            {
                if(i.InstructorId == instructor.InstructorId)
                {
                    return false;
                }
            }


            // Add Instructor
            this.Instructors.Add(instructor);
            return true;
        }

        public bool AddCourse(Course course)
        {
            foreach (Course c in this.Courses)
            {
                if (c.CourseId == course.CourseId)
                {
                    return false;
                }
            }


            // Add course
            this.Courses.Add(course);
            return true;
        }

        public bool AddStudent(Student student)
        {
            foreach (Student s in this.Students)
            {
                if (s.StudentId == student.StudentId)
                {
                    return false;
                }
            }


            // Add student
            this.Students.Add(student);
            return true;
        }


        //ابحث عن مدرس
        public Instructor FindInstructor(int instructorId)
        {
            foreach (Instructor instructor in this.Instructors)
            {
                if(instructor.InstructorId == instructorId)
                {
                    return instructor;
                }
            }

            return null;
        }

        //ابحث عن الدورة
        public Course FindCourse(int courseId, string courseTitle)
        {
            for(int i = 0; i < this.Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId || Courses[i].Title == courseTitle)
                    return Courses[i];
            }

            return null;
        }

        //البحث عن الطالب
        public Student FindStudent(int studentId , string studentName)
        {
            foreach(Student student in this.Students)
            {
                if (student.StudentId == studentId || student.Name == studentName)
                    return student;
            }

            return null;
        }


        // تسجيل الطالب في الدورة
        public bool EnrollStudentInCourse(int studentId, string studentName ,  int courseId , string courseTitle)
        {
            // Find Student
            Student student = FindStudent(studentId , studentName);

            // Find Course
            Course course = FindCourse(courseId , courseTitle);

            // Validate existence
            if(student == null  || course == null)
                return false;
            
            // Enroll student
            return student.Enroll(course);
        }

    }
    #endregion





    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Student Management System ?");
            Console.WriteLine("=======================================");




            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





            #region Step 5 ==>  Student Management System

            //New Opject is StudentManager
            StudentManager studentManagers = new StudentManager();

            bool resultConditionMenu = true;

            while(resultConditionMenu)
            {
                #region Step 1 ==>  Menu Requirements

                Console.WriteLine("\n\nMenu Requirements: ");


                string[] requirements = new string[]
                    {"1. Add Student", "2. Add Instructor", "3. Add Course", "4. Enroll Student in Course", "5. Show All Students", "6. Show All Courses", "7. Show All Instructors", "8. Find the Student by or ID Or Name", "9. Find the Course by or ID Or Name", "10. Exit"};


                foreach(string requirement in requirements)
                {
                    Console.WriteLine(requirement);
                }


                Console.Write("\nEnter Selcted Number: ");
                string n = Console.ReadLine().Trim();

                #endregion





                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                

                


                #region Step 2 ==> Conditions of operations

                switch(n)
                {
                    #region case 1 ==> Add Student == Add Instructor == Add Instructor نفس الفكره
                    case "1":

                        Console.Write("\nEnter Student Id: ");
                        int sID = Convert.ToInt32(Console.ReadLine().Trim());

                        Console.Write("Enter Student Name: ");
                        string sName = Console.ReadLine().Trim().ToLower();

                        Console.Write("Enter Student Age: ");
                        int sAge = Convert.ToInt32(Console.ReadLine().Trim());


                        Student student = new Student(sID, sName, sAge);

                        bool CheckAddStudent = studentManagers.AddStudent(student);

                        if (CheckAddStudent)
                            Console.WriteLine("==> Student Added Successfully");
                        else 
                            Console.WriteLine("==> Student Already Exists");

                    break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 2 ==> Add Instructor
                    case "2":

                        Console.Write("\nEnter Instructor Id: ");
                        int iId = Convert.ToInt32(Console.ReadLine().Trim());

                        Console.Write("Enter Instructor Name: ");
                        string iName = Console.ReadLine().Trim().ToLower();

                        Console.Write("Enter Instructor Specialization : ");
                        string iSpecialization = Console.ReadLine().Trim().ToLower();


                        Instructor instructor = new Instructor(iId, iName, iSpecialization);

                        bool CheckAddInstructor = studentManagers.AddInstructor(instructor);

                        if (CheckAddInstructor)
                            Console.WriteLine("==> Instructor Added Successfully");
                        else
                            Console.WriteLine("==> Instructor Already Exists");

                        break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 3 ==> Add Course
                    case "3":

                        Console.Write("\nEnter Course Id: ");
                        int cId = Convert.ToInt32(Console.ReadLine().Trim());

                        Console.Write("Enter Course Name: ");
                        string ctitle = Console.ReadLine().Trim().ToLower();

                        Console.Write("Enter Instructor Id: ");
                        int ciId = Convert.ToInt32(Console.ReadLine().Trim());


                        Instructor resultInstructor =  studentManagers.FindInstructor(ciId);

                        if(resultInstructor == null)
                        {
                            Console.WriteLine("==> Instructor Not Found");
                        }
                        else
                        {
                            Course course = new Course(cId, ctitle, resultInstructor);

                            bool CheckAddCourse = studentManagers.AddCourse(course);

                            if (CheckAddCourse)
                                Console.WriteLine("==> Course Added Successfully");
                            else
                                Console.WriteLine("==> Course Already Exists");
                        }

                        break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 4 ==> Enroll Student in Course
                    case "4":

                        Console.Write("\nEnter Student Id: ");
                        int sId = Convert.ToInt32(Console.ReadLine().Trim());

                        Console.Write("Enter Course Id: ");
                        int cid = Convert.ToInt32(Console.ReadLine().Trim());


                        bool isEnrolled = studentManagers.EnrollStudentInCourse(sId, "" , cid, "");

                        if (isEnrolled)
                            Console.WriteLine("==> Enrollment successful.");
                        else
                            Console.WriteLine("==> Enrollment failed");

                        break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 5 ==> Show All Students == Show All Courses == Show All Instructors نفس الفكره
                    case "5":

                        List<Student> students = studentManagers.Students;

                        if (students.Count == 0)
                        {
                            Console.WriteLine("No students found.");
                        }
                        else
                        {
                            foreach (Student s in students)
                            {
                                Console.WriteLine(s.PrintDetails());
                            }
                        }

                    break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 6==> Show All Courses
                    case "6":

                        List<Course> courses = studentManagers.Courses;

                        if (courses.Count == 0)
                        {
                            Console.WriteLine("No Courses found.");
                        }
                        else
                        {
                            foreach (Course c in courses)
                            {
                                Console.WriteLine(c.PrintDetails());
                            }
                        }

                    break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 7 ==> Show All Instructors
                    case "7":

                        List<Instructor> instructors = studentManagers.Instructors;

                        if (instructors.Count == 0)
                        {
                            Console.WriteLine("No Instructors found.");
                        }
                        else
                        {
                            foreach (Instructor i in instructors)
                            {
                                Console.WriteLine(i.PrintDetails());
                            }
                        }

                    break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 8 ==> Find the Student by or ID Or Name
                    case "8":

                        Console.WriteLine("\nSearch Student By:");
                        Console.WriteLine("==> 1 - ID");
                        Console.WriteLine("==> 2 - Name");
                        Console.Write("Choose option: ");

                        string choice = Console.ReadLine().Trim();

                        if(choice == "1")
                        {
                            Console.Write("===> Enetr Student ID: ");

                            int studentID = Convert.ToInt32(Console.ReadLine());

                            Student st = studentManagers.FindStudent(studentID, "");

                            if(st == null)
                            {
                                Console.WriteLine("Student not found.");
                            }
                            else
                            {
                                Console.WriteLine(st.PrintDetails());
                            }
                        }
                        else if(choice == "2")
                        {
                            Console.Write("===> Enetr Student Name: ");

                            string studentName = Console.ReadLine().Trim().ToLower();

                            Student st = studentManagers.FindStudent(0, studentName);

                            if (st == null)
                            {
                                Console.WriteLine("Student not found.");
                            }
                            else
                            {
                                Console.WriteLine(st.PrintDetails());
                            }
                        }
                        else Console.WriteLine($"Invalid Search Option Is: {choice}");

                        break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 9 ==> Find the Course by or ID Or Name
                    case "9":

                        Console.WriteLine("\nSearch Course By:");
                        Console.WriteLine("==> 1 - ID");
                        Console.WriteLine("==> 2 - Name");
                        Console.Write("Choose option: ");

                        string choice2 = Console.ReadLine().Trim();

                        if (choice2 == "1")
                        {
                            Console.Write("===> Enetr Course ID: ");

                            int courseID = Convert.ToInt32(Console.ReadLine());

                            Course co = studentManagers.FindCourse(courseID,"");

                            if (co == null)
                            {
                                Console.WriteLine("Course not found.");
                            }
                            else
                            {
                                Console.WriteLine(co.PrintDetails());
                            }
                        }
                        else if (choice2 == "2")
                        {
                            Console.Write("===> Enetr Course Name: ");

                            string CourseName = Console.ReadLine().Trim().ToLower();

                            Course co = studentManagers.FindCourse(0, CourseName);

                            if (co == null)
                            {
                                Console.WriteLine("Course not found.");
                            }
                            else
                            {
                                Console.WriteLine(co.PrintDetails());
                            }
                        }
                        else Console.WriteLine($"Invalid Search Option Is: {choice2}");

                        break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case 10 ==> Exit
                    case "10":

                        bool resultCondition10 = true;

                        while (resultCondition10)
                        {

                            Console.Write("\nAre you sure about checking out the menu (y/n)? ");

                            string CheckOut = Console.ReadLine().Trim().ToLower();

                            if (CheckOut == "y")
                            {
                                Console.WriteLine("==> You have logged out of the menu.");
                                resultConditionMenu = false;
                                resultCondition10 = false;
                            }
                            else if (CheckOut == "n")
                            {
                                resultConditionMenu = true;
                                resultCondition10 = false;
                            }
                            else Console.Write($"==> Error is {CheckOut}: You must choose Yes OR No \n");

                        }

                    break;
                    #endregion





                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////





                    #region case default ==> Error
                    default:

                        Console.WriteLine($"==> Error is {n}: You must choose a number from the Menu.");

                    break;
                    #endregion
                }

                #endregion
            }

            #endregion
        }
    }
}
