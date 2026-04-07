using HundirLaFlota.Dominio;

namespace HundirLaFlota.Motor
{
    public class Cpu : Jugador
    {
        private readonly List<(int fila, int columna)> objetivos = new();
        private readonly Random random = new();
        private int indice;

        public Cpu() : base("CPU")
        {
            GenerarObjetivos();
            BarajarObjetivos();
        }

        public (int fila, int columna) ElegirObjetivo()
        {
            return objetivos[indice++];
        }

        public void ColocarFlotaAleatoria(List<Barco> flota)
        {
            foreach (Barco barco in flota)
            {
                bool colocado = false;

                while (!colocado)
                {
                    int fila = random.Next(0, 10);
                    int columna = random.Next(0, 10);
                    bool horizontal = random.Next(2) == 0;
                    colocado = Tablero.ColocarBarco(barco, fila, columna, horizontal);
                }
            }
        }

        private void GenerarObjetivos()
        {
            for (int fila = 0; fila < 10; fila++)
            {
                for (int columna = 0; columna < 10; columna++)
                {
                    objetivos.Add((fila, columna));
                }
            }
        }

        private void BarajarObjetivos()
        {
            for (int i = objetivos.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                (objetivos[i], objetivos[j]) = (objetivos[j], objetivos[i]);
            }
        }
    }
}
