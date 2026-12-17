using SchoolLogin.Models;

namespace SchoolLogin.Repositories
{
    public class StudentRepository
    {
        public bool StudentExists(Student student)
        {
            if (string.IsNullOrEmpty(student.Email) || string.IsNullOrEmpty(student.Password))
            {
                throw new NullReferenceException("Fill in the required fields.");
            } 

            return GetStudents().Any(x => x.Email.ToLower() == student.Email.ToLower() && x.Password == student.Password);
        }

        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>();
            students.Add(new Student() { Email = "tulio.olivieri@betrybe.com", Password = "Tulio123"});
            students.Add(new Student() { Email = "marina.novais@betrybe.com", Password = "Marina123"});
            students.Add(new Student() { Email = "jaqueline.milsted@betrybe.com", Password = "Jack123"});
            students.Add(new Student() { Email = "arthur.procopio@betrybe.com", Password = "Arthur123"});
            return students;
        }
    }
}
