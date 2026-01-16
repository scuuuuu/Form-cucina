    using System;
    using System.Threading;
    using System.Threading.Tasks;

    namespace Form_cucina
    {
        public class CuocoEventArgs : EventArgs
        {
            public int IdCuoco { get; }
            public string Messaggio { get; }

            public CuocoEventArgs(int idCuoco, string messaggio)
            {
                IdCuoco = idCuoco;
                Messaggio = messaggio;
            }
        }

        public class Cuoco
        {
            public int Id { get; }
            private int tempoPreparazione;
            Random random;

            public event EventHandler<CuocoEventArgs> StatoCambiato;

            public Cuoco(int id, int tempoPreparazione)
            {
                Id = id;
                this.tempoPreparazione = tempoPreparazione;
                random = new Random();
            }

            public async Task LavoraAsync()
            {
                await RichiediPiano();
                await PreparaPiatto();
                RilasciaPiano();
            }

            private async Task RichiediPiano()
            {
                int delay = random.Next(0, 500);
                await Task.Delay(delay);
                OnStatoCambiato("richiede il piano di cottura...");
                await Cucina.PianoCottura.WaitAsync();
                int ordine = Interlocked.Increment(ref Cucina.OrdineAccesso);
                OnStatoCambiato($"Ordine {ordine}: ha ottenuto il piano di cottura.");
            }

            private async Task PreparaPiatto()
            {
                OnStatoCambiato($"sta preparando il piatto ({tempoPreparazione} ms)...");
                await Task.Delay(tempoPreparazione);
                OnStatoCambiato("ha terminato il piatto.");
            }

            private void RilasciaPiano()
            {
                Cucina.PianoCottura.Release();
                OnStatoCambiato("ha rilasciato il piano di cottura.");
            }

            protected void OnStatoCambiato(string messaggio)
            {
                StatoCambiato?.Invoke(this, new CuocoEventArgs(Id, messaggio));
            }
        }
    }
