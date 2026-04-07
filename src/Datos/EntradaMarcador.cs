namespace HundirLaFlota.Datos
{
    public class EntradaMarcador
    {
        public string Jugador { get; set; } = string.Empty;
        public bool Victoria { get; set; }
        public int Disparos { get; set; }
        public int Aciertos { get; set; }
        public int Fallos { get; set; }
        public double Precision { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
