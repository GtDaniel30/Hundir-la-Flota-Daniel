# Hundir-la-Flota-Daniel

# 🚢 Hundir la Flota — Proyecto C#

## 📖 Descripción
**Hundir la Flota** es un juego de estrategia por turnos desarrollado en C# como aplicación de consola.  
Dos jugadores (humano vs CPU) colocan sus barcos en un tablero de 10×10 y se turnan disparando hasta hundir toda la flota rival.

---

## ⚙️ Mecánicas del juego

### 🚢 2.1 La flota
Cada jugador dispone de **5 barcos**, que deben colocarse antes de comenzar la partida:

| Barco        | Tamaño      | Cantidad |
|--------------|------------|----------|
| Portaaviones | 5 casillas | 1        |
| Acorazado    | 4 casillas | 1        |
| Destructor   | 3 casillas | 1        |
| Submarino    | 3 casillas | 1        |
| Patrullera   | 2 casillas | 1        |

---

### 📍 2.2 Reglas de colocación

- Los barcos se colocan:
  - Horizontalmente o verticalmente  
  - ❌ Nunca en diagonal  
- No pueden salirse del tablero (10×10).
- ❌ No pueden:
  - Solaparse  
  - Tocarse entre sí  
  - Ni siquiera en diagonal (regla de adyacencia)

---

### 🎯 2.3 Reglas de disparo

- Cada turno, el jugador elige una coordenada (ej: **A1, B7, J10**).
- ❌ No se puede disparar dos veces a la misma casilla.

#### Resultados posibles:

| Resultado | Símbolo | Descripción |
|----------|--------|-------------|
| Agua     | `~`    | No hay barco |
| Impacto  | `X`    | Se golpea un barco |
| Hundido  | `#`    | Se destruye completamente un barco |

---

### 🏆 2.4 Condición de victoria

Gana el jugador que:

> 💥 **Hunde todos los barcos del rival antes que él**

---

## 🎮 Coordenadas

- Filas: **A → J**
- Columnas: **1 → 10**

Ejemplos: A1 B5 C10 J7
---

## 📌 Resumen

- Tablero: **10 × 10**
- Jugadores: **Humano vs CPU**
- Turnos alternos
- Objetivo: **Hundir toda la flota enemiga**

---
