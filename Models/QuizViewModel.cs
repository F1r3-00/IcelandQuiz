namespace IcelandQ.Models
{
    public class QuizViewModel
    {
        public Question? CurrentQuestion { get; set; }

        public int CurrentQuestionIndex { get; set; }

        public int TotalQuestions { get; set; }

        public int Score { get; set; }

        public bool? IsCorrect { get; set; }

        public bool IsFinished { get; set; }

        public int? SelectedAnswer { get; set; }

    }


}

