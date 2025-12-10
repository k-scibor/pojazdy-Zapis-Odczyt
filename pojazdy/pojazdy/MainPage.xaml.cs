using Microsoft.Maui.Controls.Shapes;
using System.Security.Authentication.ExtendedProtection;
using System;
using System.IO;
namespace pojazdy
{
    
    
    public partial class MainPage : ContentPage
    {
        List<Pojazd> pojazdy = new List<Pojazd>();
        public MainPage()
        {
            InitializeComponent();
            string line;
            try
            {
                StreamReader s = new StreamReader("pojazd.txt");
                line = s.ReadLine();
                while(line!=null)
                {
                    string[] pole = line.Split(';');
                    pojazdy.Add(new Pojazd(pole[0], pole[1], pole[2], pole[3], pole[4], pole[5], pole[6], pole[7]));
                    line = s.ReadLine();
                }
            }
            catch(Exception e) { 
                Console.WriteLine(e.Message);
            }
        }
        int i = 0;
        private void poprzedni_Clicked(object sender, EventArgs e)
        {
            if (i == 0)
            {
                i = 9;
                
            }
            else i--;

            Marka.Text = pojazdy[i].marka.ToString();
            Model.Text = pojazdy[i].model.ToString();
            Kolor.Text = pojazdy[i].kolor.ToString();
            Rocznik.Text = pojazdy[i].rocznik.ToString();
            Przebieg.Text = pojazdy[i].przebieg.ToString();
            Cena.Text = pojazdy[i].cena.ToString();
            zdjecie.Source = pojazdy[i].grafika.ToString();
        }

        private void nastepny_Clicked(object sender, EventArgs e)
        {
            if(i==9)
            { i = 0; }
            else
            {
                i++;
            }
            Marka.Text = pojazdy[i].marka.ToString();
            Model.Text = pojazdy[i].model.ToString();
            Kolor.Text = pojazdy[i].kolor.ToString();
            Rocznik.Text = pojazdy[i].rocznik.ToString();
            Przebieg.Text = pojazdy[i].przebieg.ToString();
            Cena.Text = pojazdy[i].cena.ToString();
            zdjecie.Source = pojazdy[i].grafika.ToString();
        }
    }
    public class Pojazd()
    {
        public string id;
        public string marka;
        public string model;
        public string kolor;
        public string rocznik;
        public string przebieg;
        public string cena;
        public string grafika;

        public Pojazd(string id, string marka, string model, string kolor, string rocznik,
            string przebieg, string cena, string grafika)
            :this()
        {
            this.id = id;
            this.marka = marka;
            this.model = model;
            this.kolor = kolor;
            this.rocznik = rocznik;
            this.przebieg = przebieg;
            this.cena = cena;
            this.grafika = grafika;
            
        }

    }
}
