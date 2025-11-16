using System;

namespace pain
{
    class StudentManagementException : ApplicationException
    {
        public string StudentName { get; set; }
        public StudentManagementException(string message, string studentName = "unknown") : base(message)
        {
            StudentName = studentName;
        }
    }

    class InvalidGradeException : StudentManagementException
    {
        public InvalidGradeException(string message, string studentName = "unknown") : base(message, studentName) { }
    }

    class Student
    {
        string lastName;
        string firstName;
        string middleName;
        string birthDate;
        string address;
        string phone;
        string grades;

        public string Name
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string Lastname
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public int Age
        {
            get
            {
                string[] parts = birthDate.Split('.');
                if (parts.Length == 3)
                {
                    int val = 0;
                    for (int i = 0; i < parts[2].Length; i++)
                    {
                        val = val * 10 + (parts[2][i] - '0');
                    }
                    return DateTime.Now.Year - val;
                }
                return 0;
            }
        }

        public double AverageGrade
        {
            get { return GetAverageGrade(); }
        }

        public Student()
        {
            lastName = "unknown";
            firstName = "unknown";
            middleName = "unknown";
            birthDate = "unknown";
            address = "unknown";
            phone = "unknown";
            grades = "none";
        }

        public Student(string lastName, string firstName, string middleName) : this()
        {
            this.lastName = lastName;
            this.firstName = firstName;
            this.middleName = middleName;
        }

        public Student(string lastName, string firstName, string middleName, string birthDate, string address, string phone)
            : this(lastName, firstName, middleName)
        {
            this.birthDate = birthDate;
            this.address = address;
            this.phone = phone;
        }

        public void SetGrades(string grades)
        {
            try
            {
                if (grades == null || grades == "")
                    throw new InvalidGradeException("grades cannot be empty", lastName);

                string[] parts = grades.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string trimmed = "";
                    for (int j = 0; j < parts[i].Length; j++)
                    {
                        if (parts[i][j] != ' ')
                            trimmed += parts[i][j];
                    }

                    int val = 0;
                    bool valid = true;

                    for (int k = 0; k < trimmed.Length; k++)
                    {
                        if (trimmed[k] < '0' || trimmed[k] > '9')
                        {
                            valid = false;
                            break;
                        }
                        val = val * 10 + (trimmed[k] - '0');
                    }

                    if (!valid)
                        throw new InvalidGradeException("grade must be a number", lastName);

                    if (val < 1 || val > 5)
                        throw new InvalidGradeException("grade must be from 1 to 5", lastName);
                }
                this.grades = grades;
            }
            catch (InvalidGradeException ex)
            {
                Console.WriteLine("an error occurred " + ex.Message + " student " + ex.StudentName);
            }
            finally
            {
                Console.WriteLine("finally");
            }
        }

        private double GetAverageGrade()
        {
            if (grades == null || grades == "none")
                return 0;

            string[] parts = grades.Split(',');
            double sum = 0;
            int count = 0;

            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = "";
                for (int j = 0; j < parts[i].Length; j++)
                {
                    if (parts[i][j] != ' ')
                        trimmed += parts[i][j];
                }

                int val = 0;
                for (int k = 0; k < trimmed.Length; k++)
                {
                    val = val * 10 + (trimmed[k] - '0');
                }

                sum += val;
                count++;
            }

            if (count == 0) return 0;
            return sum / count;
        }

        public override string ToString()
        {
            return "student " + lastName + " " + firstName + " avg=" + AverageGrade;
        }

        public static bool operator ==(Student s1, Student s2)
        {
            if (ReferenceEquals(s1, s2)) return true;
            if ((object)s1 == null || (object)s2 == null) return false;
            return s1.GetAverageGrade() == s2.GetAverageGrade();
        }

        public static bool operator !=(Student s1, Student s2)
        {
            return !(s1 == s2);
        }

        public static bool operator true(Student s)
        {
            return s.GetAverageGrade() >= 4;
        }

        public static bool operator false(Student s)
        {
            return s.GetAverageGrade() < 4;
        }

        public override bool Equals(object obj)
        {
            if (obj is Student)
                return this == (Student)obj;
            return false;
        }

        public override int GetHashCode()
        {
            return (int)GetAverageGrade();
        }
    }

    class Group
    {
        string name;
        Student[] students;
        int count;
        string specialization;
        int course;

        public int Count
        {
            get { return count; }
        }

        public string Specialization
        {
            get { return specialization; }
            set { specialization = value; }
        }

        public int Course
        {
            get { return course; }
            set { course = value; }
        }

        public Student this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return students[index];
                else
                    return null;
            }
            set
            {
                if (index >= 0 && index < students.Length)
                {
                    students[index] = value;
                    if (index >= count) count = index + 1;
                }
            }
        }

        public Group(string name, int size)
        {
            this.name = name;
            students = new Student[size];
            count = 0;
        }

        public void AddStudent(Student s)
        {
            if (count < students.Length)
            {
                students[count] = s;
                count++;
            }
        }

        public override string ToString()
        {
            return "group " + name + " (" + count + " students, course " + course + ", spec: " + specialization + ")";
        }

        public delegate bool StudentFilter(Student student);

        public Student[] FilterStudents(StudentFilter filter)
        {
            Student[] result = new Student[count];
            int index = 0;

            for (int i = 0; i < count; i++)
            {
                if (filter(students[i]))
                {
                    result[index] = students[i];
                    index++;
                }
            }

            Student[] finalArr = new Student[index];
            for (int i = 0; i < index; i++)
                finalArr[i] = result[i];

            return finalArr;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("ivanenko", "olena", "petrivna", "12.05.2003", "kyiv", "+380111111");
            Student s2 = new Student("petrenko", "ihor", "mykolayovych", "10.10.2003", "lviv", "+380222222");

            s1.SetGrades("5, 4, 5, 3, 4");
            s2.SetGrades("5, 5, 4, 4, 5");

            Group g1 = new Group("a", 3);
            g1.Specialization = "computer science";
            g1.Course = 2;

            g1.AddStudent(s1);
            g1.AddStudent(s2);

            g1[2] = new Student("shevchenko", "taras", "hryhorovych");
            g1[2].SetGrades("4,4,5");

            var excellentStudents = g1.FilterStudents(s => s.AverageGrade >= 10);
            var startsWithB = g1.FilterStudents(s => s.Name.ToLower().StartsWith("б"));
            var noGrades = g1.FilterStudents(s => s.AverageGrade == 0);

            double avg = 0;
            for (int i = 0; i < g1.Count; i++)
                avg += g1[i].AverageGrade;
            avg /= g1.Count;

            var aboveGroupAvg = g1.FilterStudents(s => s.AverageGrade > avg);

            var longNames = g1.FilterStudents(s => s.Name.Length > 5);

            var evenGrades = g1.FilterStudents(s =>
            {
                string[] parts = s.ToString().Split(',');
                return parts.Length % 2 == 0;
            });

            var sumAbove50 = g1.FilterStudents(s =>
            {
                string[] parts = s.ToString().Split(',');
                int sum = 0;
                foreach (var p in parts)
                {
                    string t = p.Trim();
                    int v = 0;
                    for (int i = 0; i < t.Length; i++)
                        v = v * 10 + (t[i] - '0');
                    sum += v;
                }
                return sum > 50;
            });
        }
    }
}
