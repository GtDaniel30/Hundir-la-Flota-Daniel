using System.Text.Json;

namespace HundirLaFlota.Datos
{
    public class GestorGuardado
    {
        private string ruta = "partida_guardada.json";

        public void Guardar(EstadoPartida estado)
        {
            string json = JsonSerializer.Serialize(estado, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ruta, json);
        }

        public EstadoPartida? Cargar()
        {
            if (!File.Exists(ruta))
                return null;

            try
            {
                string json = File.ReadAllText(ruta);
                return JsonSerializer.Deserialize<EstadoPartida>(json);
            }
            catch
            {
                return null;
            }
        }

        public void EliminarGuardado()
        {
            if (File.Exists(ruta))
                File.Delete(ruta);
        }

        public bool ExistePartidaGuardada()
        {
            return File.Exists(ruta);
        }
    }
}