using System.Collections.Generic;
using System.Linq;

namespace HundirLaFlota.Dominio
{
    public class Tablero
    {
        private  Casilla[,] grid = new Casilla[10, 10];
        private  List<Barco> barcos = new();

        public Tablero()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    grid[i, j] = new Casilla(i, j);
                }
            }
        }

        public Casilla ObtenerCasilla(int fila, int columna)
        {
            return grid[fila, columna];
        }

        public bool PuedeColocarBarco(Barco barco, int fila, int columna, bool horizontal)
        {
            for (int i = 0; i < barco.Tamano; i++)
            {
                int filaActual = horizontal ? fila : fila + i;
                int columnaActual = horizontal ? columna + i : columna;

                if (!EstaDentro(filaActual, columnaActual) || !grid[filaActual, columnaActual].EstaVacia)
                {
                    return false;
                }
            }

            return true;
        }

        public bool ColocarBarco(Barco barco, int fila, int columna, bool horizontal)
        {
            if (!PuedeColocarBarco(barco, fila, columna, horizontal))
            {
                return false;
            }

            barco.Casillas.Clear();

            for (int i = 0; i < barco.Tamano; i++)
            {
                int filaActual = horizontal ? fila : fila + i;
                int columnaActual = horizontal ? columna + i : columna;
                Casilla casilla = grid[filaActual, columnaActual];
                casilla.Barco = barco;
                barco.Casillas.Add(casilla);
            }

            if (!barcos.Contains(barco))
            {
                barcos.Add(barco);
            }

            return true;
        }

        public ResultadoDisparo Disparar(int fila, int columna)
        {
            Casilla casilla = grid[fila, columna];

            if (casilla.Disparada)
            {
                return ResultadoDisparo.YaDisparado;
            }

            casilla.Disparada = true;

            if (casilla.Barco is null)
            {
                return ResultadoDisparo.Agua;
            }

            casilla.Barco.RecibirImpacto();
            return casilla.Barco.EstaHundido ? ResultadoDisparo.Hundido : ResultadoDisparo.Impacto;
        }

        public bool TodaLaFlotaHundida()
        //  Tiene que haber un barco al menos  y todos los barcos de la lista tienen que estar hundidos
        {
            return barcos.Count > 0 && barcos.All(barco => barco.EstaHundido);
        }

        public int TotalBarcos()
        {
            return barcos.Count;
        }

        public int BarcosHundidos()
        {
            return barcos.Count(barco => barco.EstaHundido);
        }

        private static bool EstaDentro(int fila, int columna)
        {
            return fila >= 0 && fila < 10 && columna >= 0 && columna < 10;
        }
    }
}
