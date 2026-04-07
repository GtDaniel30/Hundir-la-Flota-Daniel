namespace HundirLaFlota.Dominio
{
    public class Casilla
    {
        public Casilla(int fila, int columna)
        {
            this.Fila = fila;
            this.Columna = columna;
        }

        //| Fila | int | Índice de fila (0-9), solo lectura |
        public int Fila { get; set; }

        //| Columna | int | Índice de columna(0 - 9), solo lectura |
        public int Columna { get; set; }

        //| Barco | Barco? | Referencia al barco que ocupa la casilla (null si está vacía) |
        public Barco? Barco { get; set; }

        //| Disparada | bool | true si ya se ha disparado a esta casilla |
        public bool Disparada { get; set; }


        //| EstaVacia | Barco es null |
        public bool EstaVacia => Barco == null;

        //| EsImpacto | Disparada es true y Barco no es null |
        public bool EsImpacto => Disparada && Barco != null;

        //| EsAgua | Disparada es true y Barco es null |
        public bool EsAgua => Disparada && Barco == null;
    }
}