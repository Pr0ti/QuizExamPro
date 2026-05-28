using System;
using System.Windows;

namespace QuizExamPro
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NumberOfAnswers.Text.Trim(), out int liczba))
            {
                MessageBox.Show("Podaj poprawną liczbę.", "Błąd");
                return;
            }

            if (liczba <= 0)
            {
                MessageBox.Show("Liczba musi być większa od 0.", "Błąd");
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}