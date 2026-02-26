using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace KenoGUI
{
    public partial class MainWindow : Window
    {
        private List<int> sorsoltSzamok = new List<int>();
        private List<Label> kenoLabels = new List<Label>();

        public MainWindow()
        {
            InitializeComponent();
            EpitKenoTabla();
        }

        private void EpitKenoTabla()
        {
            int cols = 10;
            int rows = 8;

            for (int c = 0; c < cols; c++)
                gridKeno.ColumnDefinitions.Add(new ColumnDefinition());
            for (int r = 0; r < rows; r++)
                gridKeno.RowDefinitions.Add(new RowDefinition());

            for (int i = 1; i <= 80; i++)
            {
                int row = (i - 1) / cols;
                int col = (i - 1) % cols;

                Label lbl = new Label
                {
                    Content = i.ToString(),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Background = Brushes.LightGreen,
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(1),
                    FontSize = 12,
                    Tag = i
                };

                Grid.SetRow(lbl, row);
                Grid.SetColumn(lbl, col);
                gridKeno.Children.Add(lbl);
                kenoLabels.Add(lbl);
            }
        }

        private void BtnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = null;

            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Szelvény fájl megnyitása"
            };

            if (ofd.ShowDialog() == true)
            {
                fajlNev = ofd.FileName;
            }
                

            if (!File.Exists(fajlNev))
            {
                MessageBox.Show("A fájl nem található:\n" + fajlNev, "Hiba",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            lbSzelvenyek.Items.Clear();
            foreach (string sor in File.ReadAllLines(fajlNev, System.Text.Encoding.UTF8))
                if (!string.IsNullOrWhiteSpace(sor))
                    lbSzelvenyek.Items.Add(sor.Trim());
        }

        private void BtnSorsolas_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            HashSet<int> keszlet = new HashSet<int>();
            while (keszlet.Count < 20)
                keszlet.Add(rnd.Next(1, 81));

            sorsoltSzamok = keszlet.OrderBy(x => x).ToList();

            lbSorsolt.Items.Clear();
            foreach (int sz in sorsoltSzamok)
                lbSorsolt.Items.Add(sz);

            if (lbSzelvenyek.SelectedItem != null)
                FrissitMegjelenites((string)lbSzelvenyek.SelectedItem);
        }

        private void LbSzelvenyek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzelvenyek.SelectedItem == null) return;
            FrissitMegjelenites((string)lbSzelvenyek.SelectedItem);
        }

        private void FrissitMegjelenites(string szelveny)
        {
            try
            {
                string adat = szelveny.Substring(2);
                string[] reszek = adat.Split('!');
                string[] elore = reszek[0].Split(',');

                int tet = int.Parse(elore[1]);
                List<int> tippek = reszek[1].Split(',')
                                            .Select(s => int.Parse(s.Trim()))
                                            .ToList();

                lblSzorzo.Content = tet.ToString();

                foreach (Label lbl in kenoLabels)
                    lbl.Background = Brushes.LightGreen;

                foreach (int t in tippek)
                {
                    Label lbl = kenoLabels.FirstOrDefault(l => (int)l.Tag == t);
                    if (lbl != null)
                        lbl.Background = Brushes.Yellow;
                }

                if (sorsoltSzamok.Count > 0)
                {
                    int szorzo = Szorzo(sorsoltSzamok, tippek);
                    int nyeremeny = szorzo * tet * 200;
                    lblNyeremeny.Content = nyeremeny > 0 ? nyeremeny.ToString() : "0";
                }
                else
                {
                    lblNyeremeny.Content = "–";
                }
            }
            catch
            {
                lblNyeremeny.Content = "–";
                lblSzorzo.Content = "–";
            }
        }

        private int Szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };

            int jatekTipus = tippek.Count;
            int talalatokSzama = 0;
            foreach (int tipp in tippek)
                if (kenoSzamai.Contains(tipp))
                    talalatokSzama++;

            string kulcs = jatekTipus + "-" + talalatokSzama;
            return nyeroParok.ContainsKey(kulcs) ? nyeroParok[kulcs] : 0;
        }
    }
}
