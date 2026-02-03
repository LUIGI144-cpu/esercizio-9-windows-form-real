using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace prodotti
{
    public partial class Form1 : Form
    {
        // Lista dei prodotti
        List<Prodotto> prodotti = new List<Prodotto>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // --- Aggiungi prodotto ---
        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            try
            {
                // Crea un nuovo prodotto
                Prodotto p = new Prodotto();
                p.Nome = txtNome.Text;
                p.Prezzo = double.Parse(txtPrezzo.Text);

                // Aggiungi alla lista
                prodotti.Add(p);

                MessageBox.Show("Prodotto aggiunto!");
            }
            catch
            {
                MessageBox.Show("Errore: inserisci un numero valido per il prezzo.");
            }
        }

        // --- Visualizza prodotti ---
        private void btnVisualizza_Click(object sender, EventArgs e)
        {
            lstProdotti.Items.Clear();

            foreach (Prodotto p in prodotti)
            {
                lstProdotti.Items.Add(p.Nome + " - " + p.Prezzo);
            }
        }

        // --- Modifica prodotto ---
        private void btnModifica_Click(object sender, EventArgs e)
        {
            bool trovato = false;

            foreach (Prodotto p in prodotti)
            {
                if (p.Nome == txtNome.Text)
                {
                    try
                    {
                        p.Prezzo = double.Parse(txtPrezzo.Text);
                        trovato = true;
                        break;
                    }
                    catch
                    {
                        MessageBox.Show("Errore: inserisci un numero valido per il prezzo.");
                        return;
                    }
                }
            }

            if (trovato)
                MessageBox.Show("Prodotto modificato!");
            else
                MessageBox.Show("Prodotto non trovato.");
        }

        // --- Cancella prodotto ---
        private void btnCancella_Click(object sender, EventArgs e)
        {
            bool trovato = false;

            for (int i = 0; i < prodotti.Count; i++)
            {
                if (prodotti[i].Nome == txtNome.Text)
                {
                    prodotti.RemoveAt(i);
                    trovato = true;
                    break;
                }
            }

            if (trovato)
                MessageBox.Show("Prodotto cancellato!");
            else
                MessageBox.Show("Prodotto non trovato.");
        }
    }

    // --- Classe Prodotto ---
    public class Prodotto
    {
        public string Nome;
        public double Prezzo;
    }
}
