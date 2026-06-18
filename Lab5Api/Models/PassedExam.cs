namespace Lab5Api.Models
{
    public class PassedExam
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; }

        public int ExamId { get; set; }

        public Exam Exam { get; set; }

        public int Grade { get; set; }
    }
}
