using HundirLaFlota.Datos;
using HundirLaFlota.Dominio;
using HundirLaFlota.Motor;
using System.Globalization;

namespace HundirLaFlota.Presentacion
{
    public class Renderizador
    {
        public void Limpiar()
        {
            Console.Clear();
        }

        public void MostrarMensaje(string mensaje, ConsoleColor? color = null)
        {
            ConsoleColor colorAnterior = Console.ForegroundColor;
            Console.ForegroundColor = color ?? Colores.Texto;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = colorAnterior;
        }

        public string? LeerLinea()
        {
            Console.ForegroundColor = Colores.Texto;
            return Console.ReadLine();
        }

        public void MostrarPantallaBatalla(Tablero tableroJugador, Tablero tableroEnemigo, Jugador jugador)
        {
            Limpiar();
            DibujarMarcoSuperior(73);
            DibujarLineaCentrada("HUNDIR LA FLOTA", 73, Colores.Titulo);
            DibujarSeparador(73);
            DibujarLineaDoble("TU TABLERO", "MAR ENEMIGO", 73, Colores.Texto);
            DibujarLineaDoble(CrearCabeceraColumnas(), CrearCabeceraColumnas(), 73, Colores.Marco);

            for (int fila = 0; fila < 10; fila++)
            {
                DibujarLineaBatalla(tableroJugador, tableroEnemigo, fila);
            }

            DibujarSeparador(73);
            DibujarLineaCompleta(
                $"Disparos: {jugador.Disparos}   Aciertos: {jugador.Aciertos}   Fallos: {jugador.Fallos}   Precision: {FormatearPorcentaje(jugador.Precision)}",
                73);
            DibujarLineaCompleta(
                $"Barcos hundidos: {tableroJugador.BarcosHundidos()} / {tableroJugador.TotalBarcos()}       Barcos enemigos restantes: {tableroEnemigo.TotalBarcos() - tableroEnemigo.BarcosHundidos()}",
                73);
            DibujarMarcoInferior(73);
            MostrarMensaje("  [ S = barco propio   X = impacto   ~ = agua   # = barco hundido   . = vacio ]", Colores.Marco);
            Console.WriteLine();
        }

        public void MostrarPantallaColocacion(Tablero tablero, Barco barco, int filaPreview, int columnaPreview, bool horizontal)
        {
            Limpiar();
            bool posicionValida = tablero.PuedeColocarBarco(barco, filaPreview, columnaPreview, horizontal);

            DibujarMarcoSuperior(39);
            DibujarLineaCompleta($"Coloca tu {barco.Nombre} ({barco.Tamano} casillas)", 39);
            DibujarLineaCompleta("R = rotar   .   Enter = confirmar", 39, Colores.Marco);
            DibujarSeparador(39);
            DibujarLineaCompleta(CrearCabeceraColumnas(), 39, Colores.Marco);

            for (int fila = 0; fila < 10; fila++)
            {
                DibujarLineaColocacion(tablero, fila, filaPreview, columnaPreview, horizontal, barco.Tamano, posicionValida);
            }

            DibujarMarcoInferior(39);
            MostrarMensaje("  ? = preview provisional. Escribe coordenada, R o Enter.", posicionValida ? Colores.PreviewValida : Colores.PreviewInvalida);
        }

        public void MostrarPantallaResultado(bool victoria, Jugador jugador, Tablero tableroJugador, Tablero tableroEnemigo)
        {
            Limpiar();

            foreach (string linea in victoria ? ArteAscii.Victoria : ArteAscii.Derrota)
            {
                MostrarMensaje(linea, victoria ? Colores.Barco : Colores.Hundido);
            }

            Console.WriteLine();
            DibujarMarcoSuperior(73);
            DibujarLineaCompleta(victoria ? "Victoria" : "Derrota", 73, victoria ? Colores.Barco : Colores.Hundido);
            DibujarSeparador(73);
            DibujarLineaCompleta($"Disparos: {jugador.Disparos}   Aciertos: {jugador.Aciertos}   Fallos: {jugador.Fallos}", 73);
            DibujarLineaCompleta($"Precision final: {FormatearPorcentaje(jugador.Precision)}", 73);
            DibujarLineaCompleta($"Barcos propios hundidos: {tableroJugador.BarcosHundidos()} / {tableroJugador.TotalBarcos()}", 73);
            DibujarLineaCompleta($"Barcos enemigos hundidos: {tableroEnemigo.BarcosHundidos()} / {tableroEnemigo.TotalBarcos()}", 73);
            DibujarMarcoInferior(73);
        }

