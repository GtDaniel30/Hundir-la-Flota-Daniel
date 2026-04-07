using HundirLaFlota.Datos;
using HundirLaFlota.Dominio;
using HundirLaFlota.Presentacion;

namespace HundirLaFlota.Motor
{
    public class Juego
    {
        private enum Fase
        {
            Colocacion,
            Batalla,
            Terminado
        }

        private readonly Renderizador renderizador;
        private readonly GestorGuardado gestorGuardado;
        private readonly Marcador marcador;
        private readonly List<Barco> flotaJugador;
        private readonly List<Barco> flotaCpu;
        private Fase faseActual;
        private string? ultimoMensajeBatalla;

        public Juego()
        {
            renderizador = new Renderizador();
            gestorGuardado = new GestorGuardado();
            marcador = new Marcador();
            Jugador = new Jugador("Jugador");
            Cpu = new Cpu();
            flotaJugador = Flota.CrearFlota();
            flotaCpu = Flota.CrearFlota();
            faseActual = Fase.Colocacion;
        }

        public Jugador Jugador { get; }
        public Cpu Cpu { get; }

        public void Iniciar()
        {
            if (!MostrarMenuPrincipal())
            {
                return;
            }

            EjecutarColocacion();
            EjecutarBatalla();
            FinalizarPartida();
        }

        private void EjecutarColocacion()
        {
            foreach (Barco barco in flotaJugador)
            {
                ColocarBarcoInteractivo(barco);
            }

            Cpu.ColocarFlotaAleatoria(flotaCpu);
            faseActual = Fase.Batalla;
            ultimoMensajeBatalla = "La batalla comienza.";
        }

        private void EjecutarBatalla()
        {
            bool turnoJugador = true;

            while (faseActual == Fase.Batalla)
            {
                MostrarPantallaBatallaActual();

                if (turnoJugador)
                {
                    EjecutarTurnoJugador();

                    if (Cpu.Tablero.TodaLaFlotaHundida())
                    {
                        faseActual = Fase.Terminado;
                        break;
                    }
                }
                else
                {
                    EjecutarTurnoCpu();

                    if (Jugador.Tablero.TodaLaFlotaHundida())
                    {
                        faseActual = Fase.Terminado;
                        break;
                    }
                }

                turnoJugador = !turnoJugador;
            }
        }

        private void EjecutarTurnoJugador()
        {
            while (true)
            {
                renderizador.MostrarMensaje("  Coordenada (ej. B7): ", Colores.Texto);
                string? entrada = renderizador.LeerLinea();

                if (!IntentarLeerCoordenada(entrada, out int fila, out int columna))
                {
                    ultimoMensajeBatalla = "Coordenada no valida.";
                    MostrarPantallaBatallaActual();
                    continue;
                }

                ResultadoDisparo resultado = Cpu.Tablero.Disparar(fila, columna);

                if (resultado == ResultadoDisparo.YaDisparado)
                {
                    ultimoMensajeBatalla = "Esa casilla ya habia sido disparada.";
                    MostrarPantallaBatallaActual();
                    continue;
                }

                Jugador.RegistrarDisparo(resultado);
                ultimoMensajeBatalla = $"Tu disparo en {ConvertirCoordenada(fila, columna)} ha sido {resultado}.";
                return;
            }
        }

        private void EjecutarTurnoCpu()
        {
            (int fila, int columna) = Cpu.ElegirObjetivo();
            ResultadoDisparo resultado = Jugador.Tablero.Disparar(fila, columna);
            Cpu.RegistrarDisparo(resultado);
            ultimoMensajeBatalla = $"La CPU dispara a {ConvertirCoordenada(fila, columna)}: {resultado}.";
        }

        private void FinalizarPartida()
        {
            bool victoriaJugador = Cpu.Tablero.TodaLaFlotaHundida();
            faseActual = Fase.Terminado;

            gestorGuardado.Guardar(new EstadoPartida
            {
                Disparos = Jugador.Disparos,
                Aciertos = Jugador.Aciertos,
                Fallos = Jugador.Fallos
            });

            marcador.Registrar(new EntradaMarcador
            {
                Jugador = Jugador.Nombre,
                Victoria = victoriaJugador,
                Disparos = Jugador.Disparos,
                Aciertos = Jugador.Aciertos,
                Fallos = Jugador.Fallos,
                Precision = Jugador.Precision
            });

            renderizador.MostrarPantallaResultado(victoriaJugador, Jugador, Jugador.Tablero, Cpu.Tablero);
        }

