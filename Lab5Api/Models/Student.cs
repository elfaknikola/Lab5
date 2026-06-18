using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Lab5Api.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string StudentNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int YearOfAdmission { get; set; }

        public List<PassedExam> PassedExams { get; set; } = new List<PassedExam>();

        [NotMapped]
        public double AverageGrade
        {
            get
            {
                if (PassedExams == null || PassedExams.Count == 0)
                {
                    return 0;
                }

                return PassedExams.Average(x => x.Grade);
            }
        }
    }
}
