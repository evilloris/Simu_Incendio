# Simulacro de incendio FICCT

Proyecto académico de simulación de evacuación ante incendios en primera persona, desarrollado en Unity para el segundo parcial. El jugador debe activar la alarma, auxiliar a las personas que necesitan ayuda y completar el rescate antes de que termine el tiempo.

## Requisitos y ejecución

- Unity 2022.3.48f1 (versión registrada en el proyecto).
- Unity Hub y los paquetes definidos en `Packages/manifest.json`.
- Clonar o descargar el repositorio y abrir su carpeta raíz desde Unity Hub.
- Esperar la importación y abrir `Assets/Scenes/SampleScene.unity`.
- Presionar Play. Para generar un ejecutable, incluir la escena en Build Settings y seleccionar Windows.

## Controles

| Control | Acción |
| --- | --- |
| W, A, S, D | Movimiento |
| Ratón | Mirar alrededor |
| Shift izquierdo | Correr |
| Ctrl izquierdo | Agacharse |
| E | Interactuar con alarma, personas, puertas y extintor |
| Clic izquierdo mantenido | Utilizar el extintor equipado |
| Enter | Finalizar exitosamente tras rescatar al menos tres personas |
| R | Reiniciar |

El código también permite finalizar con E o F en el punto de encuentro si se cumple el objetivo de rescate.

## Misiones

1. Activar la alarma de emergencia.
2. Guiar al menos a tres personas heridas o desorientadas hasta el punto de encuentro. El rescate se registra al llegar el NPC a dicho punto.
3. Confirmar la finalización con Enter. El límite configurado es de cuatro minutos; agotar el tiempo o perder la salud produce una derrota.

## Implementación y ubicación

Los scripts de emergencia se encuentran en `Assets/Scripts/Emergencia/`.

| Sistema | Archivo o recurso |
| --- | --- |
| Modelo de la facultad y escena | `Assets/Prefabs/FACULTAD.fbx`, `Assets/Scenes/SampleScene.unity` |
| Movimiento y límites | `Assets/Scripts/ControladorPrimeraPersona.cs`, `LimiteEscenario.cs` |
| NPC, recorridos y rescate | `PersonaEvacuando.cs`, prefabs `Persona` y `Personas` |
| Navegación | `Assets/Scenes/SampleScene/NavMesh-Puntos.asset` |
| Alarma | `GestorEmergencia.cs`, `PulsadorAlarma.cs` |
| Fuego y propagación | `Fuego.cs`, `PropagacionIncendio.cs` |
| Extintor, partículas y recarga | `Extintor.cs` |
| Humo y salud | `HumoAmbiente.cs`, `ZonaHumo.cs`, `SaludJugador.cs` |
| Bloqueo de rutas | `BloqueoRuta.cs` |
| Señalización y luces | `SenalSalida.cs`, `LucesAlarma.cs` |
| Interacción y puertas | `InteraccionJugador.cs`, `Assets/Scripts/Puerta.cs` |
| Punto de encuentro | `PuntoEncuentro.cs` |
| HUD TextMeshPro, temporizador y resultados | `ResultadosSimulacro.cs` |

El extintor utiliza detección mediante rayos y barrido esférico, muestra su carga y se recarga automáticamente al agotarse. El HUD cuenta las personas que necesitan ayuda y los rescates registrados.

## Estructura del repositorio

- `Assets/`: escenas, scripts, modelos, materiales, prefabs y metadatos.
- `Packages/`: dependencias del proyecto.
- `ProjectSettings/`: configuración de Unity.

## Entrega y comprobación

El ejecutable y el video demostrativo de 2 a 3 minutos deben adjuntarse o enlazarse cuando estén disponibles. Antes de entregar, comprobar en Unity la cantidad de NPC, los estados de las personas que necesitan ayuda, las rutas de evacuación, la alarma, el fuego, el HUD y la finalización. La documentación describe el código y los recursos del proyecto; no sustituye una prueba de ejecución.
