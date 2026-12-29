using IcelandQ.Models;
using System.Linq;

namespace IcelandQ.Services
{
    public class QuizService
    {
        // Numero fisso di domande per ogni partita
        public const int QuestionsPerQuiz = 10;

        // Archivio completo delle domande
        private readonly List<Question> _questions = new()
        {
            new Question
            {
                Id = 1,
                Text = "Da quale lingua deriva principalmente l'islandese moderno?",
                Answers = new()
                {
                    "Antico norreno",
                    "Antico inglese",
                    "Latino medievale",
                    "Antico tedesco"
                },
                CorrectAnswer = 0,
                Explanation = "L'islandese discende dall'antico norreno, la lingua parlata dai popoli nordici durante l'epoca degli insediamenti."
            },

            new Question
            {
                Id = 2,
                Text = "Cosa indicano tradizionalmente i suffissi -son e -dóttir nei nomi islandesi?",
                Answers = new()
                {
                    "La regione di provenienza",
                    "Il mestiere della famiglia",
                    "Figlio e figlia di un genitore",
                    "Il nome del villaggio"
                },
                CorrectAnswer = 2,
                Explanation = "Il sistema patronimico utilizza -son per indicare il figlio e -dóttir per indicare la figlia di una persona."
            },

            new Question
            {
                Id = 3,
                Text = "Dove si riuniva originariamente l'antica assemblea Alþingi?",
                Answers = new()
                {
                    "Reykjavík",
                    "Þingvellir",
                    "Akureyri",
                    "Húsavík"
                },
                CorrectAnswer = 1,
                Explanation = "Alþingi venne istituita intorno al 930 e si riuniva nella pianura di Þingvellir."
            },

            new Question
            {
                Id = 4,
                Text = "Quanti sono tradizionalmente gli Yule Lads del folklore natalizio islandese?",
                Answers = new()
                {
                    "7",
                    "9",
                    "12",
                    "13"
                },
                CorrectAnswer = 3,
                Explanation = "Gli Yule Lads sono tredici figure folkloristiche che arrivano una alla volta durante il periodo natalizio."
            },

            new Question
            {
                Id = 5,
                Text = "Secondo la tradizione natalizia islandese, dove lasciano i bambini una scarpa per ricevere un regalo?",
                Answers = new()
                {
                    "Davanti alla porta",
                    "Sul davanzale della finestra",
                    "Sotto il letto",
                    "Vicino all'albero di Natale"
                },
                CorrectAnswer = 1,
                Explanation = "I bambini islandesi collocano una scarpa sul davanzale della finestra in attesa della visita degli Yule Lads."
            },

            new Question
            {
                Id = 6,
                Text = "Che cosa significa il termine Jólabókaflóð?",
                Answers = new()
                {
                    "Festa delle luci invernali",
                    "Viaggio dei racconti nordici",
                    "Alluvione di libri natalizia",
                    "Mercato dei prodotti artigianali"
                },
                CorrectAnswer = 2,
                Explanation = "Jólabókaflóð significa letteralmente 'inondazione di libri' e indica la tradizione islandese legata alla pubblicazione e allo scambio di libri durante il periodo natalizio."
            },

            new Question
            {
                Id = 7,
                Text = "In quale periodo furono composte molte delle celebri saghe islandesi medievali?",
                Answers = new()
                {
                    "VIII e IX secolo",
                    "X e XI secolo",
                    "XIII e XIV secolo",
                    "XVII e XVIII secolo"
                },
                CorrectAnswer = 2,
                Explanation = "Molte saghe islandesi furono messe per iscritto tra il XIII e il XIV secolo, raccontando anche vicende ambientate nei secoli precedenti."
            },

            new Question
            {
                Id = 8,
                Text = "Quale funzione hanno tradizionalmente le piscine pubbliche geotermiche in Islanda?",
                Answers = new()
                {
                    "Sono esclusivamente strutture sportive",
                    "Sono luoghi di socializzazione e benessere",
                    "Sono riservate ai turisti",
                    "Sono utilizzate soltanto per cure mediche"
                },
                CorrectAnswer = 1,
                Explanation = "Le piscine geotermiche sono importanti luoghi di incontro per le comunità islandesi, oltre a essere spazi dedicati al nuoto e al relax."
            },

            new Question
            {
                Id = 9,
                Text = "Che cosa significa approssimativamente il nome Laugavegur, famosa strada di Reykjavík?",
                Answers = new()
                {
                    "Strada delle montagne",
                    "Via delle cascate",
                    "Strada delle sorgenti calde",
                    "Sentiero dei ghiacciai"
                },
                CorrectAnswer = 2,
                Explanation = "Laugavegur può essere tradotto come strada delle sorgenti calde o strada del lavaggio, in riferimento alle antiche sorgenti geotermiche utilizzate per lavare i panni."
            },

            new Question
            {
                Id = 10,
                Text = "In quale anno venne proclamata la Repubblica d'Islanda?",
                Answers = new()
                {
                    "1918",
                    "1939",
                    "1944",
                    "1952"
                },
                CorrectAnswer = 2,
                Explanation = "La Repubblica d'Islanda venne proclamata il 17 giugno 1944, segnando la fine dell'unione con la Danimarca."
            },

            new Question
            {
                Id = 11,
                Text = "Qual è la capitale dell'Islanda?",
                Answers = new()
                {
                    "Akureyri",
                    "Reykjavík",
                    "Keflavík",
                    "Selfoss"
                },
                CorrectAnswer = 1,
                Explanation = "Reykjavík è la capitale e la città più popolosa dell'Islanda."
            },

            new Question
            {
                Id = 12,
                Text = "Qual è la valuta ufficiale dell'Islanda?",
                Answers = new()
                {
                    "Euro",
                    "Corona norvegese",
                    "Corona islandese",
                    "Corona danese"
                },
                CorrectAnswer = 2,
                Explanation = "La valuta islandese è la corona islandese, chiamata íslensk króna."
            },

            new Question
            {
                Id = 13,
                Text = "Come si chiama il fenomeno geologico che produce getti periodici di acqua calda e vapore?",
                Answers = new()
                {
                    "Geyser",
                    "Fiordo",
                    "Fumarola",
                    "Glaciazione"
                },
                CorrectAnswer = 0,
                Explanation = "I geyser sono manifestazioni geotermiche che espellono periodicamente acqua calda e vapore."
            },

            new Question
            {
                Id = 14,
                Text = "Qual è il ghiacciaio più grande d'Islanda?",
                Answers = new()
                {
                    "Langjökull",
                    "Mýrdalsjökull",
                    "Vatnajökull",
                    "Snæfellsjökull"
                },
                CorrectAnswer = 2,
                Explanation = "Il Vatnajökull è il ghiacciaio più esteso d'Islanda e uno dei maggiori d'Europa."
            },

            new Question
            {
                Id = 15,
                Text = "In quale oceano si trova l'Islanda?",
                Answers = new()
                {
                    "Oceano Pacifico",
                    "Oceano Atlantico",
                    "Oceano Indiano",
                    "Oceano Artico"
                },
                CorrectAnswer = 1,
                Explanation = "L'Islanda si trova nell'Atlantico settentrionale, tra la Groenlandia e l'Europa."
            },

            new Question
            {
                Id = 16,
                Text = "Qual è il nome del famoso vulcano islandese la cui eruzione del 2010 causò gravi disagi al traffico aereo europeo?",
                Answers = new()
                {
                    "Hekla",
                    "Katla",
                    "Eyjafjallajökull",
                    "Askja"
                },
                CorrectAnswer = 2,
                Explanation = "L'eruzione dell'Eyjafjallajökull del 2010 produsse una nube di cenere che interferì con il traffico aereo."
            },

            new Question
            {
                Id = 17,
                Text = "Quale animale è particolarmente associato ai paesaggi islandesi?",
                Answers = new()
                {
                    "Pinguino imperatore",
                    "Pulcinella di mare",
                    "Koala",
                    "Panda gigante"
                },
                CorrectAnswer = 1,
                Explanation = "Il pulcinella di mare, o puffin, è uno degli uccelli più caratteristici delle coste islandesi."
            },

            new Question
            {
                Id = 18,
                Text = "Come si chiama il famoso percorso turistico che comprende Þingvellir, Geysir e Gullfoss?",
                Answers = new()
                {
                    "Silver Circle",
                    "Arctic Route",
                    "Golden Circle",
                    "Diamond Route"
                },
                CorrectAnswer = 2,
                Explanation = "Il Golden Circle è uno degli itinerari turistici più conosciuti dell'Islanda."
            },

            new Question
            {
                Id = 19,
                Text = "Quale fenomeno naturale è possibile osservare in Islanda durante le notti buie e con condizioni favorevoli?",
                Answers = new()
                {
                    "Aurora boreale",
                    "Eclissi solare permanente",
                    "Pioggia di meteoriti quotidiana",
                    "Luce zodiacale costante"
                },
                CorrectAnswer = 0,
                Explanation = "L'aurora boreale è un fenomeno luminoso causato dall'interazione tra particelle cariche e atmosfera terrestre."
            },

            new Question
            {
                Id = 20,
                Text = "Quale piatto tradizionale islandese è preparato con carne di squalo fermentata?",
                Answers = new()
                {
                    "Skyr",
                    "Hákarl",
                    "Laufabrauð",
                    "Plokkfiskur"
                },
                CorrectAnswer = 1,
                Explanation = "L'hákarl è una preparazione tradizionale islandese a base di squalo fermentato e stagionato."
            },

            new Question
            {
                Id = 21,
                Text = "Quale mare si trova a nord dell'Islanda?",
                Answers = new()
                {
                    "Mar Mediterraneo",
                    "Mar dei Caraibi",
                    "Mar di Groenlandia",
                    "Mar Nero"
                },
                CorrectAnswer = 2,
                Explanation = "Il Mar di Groenlandia si trova a nord dell'Islanda, tra l'isola e la Groenlandia."
            },

            new Question
            {
                Id = 22,
                Text = "Quale organizzazione internazionale comprende l'Islanda?",
                Answers = new()
                {
                    "Unione Europea",
                    "NATO",
                    "ASEAN",
                    "Mercosur"
                },
                CorrectAnswer = 1,
                Explanation = "L'Islanda è membro della NATO dal 1949, pur non appartenendo all'Unione Europea."
            },

            new Question
            {
                Id = 23,
                Text = "Quale caratteristica geologica rende l'Islanda particolarmente attiva dal punto di vista vulcanico?",
                Answers = new()
                {
                    "Si trova su una sola placca continentale",
                    "È attraversata dalla dorsale medio-atlantica",
                    "Si trova al centro della placca euroasiatica",
                    "È situata sopra una faglia inattiva"
                },
                CorrectAnswer = 1,
                Explanation = "L'Islanda si trova sulla dorsale medio-atlantica, dove le placche nordamericana ed euroasiatica si allontanano."
            },

            new Question
            {
                Id = 24,
                Text = "Qual è il nome della famosa cascata islandese conosciuta come 'Cascata degli Dei'?",
                Answers = new()
                {
                    "Skógafoss",
                    "Seljalandsfoss",
                    "Goðafoss",
                    "Dettifoss"
                },
                CorrectAnswer = 2,
                Explanation = "Goðafoss significa 'cascata degli Dei' ed è una delle cascate più conosciute dell'Islanda."
            },

            new Question
            {
                Id = 25,
                Text = "Quale prodotto lattiero-caseario è particolarmente diffuso nella tradizione alimentare islandese?",
                Answers = new()
                {
                    "Skyr",
                    "Mascarpone",
                    "Ricotta",
                    "Gorgonzola"
                },
                CorrectAnswer = 0,
                Explanation = "Lo skyr è un prodotto lattiero-caseario tradizionale islandese, dalla consistenza densa e ricco di proteine."
            },

            new Question
            {
                Id = 26,
                Text = "Quale lingua viene parlata principalmente in Islanda?",
                Answers = new()
                {
                    "Danese",
                    "Norvegese",
                    "Islandese",
                    "Svedese"
                },
                CorrectAnswer = 2,
                Explanation = "L'islandese è la lingua ufficiale e principale del Paese."
            },

            new Question
            {
                Id = 27,
                Text = "Quale fenomeno caratterizza le giornate estive islandesi?",
                Answers = new()
                {
                    "Il sole di mezzanotte",
                    "La notte polare",
                    "L'assenza totale di luce",
                    "Le eclissi quotidiane"
                },
                CorrectAnswer = 0,
                Explanation = "Durante l'estate, soprattutto nei pressi del solstizio, le notti islandesi diventano molto luminose e il sole resta visibile per gran parte della notte."
            },

            new Question
            {
                Id = 28,
                Text = "Quale parco nazionale islandese è famoso per il paesaggio in cui si incontrano le placche tettoniche?",
                Answers = new()
                {
                    "Vatnajökull",
                    "Þingvellir",
                    "Snæfellsjökull",
                    "Jökulsárgljúfur"
                },
                CorrectAnswer = 1,
                Explanation = "Il parco nazionale di Þingvellir si trova in una zona geologica legata alla separazione delle placche nordamericana ed euroasiatica."
            },

            new Question
            {
                Id = 29,
                Text = "Quale animale viene tradizionalmente allevato in Islanda ed è noto per il suo mantello resistente al freddo?",
                Answers = new()
                {
                    "Cammello",
                    "Pecora islandese",
                    "Alpaca",
                    "Yak"
                },
                CorrectAnswer = 1,
                Explanation = "La pecora islandese è una razza allevata da secoli sull'isola ed è adattata al clima rigido."
            },

            new Question
            {
                Id = 30,
                Text = "Quale città islandese è spesso considerata la capitale del nord del Paese?",
                Answers = new()
                {
                    "Vík",
                    "Höfn",
                    "Akureyri",
                    "Keflavík"
                },
                CorrectAnswer = 2,
                Explanation = "Akureyri è uno dei principali centri urbani dell'Islanda settentrionale ed è spesso chiamata la capitale del nord."
            }
        };

        // Estrae 10 domande casuali senza ripetizioni
        public List<Question> GetRandomQuestions()
        {
            return _questions
                .OrderBy(q => Random.Shared.Next())
                .Take(QuestionsPerQuiz)
                .ToList();
        }

        // Cerca una domanda tramite il suo ID
        public Question? GetQuestionById(int id)
        {
            return _questions.FirstOrDefault(q => q.Id == id);
        }

        // Restituisce una domanda in base al suo indice
        public Question? GetQuestion(int index)
        {
            if (index < 0 || index >= _questions.Count)
            {
                return null;
            }

            return _questions[index];
        }

        // Restituisce il numero totale delle domande nell'archivio
        public int GetTotalQuestions()
        {
            return _questions.Count;
        }
    }
}