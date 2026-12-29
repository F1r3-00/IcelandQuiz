using IcelandQ.Models;
using System.Linq;

namespace IcelandQ.Services
{
    public class QuizService
    {
        // Numero fisso di domande per ogni partita
        public const int QuestionsPerQuiz = 10;

        // Archivio di curiosità islandesi, con domande accessibili e tono leggero
        private readonly List<Question> _questions = new()
        {
            new Question
            {
                Id = 1,
                Text = "In Islanda, cosa puoi trovare facilmente per rilassarti anche quando fuori fa un freddo notevole?",
                Answers = new()
                {
                    "Una piscina geotermica calda",
                    "Una spiaggia tropicale con palme",
                    "Una sauna alimentata da tostapane",
                    "Una vasca piena di ghiaccio tritato"
                },
                CorrectAnswer = 0,
                Explanation = "Le piscine geotermiche sono molto diffuse e fanno parte della vita quotidiana islandese: acqua calda, chiacchiere e freddo fuori."
            },

            new Question
            {
                Id = 2,
                Text = "Quale animale islandese è famoso per avere cinque andature, una delle quali sembra quasi un passo da ballerino?",
                Answers = new()
                {
                    "La pecora islandese",
                    "Il cavallo islandese",
                    "La volpe artica",
                    "Il puffin"
                },
                CorrectAnswer = 1,
                Explanation = "Il cavallo islandese possiede andature particolari, tra cui il tölt, un'andatura molto fluida e comoda."
            },

            new Question
            {
                Id = 3,
                Text = "Come si chiama il piccolo uccello dal becco colorato che è diventato una specie di mascotte dell'Islanda?",
                Answers = new()
                {
                    "Pinguino da spiaggia",
                    "Pulcinella di mare",
                    "Pappagallo artico",
                    "Gabbiano arcobaleno"
                },
                CorrectAnswer = 1,
                Explanation = "La pulcinella di mare, chiamata anche puffin, è molto amata e riconoscibile grazie al suo becco colorato."
            },

            new Question
            {
                Id = 4,
                Text = "Qual è il modo più islandese di sfruttare il calore che arriva dal sottosuolo?",
                Answers = new()
                {
                    "Scaldare case e acqua con energia geotermica",
                    "Usare un drago come termosifone",
                    "Accendere falò in ogni salotto",
                    "Mettere il pavimento sopra un phon gigante"
                },
                CorrectAnswer = 0,
                Explanation = "L'Islanda sfrutta molto l'energia geotermica per riscaldare edifici e acqua. È una risorsa importante per la vita quotidiana e per il sistema energetico islandese."
            },

            new Question
            {
                Id = 5,
                Text = "Che cos'è lo skyr, uno degli alimenti più conosciuti dell'Islanda?",
                Answers = new()
                {
                    "Un formaggio stagionato piccantissimo",
                    "Un prodotto lattiero-caseario denso, simile allo yogurt",
                    "Una zuppa di ghiaccio",
                    "Un tipo di pane al carbone"
                },
                CorrectAnswer = 1,
                Explanation = "Lo skyr è un prodotto lattiero-caseario tradizionale, cremoso e denso, spesso mangiato a colazione o come spuntino."
            },

            new Question
            {
                Id = 6,
                Text = "In Islanda, cosa sono gli Yule Lads?",
                Answers = new()
                {
                    "Tredici personaggi del folklore natalizio",
                    "Una squadra di calcio",
                    "I nomi delle tempeste invernali",
                    "Tredici tipi di biscotti"
                },
                CorrectAnswer = 0,
                Explanation = "Gli Yule Lads sono tredici personaggi del folklore natalizio islandese, ognuno con il proprio carattere e le proprie stranezze."
            },

            new Question
            {
                Id = 7,
                Text = "Secondo la tradizione natalizia islandese, cosa mettono i bambini sul davanzale?",
                Answers = new()
                {
                    "Una scarpa, sperando in un regalino",
                    "Un pesce per fare amicizia",
                    "Un casco da vulcanologo",
                    "Una ciotola di neve"
                },
                CorrectAnswer = 0,
                Explanation = "I bambini lasciano una scarpa sul davanzale: uno degli Yule Lads può passarci e lasciare un piccolo regalo o una patata."
            },

            new Question
            {
                Id = 8,
                Text = "Quale fenomeno luminoso può trasformare il cielo islandese in uno spettacolo verde e viola?",
                Answers = new()
                {
                    "L'aurora boreale",
                    "Le luci di un gigantesco stadio",
                    "Il riflesso delle alghe sulle nuvole",
                    "Un tramonto che dura tre settimane"
                },
                CorrectAnswer = 0,
                Explanation = "L'aurora boreale può apparire in diverse tonalità, soprattutto verdi ma anche rosse, viola e rosa."
            },

            new Question
            {
                Id = 9,
                Text = "Che cosa può succedere in Islanda durante le giornate estive più vicine al solstizio?",
                Answers = new()
                {
                    "Il sole resta visibile fino a tarda notte",
                    "Il sole va in vacanza per un mese",
                    "Nevica soltanto a mezzogiorno",
                    "La notte dura esattamente cinque minuti"
                },
                CorrectAnswer = 0,
                Explanation = "In estate le notti sono molto luminose e, soprattutto nel nord del Paese, si può osservare il sole di mezzanotte."
            },

            new Question
            {
                Id = 10,
                Text = "Quale odore può ricordarti che l'acqua calda islandese arriva da zone geotermiche?",
                Answers = new()
                {
                    "Uova sode o zolfo",
                    "Popcorn al caramello",
                    "Profumo di fragole",
                    "Pane appena sfornato"
                },
                CorrectAnswer = 0,
                Explanation = "In alcune località l'acqua geotermica può avere un odore sulfureo, spesso paragonato a quello delle uova."
            },

            new Question
            {
                Id = 11,
                Text = "Quale animale puoi incontrare spesso nei paesaggi rurali islandesi, anche quando il vento sembra volerlo portare via?",
                Answers = new()
                {
                    "La pecora",
                    "Il cammello",
                    "Il panda",
                    "Il canguro"
                },
                CorrectAnswer = 0,
                Explanation = "Le pecore sono molto presenti nella campagna islandese e sono ben adattate al clima dell'isola."
            },

            new Question
            {
                Id = 12,
                Text = "Perché il cavallo islandese è particolarmente riconoscibile?",
                Answers = new()
                {
                    "È piccolo e ha un mantello spesso",
                    "Ha le corna come una renna",
                    "Può respirare sott'acqua",
                    "Cambia colore a ogni stagione"
                },
                CorrectAnswer = 0,
                Explanation = "Il cavallo islandese è generalmente robusto, relativamente piccolo e dotato di un mantello adatto al clima freddo."
            },

            new Question
            {
                Id = 13,
                Text = "Che cosa indica la parola islandese 'jökull' presente in molti nomi di luoghi?",
                Answers = new()
                {
                    "Ghiacciaio",
                    "Ristorante",
                    "Cavallo",
                    "Arcobaleno"
                },
                CorrectAnswer = 0,
                Explanation = "'Jökull' significa ghiacciaio: per questo compare nei nomi di diversi ghiacciai e luoghi islandesi."
            },

            new Question
            {
                Id = 14,
                Text = "Quale esperienza è tipica di una visita alla Blue Lagoon?",
                Answers = new()
                {
                    "Immergersi in acqua geotermica calda",
                    "Sciare su una pista al coperto",
                    "Fare snorkeling tra i coralli",
                    "Dormire dentro un vulcano"
                },
                CorrectAnswer = 0,
                Explanation = "La Blue Lagoon è una famosa spa geotermica con acqua calda e ricca di minerali."
            },

            new Question
            {
                Id = 15,
                Text = "Quale di questi piatti islandesi è noto per essere a base di squalo fermentato?",
                Answers = new()
                {
                    "Hákarl",
                    "Skyr",
                    "Pylsur",
                    "Kleinur"
                },
                CorrectAnswer = 0,
                Explanation = "L'hákarl è una preparazione tradizionale a base di squalo fermentato. È famoso anche per il suo odore e sapore molto intensi."
            },

            new Question
            {
                Id = 16,
                Text = "Se in Islanda ordini un 'pylsa', cosa è probabile che ti servano?",
                Answers = new()
                {
                    "Un hot dog",
                    "Una torta al cioccolato",
                    "Una zuppa di lava",
                    "Un gelato al merluzzo"
                },
                CorrectAnswer = 0,
                Explanation = "'Pylsa' è il termine islandese per hot dog. È uno spuntino molto popolare, spesso servito con diversi condimenti."
            },

            new Question
            {
                Id = 17,
                Text = "Quale materiale naturale può rendere alcune spiagge islandesi completamente nere?",
                Answers = new()
                {
                    "La sabbia di origine vulcanica",
                    "Il carbone delle miniere",
                    "Il cacao in polvere",
                    "La cenere dei barbecue"
                },
                CorrectAnswer = 0,
                Explanation = "Molte spiagge nere islandesi devono il loro colore a sabbie e frammenti di origine vulcanica."
            },

            new Question
            {
                Id = 18,
                Text = "Cosa dovresti fare se il vento islandese prova a strapparti la portiera dell'auto?",
                Answers = new()
                {
                    "Aprirla con attenzione e tenerla saldamente",
                    "Lasciarla spalancata per far passare il vento",
                    "Chiedere a un puffin di tenerla",
                    "Usarla come vela"
                },
                CorrectAnswer = 0,
                Explanation = "I venti possono essere molto forti: è importante aprire le portiere con cautela e tenerle saldamente per evitare danni."
            },

            new Question
            {
                Id = 19,
                Text = "Quale oggetto è particolarmente utile da portare in viaggio in Islanda, dove il tempo può cambiare rapidamente?",
                Answers = new()
                {
                    "Una giacca impermeabile",
                    "Un ventaglio per il deserto",
                    "Un ombrellone da spiaggia gigante",
                    "Un costume da bagno come unico indumento"
                },
                CorrectAnswer = 0,
                Explanation = "Una giacca impermeabile e antivento è molto utile: pioggia e vento possono arrivare anche quando poco prima c'era il sole."
            },

            new Question
            {
                Id = 20,
                Text = "Quale di queste cose è assolutamente normale vedere in una zona geotermica islandese?",
                Answers = new()
                {
                    "Vapore che esce dal terreno",
                    "Palme che producono ghiaccioli",
                    "Fontane di cioccolata",
                    "Neon che indicano il centro della Terra"
                },
                CorrectAnswer = 0,
                Explanation = "In alcune aree geotermiche il calore sotterraneo produce vapore, sorgenti calde e pozze di fango ribollente. Bisogna sempre restare sui percorsi sicuri."
            },

            new Question
            {
                Id = 21,
                Text = "Come si chiamano le cascate che sembrano quasi uscite da una pubblicità di avventura nordica?",
                Answers = new()
                {
                    "Skógafoss e Seljalandsfoss",
                    "Cascata Uno e Cascata Due",
                    "Acqua Alta e Acqua Bassa",
                    "Splash e Super Splash"
                },
                CorrectAnswer = 0,
                Explanation = "Skógafoss e Seljalandsfoss sono due cascate molto conosciute e fotografate dell'Islanda meridionale."
            },

            new Question
            {
                Id = 22,
                Text = "Quale bevanda calda può essere particolarmente gradita dopo una giornata fredda in Islanda?",
                Answers = new()
                {
                    "Una cioccolata calda",
                    "Un bicchiere di acqua di ghiacciaio bollente senza controllo",
                    "Una granita al vento",
                    "Un frullato di neve"
                },
                CorrectAnswer = 0,
                Explanation = "Dopo una giornata all'aperto, una bevanda calda è una scelta semplice e piacevole. È una scelta molto apprezzata dopo una giornata trascorsa all'aperto."
            },

            new Question
            {
                Id = 23,
                Text = "Quale animale marino si può avvistare durante alcune escursioni in barca in Islanda?",
                Answers = new()
                {
                    "La balena",
                    "Il cammello marino",
                    "Il fenicottero subacqueo",
                    "Il leone della savana"
                },
                CorrectAnswer = 0,
                Explanation = "Le acque islandesi sono frequentate da diverse specie di balene e le escursioni di avvistamento sono un'attività conosciuta."
            },

            new Question
            {
                Id = 24,
                Text = "Qual è una caratteristica curiosa dei nomi tradizionali islandesi?",
                Answers = new()
                {
                    "Spesso indicano il nome di un genitore con un suffisso",
                    "Devono contenere il nome di un vulcano",
                    "Sono sempre composti da tre animali",
                    "Cambiano ogni volta che nevica"
                },
                CorrectAnswer = 0,
                Explanation = "Molti cognomi islandesi sono patronimici o matronimici: per esempio, -son e -dóttir indicano rispettivamente figlio e figlia di una persona."
            },

            new Question
            {
                Id = 25,
                Text = "Quale animale del folklore natalizio islandese è noto per essere una figura decisamente poco rassicurante?",
                Answers = new()
                {
                    "Il gatto di Natale, Jólakötturinn",
                    "Il criceto dei regali",
                    "La renna con gli occhiali",
                    "Il pinguino postino"
                },
                CorrectAnswer = 0,
                Explanation = "Il Jólakötturinn, il Gatto di Natale, è una creatura del folklore islandese. La tradizione lo collega ai vestiti nuovi ricevuti per Natale."
            },

            new Question
            {
                Id = 26,
                Text = "Quale attività è molto apprezzata dagli islandesi e dai visitatori nelle piscine geotermiche?",
                Answers = new()
                {
                    "Rilassarsi nell'acqua calda anche quando fuori fa freddo",
                    "Fare gare di tuffi nel ghiaccio senza preparazione",
                    "Costruire castelli di sabbia",
                    "Pescare dal bordo della piscina"
                },
                CorrectAnswer = 0,
                Explanation = "Le piscine geotermiche sono luoghi di relax e socialità. Il contrasto tra acqua calda e aria fredda fa parte dell'esperienza."
            },

            new Question
            {
                Id = 27,
                Text = "Quale di queste descrizioni si adatta meglio al meteo islandese?",
                Answers = new()
                {
                    "Può cambiare rapidamente",
                    "È sempre uguale per tutto il giorno",
                    "C'è sole garantito ogni pomeriggio",
                    "Piove soltanto di martedì"
                },
                CorrectAnswer = 0,
                Explanation = "Il tempo in Islanda può cambiare rapidamente: sole, pioggia e vento possono alternarsi anche in poco tempo."
            },

            new Question
            {
                Id = 28,
                Text = "Cosa rende speciale il pane geotermico islandese, spesso chiamato rúgbrauð?",
                Answers = new()
                {
                    "Può essere cotto lentamente sfruttando il calore del terreno",
                    "Viene cotto dentro un iceberg",
                    "È fatto interamente di ghiaccio",
                    "Deve essere lanciato in aria prima di mangiarlo"
                },
                CorrectAnswer = 0,
                Explanation = "In alcune tradizioni il rúgbrauð viene cotto lentamente sfruttando il calore geotermico del terreno."
            },

            new Question
            {
                Id = 29,
                Text = "Se senti parlare di 'Golden Circle' in un viaggio in Islanda, a cosa si riferiscono?",
                Answers = new()
                {
                    "A un itinerario turistico tra alcune attrazioni famose",
                    "A una gara per trovare l'oro",
                    "A un anello indossato dai troll",
                    "A una pista da bowling"
                },
                CorrectAnswer = 0,
                Explanation = "Il Golden Circle è un itinerario turistico molto conosciuto che comprende, tra le altre tappe, Þingvellir, l'area di Geysir e la cascata Gullfoss."
            },

            new Question
            {
                Id = 30,
                Text = "Quale consiglio è più sensato quando visiti una spiaggia islandese con onde forti?",
                Answers = new()
                {
                    "Osservare il mare da una distanza sicura",
                    "Dare le spalle alle onde per una foto",
                    "Avvicinarsi il più possibile all'acqua",
                    "Raccogliere una grande onda come souvenir"
                },
                CorrectAnswer = 0,
                Explanation = "Alcune spiagge islandesi hanno onde improvvise e pericolose. È importante rispettare le indicazioni e mantenere una distanza di sicurezza."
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