        public void MostrarBienvenida(bool hayGuardado = false)
        {
            Limpiar();

            foreach (string linea in ArteAscii.Logo)
            {
                MostrarMensaje(linea, Colores.Titulo);
            }

            Console.WriteLine();
            DibujarMarcoSuperior(45);
            DibujarLineaCompleta("Menu principal", 45, Colores.Titulo);
            DibujarSeparador(45);
            DibujarLineaCompleta("1. Nueva partida", 45);
            DibujarLineaCompleta(hayGuardado ? "2. Continuar" : "2. Continuar (desactivado)", 45, hayGuardado ? Colores.Texto : Colores.Marco);
            DibujarLineaCompleta("3. Records", 45);
            DibujarLineaCompleta("4. Opciones", 45);
            DibujarLineaCompleta("0. Salir", 45);
            DibujarMarcoInferior(45);
        }

        public void MostrarMenuPrincipal(bool hayGuardado)
        {
            MostrarBienvenida(hayGuardado);
        }

        public void MostrarRecords(IReadOnlyList<EntradaMarcador> entradas)
        {
            Limpiar();
            DibujarMarcoSuperior(73);
            DibujarLineaCentrada("🏆 RECORDS 🏆", 73, Colores.Titulo);
            DibujarSeparador(73);
            DibujarLineaCompleta("Jugador           Disparos   Precision   Resultado   Fecha", 73, Colores.Marco);

            foreach (EntradaMarcador entrada in entradas.OrderByDescending(e => e.Victoria).ThenBy(e => e.Disparos).Take(10))
            {
                string resultado = entrada.Victoria ? "Victoria" : "Derrota";
                string texto = $"{Ajustar(entrada.Jugador, 16)}  {entrada.Disparos,8}   {FormatearPorcentaje(entrada.Precision),9}   {Ajustar(resultado, 9)}   {entrada.Fecha:dd/MM/yyyy}";
                DibujarLineaCompleta(texto, 73);
            }

            DibujarMarcoInferior(73);
        }

        public void MostrarCreditos(IEnumerable<string> nombres)
        {
            Limpiar();

            foreach (string linea in ArteAscii.Creditos)
            {
                MostrarMensaje(linea, Colores.Titulo);
            }

            Console.WriteLine();

            foreach (string nombre in nombres)
            {
                MostrarMensaje($"  {nombre}");
                Thread.Sleep(120);
            }
        }

        private void DibujarLineaBatalla(Tablero tableroJugador, Tablero tableroEnemigo, int fila)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.Write("║ ");
            EscribirFila(tableroJugador, fila, true, null);
            Console.ForegroundColor = Colores.Marco;
            Console.Write("     ");
            EscribirFila(tableroEnemigo, fila, false, null);
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine(" ║");
            Console.ResetColor();
        }

        private void DibujarLineaColocacion(Tablero tablero, int fila, int filaPreview, int columnaPreview, bool horizontal, int tamano, bool posicionValida)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.Write("║ ");
            EscribirFila(
                tablero,
                fila,
                true,
                (filaActual, columnaActual) =>
                {
                    if (!EstaEnPreview(filaActual, columnaActual, filaPreview, columnaPreview, horizontal, tamano))
                    {
                        return null;
                    }

                    return ('?', posicionValida ? Colores.PreviewValida : Colores.PreviewInvalida);
                });
            Console.ForegroundColor = Colores.Marco;
            Console.Write("     ");
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        private void EscribirFila(Tablero tablero, int fila, bool revelarBarcos, Func<int, int, (char simbolo, ConsoleColor color)?>? overrideCelda)
        {
            Console.ForegroundColor = Colores.Texto;
            Console.Write($"{(char)('A' + fila)}  ");

            for (int columna = 0; columna < 10; columna++)
            {
                (char simbolo, ConsoleColor color)? celdaEspecial = overrideCelda?.Invoke(fila, columna);

                if (celdaEspecial is not null)
                {
                    EscribirSimbolo(celdaEspecial.Value.simbolo, celdaEspecial.Value.color);
                }
                else
                {
                    Casilla casilla = tablero.ObtenerCasilla(fila, columna);
                    EscribirSimbolo(ObtenerSimbolo(casilla, revelarBarcos), ObtenerColor(casilla, revelarBarcos));
                }

                Console.Write("  ");
            }
        }

