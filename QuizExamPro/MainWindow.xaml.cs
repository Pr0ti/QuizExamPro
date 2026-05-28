using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1;

namespace QuizExamPro
{
    public partial class MainWindow : Window
    {

        private List<Question> wszystkiePytania = new List<Question>();
         private List<Question> pytaniaTestowe = new List<Question>();

        private int indeksAktualnego = 0;
        private int liczbaPoprawnych = 0;
        private int liczbaPytan = 0;

        private bool czyTestZakonczony = false;

        private Random los = new Random();
        public MainWindow()
        {
            InitializeComponent();

            OptionARadio.Checked += WybranoOpcje;
            OptionBRadio.Checked += WybranoOpcje;
            OptionCRadio.Checked += WybranoOpcje;
            OptionDRadio.Checked += WybranoOpcje;
        }

        private void WybranoOpcje(object sender, RoutedEventArgs e)
        {
            if (!czyTestZakonczony)
              NextButton.IsEnabled = true;
        }

        private void OpenQuizWindow(object sender, RoutedEventArgs e)
        {
                try
          {

                OpenFileDialog oknoPliku = new OpenFileDialog();
                oknoPliku.Filter = "Pliki tekstowe (*.txt)|*.txt";

                if (oknoPliku.ShowDialog() != true)
                
                    return;

                WczytajPytania(oknoPliku.FileName);

                if (wszystkiePytania.Count == 0)
                   {
                    MessageBox.Show("Plik nie zawiera pytań.", "Błąd");
                    return;
                }

                Window1 oknoLiczby = new Window1();
                  oknoLiczby.Owner = this;
                oknoLiczby.NumberOfAnswers.Text = "10";

                if (oknoLiczby.ShowDialog() != true)
                    return;

                if (!int.TryParse(oknoLiczby.NumberOfAnswers.Text, out int ilePytan))
                {
                     MessageBox.Show("Zła liczba pytań.");
                    return;
                }

                if (ilePytan <= 0)
                {
                    MessageBox.Show("Liczba pytań musi być większa od 0.");
                    return;
                }

                if (ilePytan > wszystkiePytania.Count)
                      ilePytan = wszystkiePytania.Count;

                pytaniaTestowe = wszystkiePytania
                .OrderBy(x => los.Next())
                .Take(ilePytan)
                .ToList();

                liczbaPytan = pytaniaTestowe.Count;
                 indeksAktualnego = 0;
                liczbaPoprawnych = 0;
                czyTestZakonczony = false;
 
                 UstawOpcje(true);
               PokazPytanie();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd: " + ex.Message);
                }
        }

        public void WczytajPytania(string sciezka)
        {

            wszystkiePytania.Clear();

            using (FileStream fs = File.OpenRead(sciezka))
            using (StreamReader sr = new StreamReader(fs))
            {
                int numerLinii = 0;

                while (!sr.EndOfStream)
                {
                    string linia = sr.ReadLine();
                    numerLinii++;

                    if (string.IsNullOrWhiteSpace(linia))
                        continue;

                    string[] dane = linia.Split('|');

                    if (dane.Length < 6)
                    {
                        throw new FormatException($"Linia {numerLinii} ma nieprawidłową liczbę separatorów '|'. Treść: {linia}");
                    }

                    try
                    {
                        Question pyt = new Question();

                        pyt.Text = dane[0].Trim();

                        string poprawna = dane[dane.Length - 1].Trim().ToUpper();

                        if (poprawna.Length != 1 || poprawna[0] < 'A' || poprawna[0] > 'D')
                        {
                            throw new FormatException($"Linia {numerLinii} ma błędną literę poprawnej odpowiedzi: '{poprawna}'");
                        }
                        pyt.Correct = poprawna[0];

                        List<string> oczyszczoneOdpowiedzi = new List<string>();

                        int i = 1;
                        while (i < dane.Length - 1 && oczyszczoneOdpowiedzi.Count < 4)
                        {
                            string kawalek = dane[i];

                            if (string.IsNullOrEmpty(kawalek) && i + 1 < dane.Length - 1)
                            {
                                oczyszczoneOdpowiedzi.Add("|");
                                i++;
                            }
                            else
                            {
                                oczyszczoneOdpowiedzi.Add(kawalek.Trim());
                            }
                            i++;
                        }

                        if (oczyszczoneOdpowiedzi.Count != 4)
                        {
                            throw new FormatException($"Nie udało się poprawnie wyodrębnić 4 odpowiedzi w linii {numerLinii}.");
                        }

                        pyt.Answers = oczyszczoneOdpowiedzi.ToArray();
                        wszystkiePytania.Add(pyt);
                    }
                    catch (Exception ex)
                    {
                        throw new FormatException($"Błąd podczas przetwarzania linii {numerLinii}: {ex.Message}");
                    }
                }
            }

        }

        private void PokazPytanie()
        {

            if (indeksAktualnego >= liczbaPytan)
                return;

            Question pyt = pytaniaTestowe[indeksAktualnego];

            QuestionNumberLabel.Text = "Pytanie " + (indeksAktualnego + 1) + " z " + liczbaPytan;

            QuestionTextBlock.Text = pyt.Text;

            OptionARadio.Content = "A: " + pyt.Answers[0];
            OptionBRadio.Content = "B: " + pyt.Answers[1];
            OptionCRadio.Content = "C: " + pyt.Answers[2];
            OptionDRadio.Content = "D: " + pyt.Answers[3];

            OptionARadio.IsChecked = false;
            OptionBRadio.IsChecked = false;
            OptionCRadio.IsChecked = false;
            OptionDRadio.IsChecked = false;

            QuizProgressBar.Value = (double)indeksAktualnego / liczbaPytan * 100;

            if (indeksAktualnego == liczbaPytan - 1)
                NextButton.Content = "Zakończ";
            else
                NextButton.Content = "Dalej";

            NextButton.IsEnabled = false;

        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {

            if (czyTestZakonczony)
                return;

            char? wybrana = null;

            if (OptionARadio.IsChecked == true) wybrana = 'A';
            else if (OptionBRadio.IsChecked == true) wybrana = 'B';
            else if (OptionCRadio.IsChecked == true) wybrana = 'C';
            else if (OptionDRadio.IsChecked == true) wybrana = 'D';

            if (wybrana == null)
            {
                MessageBox.Show("Najpierw wybierz odpowiedź.");
                return;
            }

            Question aktualne = pytaniaTestowe[indeksAktualnego];

            if (wybrana == aktualne.Correct)
                liczbaPoprawnych++;

            indeksAktualnego++;

            if (indeksAktualnego >= liczbaPytan)
            {

                czyTestZakonczony = true;
                QuizProgressBar.Value = 100;

                UstawOpcje(false);
                NextButton.IsEnabled = false;

                PokazPodsumowanie();
            }
            else
            {
                PokazPytanie();
            }

        }

        private void PokazPodsumowanie()
        {

            int bledne = liczbaPytan - liczbaPoprawnych;
            double procent = (double)liczbaPoprawnych / liczbaPytan * 100;

            string tekst =
            "Podsumowanie testu\n\n" +
            "Poprawne: " + liczbaPoprawnych + "\n" +
            "Błędne: " + bledne + "\n" +
            "Wynik: " + procent.ToString("F2") + "%";

            MessageBox.Show(tekst, "Wynik");

        }

        private void UstawOpcje(bool stan)
        {

            OptionARadio.IsEnabled = stan;
            OptionBRadio.IsEnabled = stan;
            OptionCRadio.IsEnabled = stan;
            OptionDRadio.IsEnabled = stan;

        }

        private void CloseApp(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}
