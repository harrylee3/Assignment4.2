using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4._2
{
    public class Student
    {
        public int StudentId { get; set; }
        public double GPA { get; set; }
        public string? StudentFirstName { get; set; }
        public string? StudentLastName { get; set; }

        public Student(int studentId, double gpa, string studentFirstName, string studentLastName)
        {
            StudentId = studentId;
            GPA = gpa;
            StudentFirstName = studentFirstName;
            StudentLastName = studentLastName;}
    }
}
