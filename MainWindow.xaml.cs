using System;
using System.Windows;

namespace Lab13_homework_Isp231
{
    public partial class MainWindow : Window
    {
        private readonly string[] quotes = new string[]
        {
            "Когда Стетхем говорит «Hello World», мир отвечает «Простите, сэр».",
            "Чак Норрис не спит. Он ждёт.",
            "Брюс Ли никогда не проигрывал. Даже в лотерее.",
            "Сильвестр Сталлоне пишет сценарии кровью.",
            "Арнольд Шварценеггер может поднять даже настроение.",
            "Жан-Клод Ван Дамм настолько крут, что может делать шпагат даже в космосе."
        };

        public MainWindow()
        {
            InitializeComponent();
            ShowRandomQuote();
        }

        private void ShowRandomQuote()
        {
            Random random = new Random();
            int index = random.Next(quotes.Length);
            QuoteText.Text = quotes[index];
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ShowRandomQuote();
        }
    }
}
