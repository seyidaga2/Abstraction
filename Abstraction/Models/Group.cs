namespace Abstraction.Models
{
    internal class Group
    {
        public string GroupNo { get; private set; }
        private Student[] _students;
        public int StudentLimit { get; private set; }
        private int _studentCount = 0;

        public Group(string groupNo, int studentLimit)
        {
            if (CheckGroupNo(groupNo))
            {
                GroupNo = groupNo;
                Console.WriteLine("Group created successfully");
            }
            else
            {
                Console.WriteLine("Group number format is invalid");
                return;
            }

            if (studentLimit >= 5 && studentLimit <= 18)
            {
                StudentLimit = studentLimit;
                _students = new Student[studentLimit];
            }
            else
            {
                Console.WriteLine("Student limit must be between 5 and 18");
                StudentLimit = 5; 
                _students = new Student[StudentLimit];
            }
        }

        public bool CheckGroupNo(string groupNo)
        {
            return groupNo.Length == 5 &&
                   char.IsUpper(groupNo[0]) &&
                   char.IsUpper(groupNo[1]) &&
                   char.IsDigit(groupNo[2]) &&
                   char.IsDigit(groupNo[3]) &&
                   char.IsDigit(groupNo[4]);
        }

        public void AddStudent(Student student)
        {
            if (_studentCount < StudentLimit)
            {
                _students[_studentCount++] = student;
                Console.WriteLine($"{student.FullName} added to group {GroupNo}");
            }
            else
            {
                Console.WriteLine("Group is full");
            }
        }

        public Student GetStudent(int id)
        {
            for (int i = 0; i < _studentCount; i++)
            {
                if (_students[i].Id == id)
                    return _students[i];
            }
            return null;
        }

        public Student[] GetAllStudents()
        {
            Student[] result = new Student[_studentCount];
            for (int i = 0; i < _studentCount; i++)
                result[i] = _students[i];
            return result;
        }
    }
}
