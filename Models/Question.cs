namespace IcelandQ.Models
{
    public class Question
    {
        public int Id { get; set; }

        public string Text { get; set; } = "";

        public List<string> Answers { get; set; } = new();

        public int CorrectAnswer { get; set; }

        public string Explanation { get; set; } = "";
    }
}
