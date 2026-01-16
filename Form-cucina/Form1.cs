using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_cucina
{
    public partial class Form1 : Form
    {
        private const int MaxOrdini = 5;
        private List<Cuoco> ordini = new List<Cuoco>();
        private int cuochiInseriti = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btn_ordina_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show("Inserisci un ID cuoco valido.");
                return;
            }

            if (!int.TryParse(textBox2.Text.Trim(), out int tempo) || tempo <= 0)
            {
                MessageBox.Show("Inserisci un tempo di preparazione valido.");
                return;
            }

            cuochiInseriti++;
            var cuoco = new Cuoco(id, tempo);
            ordini.Add(cuoco);
            lst_guard.Items.Add($"Ordine aggiunto: Cuoco {id}, Tempo {tempo} ms");

            if (cuochiInseriti >= MaxOrdini)
            {
                MessageBox.Show("Tutti i 5 ordini sono stati inseriti! Premi 'Avvia' per cucinare.");
                btn_ordina.Enabled = false;
            }
        }
        private async void btn_avvia_Click_1(object sender, EventArgs e)
        {
            if (ordini.Count < MaxOrdini)
            {
                MessageBox.Show($"Devi inserire {MaxOrdini} ordini prima di avviare la cucina.");
                return;
            }

            prg_tempo.Maximum = ordini.Count;
            prg_tempo.Value = 0;
            lst_guard.Items.Add("Inizio cottura...");
            foreach (var cuoco in ordini)
            {
                cuoco.StatoCambiato += Cuoco_StatoCambiato;
            }

            Task[] tasks = new Task[ordini.Count];
            for (int i = 0; i < ordini.Count; i++)
            {
                tasks[i] = ordini[i].LavoraAsync();
            }

            await Task.WhenAll(tasks);

            MessageBox.Show("Tutti i cuochi hanno finito");
            ordini.Clear();
            cuochiInseriti = 0;
            btn_ordina.Enabled = true;
        }
        private void Cuoco_StatoCambiato(object sender, CuocoEventArgs e)
        {
            lst_guard.Items.Add($"Cuoco {e.IdCuoco}: {e.Messaggio}");
            lst_guard.TopIndex = lst_guard.Items.Count - 1; 

            if (e.Messaggio.Contains("rilasciato il piano"))
            {
                if (prg_tempo.Value < prg_tempo.Maximum)
                {
                    prg_tempo.Value += 1;
                }
            }
        }
    }
}