        private void ColocarBarcoInteractivo(Barco barco)
        {
            int fila = 0;
            int columna = 0;
            bool horizontal = true;

            while (true)
            {
                renderizador.MostrarPantallaColocacion(Jugador.Tablero, barco, fila, columna, horizontal);
                renderizador.MostrarMensaje("  Coordenada preview (ej. C4), R para rotar o Enter para confirmar:", Colores.Texto);
                string? entrada = renderizador.LeerLinea();

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    if (Jugador.Tablero.ColocarBarco(barco, fila, columna, horizontal))
                    {
                        return;
                    }

                    renderizador.MostrarMensaje("Posicion invalida para confirmar.", Colores.Error);
                    Thread.Sleep(800);
                    continue;
                }

                if (string.Equals(entrada.Trim(), "R", StringComparison.OrdinalIgnoreCase))
                {
                    horizontal = !horizontal;
                    continue;
                }

                if (!IntentarLeerCoordenada(entrada, out int nuevaFila, out int nuevaColumna))
                {
                    renderizador.MostrarMensaje("Coordenada no valida.", Colores.Error);
                    Thread.Sleep(800);
                    continue;
                }

                fila = nuevaFila;
                columna = nuevaColumna;
            }
        }

        private void MostrarPantallaBatallaActual()
        {
            renderizador.MostrarPantallaBatalla(Jugador.Tablero, Cpu.Tablero, Jugador);

            if (!string.IsNullOrWhiteSpace(ultimoMensajeBatalla))
            {
                renderizador.MostrarMensaje(ultimoMensajeBatalla, Colores.Aviso);
                renderizador.MostrarMensaje(string.Empty);
            }
        }

        private bool MostrarMenuPrincipal()
        {
            while (true)
            {
                bool hayGuardado = gestorGuardado.ExistePartidaGuardada();
                renderizador.MostrarBienvenida(hayGuardado);
                renderizador.MostrarMensaje("  Elige una opcion: ", Colores.Texto);
                string? opcion = renderizador.LeerLinea()?.Trim();

                switch (opcion)
                {
                    case "1":
                        return true;
                    case "2":
                        MostrarMensajeTemporal(hayGuardado
                            ? "Continuar todavia no esta implementado."
                            : "No hay ninguna partida guardada.");
                        break;
                    case "3":
                        renderizador.MostrarRecords(marcador.ObtenerEntradas());
                        EsperarEnter("Pulsa Enter para volver al menu.");
                        break;
                    case "4":
                        MostrarMensajeTemporal("Opciones estaran disponibles pronto.");
                        break;
                    case "0":
                        return false;
                    default:
                        MostrarMensajeTemporal("Opcion no valida.");
                        break;
                }
            }
        }

        private void MostrarMensajeTemporal(string mensaje)
        {
            renderizador.MostrarMensaje(string.Empty);
            renderizador.MostrarMensaje(mensaje, Colores.Aviso);
            Thread.Sleep(900);
        }

        private void EsperarEnter(string mensaje)
        {
            renderizador.MostrarMensaje(string.Empty);
            renderizador.MostrarMensaje(mensaje, Colores.Marco);
            renderizador.LeerLinea();
        }

        private static bool IntentarLeerCoordenada(string? texto, out int fila, out int columna)
        {
            fila = -1;
            columna = -1;

            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string valor = texto.Trim().ToUpperInvariant();

            if (valor.Length < 2)
            {
                return false;
            }

            char letraFila = valor[0];

            if (letraFila < 'A' || letraFila > 'J')
            {
                return false;
            }

            if (!int.TryParse(valor[1..], out int columnaHumana) || columnaHumana < 1 || columnaHumana > 10)
            {
                return false;
            }

            fila = letraFila - 'A';
            columna = columnaHumana - 1;
            return true;
        }

        private static string ConvertirCoordenada(int fila, int columna)
        {
            return $"{(char)('A' + fila)}{columna + 1}";
        }
    }
}
