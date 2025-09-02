namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 
            public class Student
        {
            public int ID { get; set; }
            public string FName { get; set; }
            public string LName { get; set; }
            public string Address { get; set; }
            public int Age { get; set; }
            public int Dep_Id { get; set; }

            public ICollection<Stud_Course> StudentCourses { get; set; }
        }

        public class Department
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int Ins_ID { get; set; }
            public DateTime HiringDate { get; set; }

            public ICollection<Instructor> Instructors { get; set; }
        }

        public class Course
        {
            public int ID { get; set; }
            public int Duration { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public int Top_ID { get; set; }

            public ICollection<Stud_Course> StudentCourses { get; set; }
            public ICollection<Course_Inst> CourseInstructors { get; set; }
        }

        public class Instructor
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public decimal Salary { get; set; }
            public string Address { get; set; }
            public decimal HourRate { get; set; }
            public decimal Bouns { get; set; }
            public int Dept_ID { get; set; }

            public ICollection<Course_Inst> CourseInstructors { get; set; }
        }

        public class Topic
        {
            public int ID { get; set; }
            public string Name { get; set; }
        }

        public class Stud_Course
        {
            public int stud_ID { get; set; }
            public int Course_ID { get; set; }
            public decimal Grade { get; set; }
        }

        public class Course_Inst
        {
            public int inst_ID { get; set; }
            public int Course_ID { get; set; }
            public string evaluate { get; set; }
        }
        #endregion
    }
    }
}
