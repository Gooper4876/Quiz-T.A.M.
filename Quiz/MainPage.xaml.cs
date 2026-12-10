using System.Runtime.Intrinsics.Arm;

namespace Quiz
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        public int currentQuestion = 1;
        public int points = 0;

        public (string Question, int CorrectAnswer)[] questions =
        {
            ("Które to schronisko?", 2),
            ("W oddali są widoczne", 3),
            ("Zwierzę na zdjęciu to", 1),
            ("Czy to Mount Everest?", 2)
        };

        public (string ans1, string ans2, string ans3)[] answers =
        {
            ("Na Rysiance",
            "Na Wielkiej Raczy",
            "Na Wielkiej Rycerzowej"),

            ("Himalaje",
            "Alpy",
            "Tatry"),

            ("owczarek",
            "wilk",
            "kozica"),

            ("Tak","Nie","Nie wiem")
        };

        private void Next_Quiz(object sender, EventArgs e)
        {
            bool selectedCorrectAnswer = questions[currentQuestion - 1].CorrectAnswer switch
            {
                1 => Answer1.IsChecked,
                2 => Answer2.IsChecked,
                3 => Answer3.IsChecked,
                _ => false
            };

            if (selectedCorrectAnswer)
            {
                points++;
            }


            if (currentQuestion == 4)
            {
                currentQuestion = 1;
                points = 0;
            }
            else { currentQuestion++; }

            Image.Source = $"zad{currentQuestion}.jpg";

            Question.Text = questions[currentQuestion - 1].Question;

            Answer1.Content = answers[currentQuestion - 1].ans1;
            Answer2.Content = answers[currentQuestion - 1].ans2;
            Answer3.Content = answers[currentQuestion - 1].ans3;
            Answer1.IsChecked = false;
            Answer2.IsChecked = false;
            Answer3.IsChecked = false;
            ScoreLabel.Text = $"Punkty: {points}";
        }
    }
}


//niemiałem poprawnego gita ustawionego :)