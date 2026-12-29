using IcelandQ.Models;
using IcelandQ.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace IcelandQ.Controllers
{
    public class QuizController : Controller
    {
        private readonly QuizService _quizService;

        public QuizController(QuizService quizService)
        {
            _quizService = quizService;
        }

        // Recupera gli ID delle domande dalla sessione.
        // Se non esistono, ne estrae 10 casualmente.
        private List<int> GetOrCreateQuestionIds()
        {
            var serializedIds = HttpContext.Session.GetString("QuestionIds");

            if (!string.IsNullOrEmpty(serializedIds))
            {
                try
                {
                    var savedIds =
                        JsonSerializer.Deserialize<List<int>>(serializedIds);

                    if (savedIds != null &&
                        savedIds.Count == QuizService.QuestionsPerQuiz &&
                        savedIds.Distinct().Count() == savedIds.Count &&
                        savedIds.All(id => _quizService.GetQuestionById(id) != null))
                    {
                        return savedIds;
                    }
                }
                catch (JsonException)
                {
                    // Se i dati salvati non sono validi,
                    // viene generata una nuova selezione.
                }
            }

            var questions = _quizService.GetRandomQuestions();

            var questionIds = questions
                .Select(q => q.Id)
                .ToList();

            HttpContext.Session.SetString(
                "QuestionIds",
                JsonSerializer.Serialize(questionIds)
            );

            return questionIds;
        }

        // Visualizzazione della domanda corrente
        [HttpGet]
        public IActionResult Index()
        {
            var questionIds = GetOrCreateQuestionIds();

            int index =
                HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            int score =
                HttpContext.Session.GetInt32("Score") ?? 0;

            // Verifica se tutte le 10 domande sono state completate
            if (index >= questionIds.Count)
            {
                return RedirectToAction("Result");
            }

            // Recupera la domanda tramite il suo ID
            var question =
                _quizService.GetQuestionById(questionIds[index]);

            if (question == null)
            {
                return RedirectToAction("Result");
            }

            int? selectedAnswer =
                HttpContext.Session.GetInt32("SelectedAnswer");

            int? correct =
                HttpContext.Session.GetInt32("IsCorrect");

            var model = new QuizViewModel
            {
                CurrentQuestion = question,
                CurrentQuestionIndex = index,
                TotalQuestions = questionIds.Count,
                Score = score,
                SelectedAnswer = selectedAnswer,
                IsCorrect = correct.HasValue ? correct == 1 : null
            };

            return View(model);
        }

        // Verifica della risposta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Answer(int selectedAnswer)
        {
            var questionIds = GetOrCreateQuestionIds();

            int index =
                HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            // Verifica che la partita non sia terminata
            if (index >= questionIds.Count)
            {
                return RedirectToAction("Result");
            }

            // Evita risposte multiple alla stessa domanda
            if (HttpContext.Session.GetInt32("IsCorrect") != null)
            {
                return RedirectToAction("Index");
            }

            var question =
                _quizService.GetQuestionById(questionIds[index]);

            if (question == null)
            {
                return RedirectToAction("Index");
            }

            // Controlla che la risposta selezionata sia valida
            if (selectedAnswer < 0 ||
                selectedAnswer >= question.Answers.Count)
            {
                return RedirectToAction("Index");
            }

            bool isCorrect =
                selectedAnswer == question.CorrectAnswer;

            int score =
                HttpContext.Session.GetInt32("Score") ?? 0;

            if (isCorrect)
            {
                score++;
            }

            // Salva i dati della risposta nella sessione
            HttpContext.Session.SetInt32("Score", score);

            HttpContext.Session.SetInt32(
                "SelectedAnswer",
                selectedAnswer
            );

            HttpContext.Session.SetInt32(
                "IsCorrect",
                isCorrect ? 1 : 0
            );

            return RedirectToAction("Index");
        }

        // Passaggio alla domanda successiva
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Next()
        {
            // Non permette di procedere senza aver risposto
            if (HttpContext.Session.GetInt32("IsCorrect") == null)
            {
                return RedirectToAction("Index");
            }

            int index =
                HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            index++;

            HttpContext.Session.SetInt32(
                "CurrentQuestionIndex",
                index
            );

            // Rimuove i dati della risposta precedente
            HttpContext.Session.Remove("SelectedAnswer");
            HttpContext.Session.Remove("IsCorrect");

            return RedirectToAction("Index");
        }

        // Risultato finale
        [HttpGet]
        public IActionResult Result()
        {
            var questionIds = GetOrCreateQuestionIds();

            int index =
                HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            // Impedisce di visualizzare il risultato prima della fine
            if (index < questionIds.Count)
            {
                return RedirectToAction("Index");
            }

            int score =
                HttpContext.Session.GetInt32("Score") ?? 0;

            return View(new QuizViewModel
            {
                Score = score,
                TotalQuestions = questionIds.Count,
                IsFinished = true
            });
        }

        // Riavvio del quiz
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Restart()
        {
            // Cancella punteggio, indice e ID delle domande precedenti
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
    }
}