        private void DibujarMarcoSuperior(int ancho)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine($"╔{new string('═', ancho)}╗");
            Console.ResetColor();
        }

        private void DibujarSeparador(int ancho)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine($"╠{new string('═', ancho)}╣");
            Console.ResetColor();
        }

        private void DibujarMarcoInferior(int ancho)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine($"╚{new string('═', ancho)}╝");
            Console.ResetColor();
        }

        private void DibujarLineaCompleta(string contenido, int ancho, ConsoleColor? color = null)
        {
            Console.ForegroundColor = Colores.Marco;
            Console.Write("║ ");
            Console.ForegroundColor = color ?? Colores.Texto;
            Console.Write(Ajustar(contenido, ancho - 1));
            Console.ForegroundColor = Colores.Marco;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        private void DibujarLineaCentrada(string contenido, int ancho, ConsoleColor? color = null)
        {
            int anchoUtil = ancho - 1;
            int espacios = Math.Max(0, (anchoUtil - contenido.Length) / 2);
            DibujarLineaCompleta(new string(' ', espacios) + contenido, ancho, color);
        }

        private void DibujarLineaDoble(string izquierda, string derecha, int ancho, ConsoleColor? color = null)
        {
            int anchoUtil = ancho - 1;
            string texto = $"{Ajustar(izquierda, 34)}{Ajustar(derecha, anchoUtil - 34)}";
            DibujarLineaCompleta(texto, ancho, color);
        }

        private static string CrearCabeceraColumnas()
        {
            return "    1  2  3  4  5  6  7  8  9  10";
        }

        private static string Ajustar(string texto, int longitud)
        {
            return texto.Length >= longitud ? texto[..longitud] : texto.PadRight(longitud);
        }

        private static string FormatearPorcentaje(double valor)
        {
            return valor.ToString("0.0", CultureInfo.InvariantCulture) + " %";
        }

        private static bool EstaEnPreview(int fila, int columna, int filaPreview, int columnaPreview, bool horizontal, int tamano)
        {
            for (int i = 0; i < tamano; i++)
            {
                int filaActual = horizontal ? filaPreview : filaPreview + i;
                int columnaActual = horizontal ? columnaPreview + i : columnaPreview;

                if (fila == filaActual && columna == columnaActual)
                {
                    return true;
                }
            }

            return false;
        }

        private static char ObtenerSimbolo(Casilla casilla, bool revelarBarcos)
        {
            if (casilla.Disparada && casilla.Barco?.EstaHundido == true)
            {
                return '#';
            }

            if (casilla.Disparada && casilla.EsImpacto)
            {
                return 'X';
            }

            if (casilla.Disparada && casilla.EsAgua)
            {
                return '~';
            }

            if (revelarBarcos && casilla.Barco is not null)
            {
                return 'S';
            }

            return '.';
        }

        private static ConsoleColor ObtenerColor(Casilla casilla, bool revelarBarcos)
        {
            if (casilla.Disparada && casilla.Barco?.EstaHundido == true)
            {
                return Colores.Hundido;
            }

            if (casilla.Disparada && casilla.EsImpacto)
            {
                return Colores.Impacto;
            }

            if (casilla.Disparada && casilla.EsAgua)
            {
                return Colores.Agua;
            }

            if (revelarBarcos && casilla.Barco is not null)
            {
                return Colores.Barco;
            }

            return Colores.Vacio;
        }

        private static void EscribirSimbolo(char simbolo, ConsoleColor color)
        {
            ConsoleColor colorAnterior = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(simbolo);
            Console.ForegroundColor = colorAnterior;
        }
    }
}
