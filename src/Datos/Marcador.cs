using System.Text.Json;

namespace HundirLaFlota.Datos
{
    public class Marcador
    {
        private readonly string ruta = "marcador.json";

        public IReadOnlyList<EntradaMarcador> ObtenerEntradas()
        {
            if (!File.Exists(ruta))
            {
                return Array.Empty<EntradaMarcador>();
            }

            try
            {
                string json = File.ReadAllText(ruta);
                return JsonSerializer.Deserialize<List<EntradaMarcador>>(json) ?? new List<EntradaMarcador>();
            }
            catch
            {
                return Array.Empty<EntradaMarcador>();
            }
        }

        public void Registrar(EntradaMarcador entrada)
        {
            List<EntradaMarcador> entradas = ObtenerEntradas().ToList();
            entradas.Add(entrada);

            string json = JsonSerializer.Serialize(entradas, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ruta, json);
        }
    }
}
