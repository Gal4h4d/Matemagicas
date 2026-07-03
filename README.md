# Matemágicas — Juego educativo de matemáticas en Unity

Matemágicas es un juego interactivo desarrollado en **Unity** con **C#** diseñado para que los niños aprendan operaciones matemáticas básicas de forma divertida: sumas, restas y multiplicaciones. A través de desafíos progresivos y una interfaz colorida, el juego transforma el aprendizaje de matemáticas en una experiencia lúdica y motivadora.

Este proyecto es una propuesta educativa que combina mecánicas de juego con contenido pedagógico, permitiendo que los jugadores practiquen cálculos mentales mientras avanzan en dificultad.

![status](https://img.shields.io/badge/estado-en%20desarrollo-yellow)
![csharp](https://img.shields.io/badge/c%23-unity-blue)
![license](https://img.shields.io/badge/licencia-sin%20especificar-lightgrey)

---

## ✨ Características

- **Juego educativo interactivo**: Práctica de sumas, restas y multiplicaciones en un entorno gamificado
- **Interfaz colorida y amigable**: Diseño visual atractivo para usuarios infantiles
- **Progresión de dificultad**: Niveles que aumentan en complejidad según el desempeño del jugador
- **Feedback inmediato**: Respuestas instantáneas que refuerzan el aprendizaje positivo
- **Lógica de juego escalable**: Sistema modular de C# que permite agregar nuevas operaciones fácilmente
- **Mecánicas gamificadas**: Puntuación, vidas, temporizadores y recompensas para mantener la motivación

## 🧱 Stack técnico

| Componente | Tecnología |
|---|---|
| Motor | Unity (versión variable) |
| Lenguaje | C# |
| Interfaz | UI Canvas Unity |
| Gestión de Escenas | Scene Management de Unity |
| Input | Input System de Unity |
| Almacenamiento | PlayerPrefs (datos locales) |
| Plataforma | Windows, macOS, Web (exportable) |

## 📂 Estructura del proyecto

```
Matemagicas/
├── Assets/
│   ├── Scenes/              # Escenas del juego (Menú, Niveles, GameOver)
│   ├── Scripts/             # Lógica en C#
│   │   ├── GameManager.cs   # Gestor principal del juego
│   │   ├── MathEngine.cs    # Motor de generación de problemas
│   │   ├── UIManager.cs     # Gestión de interfaz
│   │   ├── PlayerStats.cs   # Sistema de puntuación y vidas
│   │   └── DifficultyManager.cs  # Control de dificultad
│   ├── Prefabs/             # Prefabs reutilizables
│   ├── UI/                  # Assets de interfaz (buttons, backgrounds)
│   └── Audio/               # Efectos de sonido y música
├── ProjectSettings/         # Configuración de Unity
├── Matemagicas.sln         # Solución de Visual Studio
└── Assembly-CSharp.csproj  # Proyecto de C#
```

## ⚙️ Cómo funciona

```
Menú Principal
        │
        ├─→ Seleccionar Operación (Suma, Resta, Multiplicación)
        │
        ├─→ Elegir Dificultad (Fácil, Medio, Difícil)
        │
        ├─→ GameManager genera problema matemático
        │
        ├─→ Jugador resuelve
        │
        ├─→ Validar respuesta (correcto/incorrecto)
        │
        ├─→ Actualizar puntuación y vidas
        │
        └─→ Fin de juego o siguiente problema
```

1. **Menú Principal**: El jugador selecciona la operación y dificultad deseada.
2. **MathEngine** genera aleatoriamente un problema matemático según los parámetros.
3. El jugador ingresa su respuesta en la interfaz.
4. **GameManager** valida la respuesta y proporciona feedback.
5. Se actualiza la puntuación, vidas y estado del juego.
6. El ciclo se repite hasta alcanzar el límite de fallos o tiempo.

## 🚀 Instalación

### Requisitos previos

- **Unity 2022 LTS** o superior (o la versión del proyecto)
- **Visual Studio** o **Rider** (para editar scripts C#)
- **.NET Framework** 4.7.1 o superior
- **Git** (para clonar el repositorio)

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Gal4h4d/Matemagicas.git
   cd Matemagicas
   ```

2. Abre Unity Hub:
   - Selecciona **Add** → elige la carpeta del proyecto
   - Si no tienes la versión correcta de Unity, descárgala

3. Abre el proyecto en Unity:
   - Espera a que se importe todos los Assets
   - Se abrirá automáticamente la escena principal

4. Estructura del entorno:
   - En **Project** (izquierda) verás `Assets/Scenes/` con las diferentes escenas
   - En **Inspector** (derecha) puedes ajustar parámetros de los GameObjects
   - **Play** (botón central superior) para probar el juego en el editor

5. Ejecuta el juego:
   - Presiona el botón **Play** en el editor de Unity
   - O compila para tu plataforma deseada (**File** → **Build Settings**)

## 🔧 Configuración / personalización

- **Cambiar rangos numéricos**: Edita `MathEngine.cs` para modificar los números mínimos y máximos según dificultad
  ```csharp
  public int minNumber = 1;
  public int maxNumber = 10;
  ```

- **Ajustar dificultades**: En `DifficultyManager.cs` puedes cambiar los parámetros:
  ```csharp
  if (difficulty == Difficulty.Easy) {
      timeLimit = 30f;  // segundos
      lives = 5;
  }
  ```

- **Personalizar interfaz**: En las escenas (`.unity`), selecciona los Canvas y ajusta:
  - Colores, fuentes y tamaños en el Inspector
  - Posiciones y layouts de botones y texto

- **Agregar nuevas operaciones**: Crea métodos en `MathEngine.cs`:
  ```csharp
  public int GenerateDivision(int min, int max) {
      // lógica de división
  }
  ```

- **Modificar sonidos**: Arrastra archivos `.mp3` o `.wav` a `Assets/Audio/` y asigna en `AudioManager.cs`

## 📚 Componentes principales

### GameManager
Núcleo del juego que controla el flujo: inicia niveles, valida respuestas, gestiona vidas y puntuación.

### MathEngine
Generador procedural de problemas matemáticos. Define rangos numéricos por operación y dificultad.

### UIManager
Actualiza dinámicamente la interfaz: muestra problemas, respuestas del jugador, puntuación y feedback visual.

### PlayerStats
Almacena datos persistentes: puntuación total, niveles desbloqueados, mejor tiempo. Usa `PlayerPrefs` para guardar entre sesiones.

### DifficultyManager
Define parámetros por nivel: rango numérico, tiempo límite, número de vidas, multiplicador de puntos.

## 🧪 Testing

Puedes probar el juego desde el editor de Unity:

```
Play Mode:
  - Abre cualquier escena
  - Presiona Play
  - Prueba mecánicas y flujo
```

Para compilar y probar la versión final:
```bash
# En Build Settings, selecciona tu plataforma y compila
# File → Build Settings → Build
```

## 🗺️ Estado actual y próximos pasos

- [x] Operaciones básicas (suma, resta, multiplicación)
- [x] Sistema de puntuación y vidas
- [x] Interfaz de menú
- [x] Niveles con dificultad progresiva
- [ ] División y operaciones combinadas
- [ ] Leaderboard / tabla de puntuaciones
- [ ] Sistema de logros y badges
- [ ] Modalidad multijugador local
- [ ] Temas visuales intercambiables
- [ ] Sonido ambiental y efectos personalizados
- [ ] Exportación a plataforma web (WebGL)

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Para contribuir:

1. Fork el repositorio
2. Crea una rama para tu feature (`git checkout -b feature/mi-feature`)
3. Commit tus cambios (`git commit -m 'Agrega mi feature'`)
4. Push a la rama (`git push origin feature/mi-feature`)
5. Abre un Pull Request con descripción detallada

Por favor, asegúrate de que tu código está bien comentado y sigue las convenciones de C# de .NET.

## 👤 Autor

**Juan David** ([Gal4h4d](https://github.com/Gal4h4d)) — proyecto educativo para demostrar mecánicas de gamificación aplicadas al aprendizaje de matemáticas básicas, combinando diseño de juegos con pedagogía.

---

⭐ Si encontraste útil este proyecto, considera dejarle una estrella en GitHub!
