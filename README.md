# Simulacro de incendio en la FICCT

Proyecto académico del segundo parcial. Simulador en primera persona ambientado en la Facultad de Ingeniería en Ciencias de la Computación y Telecomunicaciones (FICCT). El jugador debe activar la alarma, ayudar a las personas que necesitan asistencia y evacuar antes de que el incendio, el humo o el tiempo disponible impidan completar la misión.

## Requisitos y ejecución

- Unity **2022.3.48f1**.
- Universal Render Pipeline (URP), Input System, AI Navigation y TextMesh Pro. Las dependencias están declaradas en `Packages/manifest.json`.
- Clonar o descargar el repositorio, abrir su carpeta raíz desde Unity Hub y esperar la importación de los recursos.
- Abrir `Assets/Scenes/SampleScene.unity` y pulsar Play.
- Para generar el ejecutable: File > Build Settings, seleccionar Windows, agregar la escena si no está incluida y pulsar Build. Conservar todos los archivos generados junto al ejecutable.

## Controles

| Control | Acción |
|---|---|
| W, A, S, D | Desplazarse |
| Ratón | Mirar alrededor |
| Shift izquierdo | Correr |
| Ctrl izquierdo | Agacharse |
| E | Interactuar con alarma, puertas, extintor y personas |
| Clic izquierdo (mantener) | Utilizar el extintor equipado |
| Enter | Finalizar cuando se cumpla el objetivo de rescate |
| R | Reiniciar la partida |

El script del punto de encuentro también contempla interacción con E y F cerca del punto, sujeta a las condiciones de finalización y a que el componente esté configurado en la escena.

## Misiones y mecánicas

1. Activar el pulsador de alarma para iniciar la emergencia.
2. Encontrar a las personas heridas o desorientadas, interactuar con E y guiarlas hasta el punto de encuentro. El objetivo mínimo predeterminado es de tres rescates.
3. Evitar el fuego y el humo, utilizar rutas alternativas cuando haya bloqueos y dirigirse al patio de encuentro.
4. Finalizar con Enter una vez completado el objetivo. La pantalla de resultados muestra el tiempo, los rescates, la puntuación, las misiones cumplidas y el éxito o fracaso.

El límite de tiempo predeterminado es de cuatro minutos. Los fuegos pequeños pueden apagarse con el extintor; los grandes no. Las llamas se reducen progresivamente al recibir la descarga. El extintor dispone de indicador de carga y recarga automática de cinco segundos al agotarse. El humo causa más daño de pie que agachado.

### Puntuación de rescates

| Persona | Puntos |
|---|---:|
| Verde | 30 |
| Amarilla | 50 |
| Ingeniero especial (morado) | 100 |

Los valores de tiempo, daño, alcance y otros parámetros serializados pueden modificarse desde el Inspector de Unity.

## Ubicación de los requerimientos

Los scripts de emergencia se encuentran en `Assets/Scripts/Emergencia/`.

| Requerimiento | Archivos o recursos |
|---|---|
| Escenario FICCT, aulas, pisos, escaleras y salidas | `Assets/Prefabs/FACULTAD.fbx`, `Assets/Scenes/SampleScene.unity` |
| Colisiones y límites del escenario | `Assets/Scripts/ControladorPrimeraPersona.cs`, `Assets/Scripts/LimiteEscenario.cs`, configuración de la escena |
| Personas con NavMesh, patrullaje, evacuación y rescate | `PersonaEvacuando.cs`, `Assets/Scenes/SampleScene/NavMesh-Puntos.asset`, prefabs de personas |
| Activación de alarma | `GestorEmergencia.cs`, `PulsadorAlarma.cs`, `Assets/Audio/Alarma.wav` |
| Interacción y puertas | `InteraccionJugador.cs`, `Assets/Scripts/Puerta.cs` |
| Extintor, raycast y partículas | `Extintor.cs`, `Fuego.cs`, `Assets/Prefabs/FireExt.fbx` |
| Crecimiento y propagación del incendio | `Fuego.cs`, `PropagacionIncendio.cs`, `Assets/Prefabs/Fuego.prefab` |
| Humo, daño y agacharse | `ZonaHumo.cs`, `HumoAmbiente.cs`, `SaludJugador.cs`, `Assets/Scripts/ControladorPrimeraPersona.cs` |
| Bloqueo de rutas y recálculo de navegación | `BloqueoRuta.cs`, `PersonaEvacuando.cs`, configuración NavMesh de la escena |
| Señalización con Shader Graph | `SenalSalida.cs`, archivo `.shadergraph` en `Assets/`, `Assets/Materiales/Mat_Salida.mat` |
| Iluminación de emergencia | `LucesAlarma.cs` |
| Punto de encuentro, HUD, puntuación, resultados y reinicio | `PuntoEncuentro.cs`, `ResultadosSimulacro.cs`, `SaludJugador.cs` |

## Estructura del repositorio

```text
Assets/          Recursos, escenas, scripts y archivos .meta
Packages/        Dependencias de Unity
ProjectSettings/ Configuración del proyecto
.gitignore       Exclusiones de archivos generados
README.md        Documentación
```

## Ejecutable y video de demostración

- Ejecutable Windows: pendiente de agregar el enlace de descarga de la build completa.
- Video de partida completa (2 a 3 minutos): pendiente de agregar el enlace.

La configuración de la escena y el funcionamiento de las mecánicas deben comprobarse ejecutando el proyecto en Unity antes de la entrega.
