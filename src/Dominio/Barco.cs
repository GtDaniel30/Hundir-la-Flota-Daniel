using System.Collections.Generic;

namespace HundirLaFlota.Dominio
{
    public class Barco
    {
        public Barco(string nombre, int tamano, string emoji)
        {
            Nombre = nombre;
            Tamano = tamano;
            Emoji = emoji;
            Casillas = new List<Casilla>();
        }

        public string Emoji { get; set; }
        public string Nombre { get; }
        public int Tamano { get; }
        public int Impactos { get; private set; }
        public List<Casilla> Casillas { get; }

        public void RecibirImpacto()
        {
            Impactos++;
        }

        // Si esta hundido cuando los impactos son iguales o mayores que su tamaño
        public bool EstaHundido => Impactos >= Tamano;
    }
}
