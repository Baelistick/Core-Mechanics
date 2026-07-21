# ⚙️ Core Mechanics | Biblioteca de Mecánicas en Godot 4 (C# .NET)

![Godot Engine](https://img.shields.io/badge/Godot_4.6+-C%23_.NET-0052FF?style=for-the-badge&logo=godotengine&logoColor=white)
![Architecture](https://img.shields.io/badge/Arquitectura-Desacoplada_%7C_SOLID-8A2BE2?style=for-the-badge)
![License](https://img.shields.io/badge/Licencia-MIT-00E5FF?style=for-the-badge)

> **"Modularidad, escalabilidad y código limpio para mundos interactivos."**  
> — *Null Minds Labs*

---

## 📌 Sobre el Proyecto

**Core Mechanics** es una biblioteca de mecánicas aisladas y modulares de código abierto desarrollada en **Godot 4 (C# / .NET)** por **Null Minds Labs**. 

El objetivo primordial de este repositorio es separar y categorizar estrictamente las mecánicas **2D** y **3D**, ofreciendo a la comunidad arquitecturas desacopladas, robustas y listas para ser importadas y escaladas en cualquier tipo de proyecto, desde prototipos hasta desarrollos comerciales.

Cada módulo dentro de esta biblioteca ha sido programado priorizando el código limpio (*Clean Code*), el desacoplamiento estructural y la optimización de memoria.

---

## ⚖️ Filosofía de Desarrollo (Manifiesto Null Minds Labs)

> [!NOTE]  
> **Nuestra visión sobre el código:**  
> En **Null Minds Labs** entendemos que la arquitectura de software no es un dogma absoluto. Este repositorio tiene un propósito **estrictamente educativo, documentativo y experimental**.  
> 
> No nos consideramos genios indiscutibles, ni pretendemos afirmar que nuestras soluciones sean la "única manera correcta" de programar. Existen cientos de formas brillantes de resolver un problema en código: mediante señales, arquitectura basada en recursos, eventos globales o composición de nodos.  
> 
> La forma en que cada programador aborda y resuelve un reto lógico es única, y siempre estaremos orgullosos de esa diversidad. **Después de todo, si existiera una sola forma de escribir código, sería un mundo muy aburrido.**

---

## 🗂️ Estructura del Repositorio

El proyecto sigue una jerarquía estricta basada en *Namespaces* en C# que reflejan con fidelidad la ubicación física de los archivos en el proyecto:

```text
res://
 ├── Core/
 ├── Mechanics2D/
 └── Mechanics3D/
      └── InteractionSystem/
           ├── Resources/
           ├── Scenes/
           │    └── Sandbox_Interaction3D.tscn
           └── Scripts/
                ├── IInteractable.cs         <-- Contrato de Interacción (SOLID - OCP)
                ├── InteractorRaycast.cs     <-- Sensor de Cámara (State Change Detection)
                ├── StrongBox.cs             <-- Actor A (Prueba de Estado Booleano)
                └── MagicPedestal.cs         <-- Actor B (Prueba de Materiales Dinámicos)
```

---

## 🚀 Mecánica Destacada: Sistema de Interacción 3D Desacoplado

Inauguramos la sección **Mechanics3D** con un sistema de interacción que elimina por completo la necesidad de utilizar largas cadenas condicionales (`if/else`) o verificaciones frágiles basadas en etiquetas (*Tags*) y nombres de nodos.

### ✨ Características Técnicas:

* **Desacoplamiento Absoluto mediante Interfaces (`IInteractable`):**  
  El jugador y su cámara son completamente "ciegos" a la identidad del objeto que tienen enfrente. El rayo sensor solo verifica si el objeto colisionado firmó el contrato `IInteractable`. Si es así, ejecuta la acción sin crear dependencias cruzadas.
  
* **Seguridad en Compilación (*Compile-Time Safety*):**  
  Al utilizar interfaces de C#, el compilador garantiza al 100% que cualquier nuevo objeto interactuable implemente obligatoriamente los métodos `Interact()` y `GetInteractionMessage()`, aislando errores de lógica a nivel individual.

* **Optimización de Memoria (*State Change Detection*):**  
  Para evitar la saturación del búfer de la consola, el *spam* de 60 mensajes por segundo en el ciclo `_PhysicsProcess` y los tirones provocados por el Recolector de Basura (*Garbage Collection* / *Stuttering*), el sistema implementa un trackeo de memoria que solo ejecuta código cuando la mirada del jugador cambia de un objeto a otro:

  ```csharp
  // El sistema solo procesa feedback cuando se detecta un cambio en el objetivo mirado:
  if (actualObject != _lastViewObject)
  {
      _lastViewObject = actualObject;
      // Lógica de feedback visual/consola optimizada (0% carga de CPU en reposo)
  }
  ```

---

## 🎮 Actores de Muestra en el Sandbox

Dentro de la escena `Sandbox_Interaction3D.tscn` encontrarás dos ejemplos listos para probar:

1. **`StrongBox.cs` (Caja Fuerte):** Demuestra el manejo de estados internos (abierto/cerrado) y el cambio dinámico de mensajes en la interfaz de usuario dependiendo del estado booleano actual.
2. **`MagicPedestal.cs` (Pedestal Mágico):** Demuestra la manipulación de recursos visuales del motor en tiempo real, alterando el material y generating colores aleatorios (`StandardMaterial3D`) al momento de recibir la interacción.

---

## 🛠️ Cómo Importar un Módulo a tu Proyecto

1. Clona este repositorio o descarga el archivo `.zip`:
   ```bash
   git clone https://github.com/TuUsuario/CoreMechanics.git
   ```
2. Copia la carpeta del módulo deseado (por ejemplo, `res://Mechanics3D/InteractionSystem`) y pégala dentro de la carpeta de tu proyecto en Godot 4.
3. Asegúrate de compilar tu solución de C# desde el motor o tu editor de código para que .NET reconozca los nuevos *Namespaces* e interfaces.
4. ¡Arrastra la escena de prueba al editor y ejecuta para comenzar a construir!

---

## 🤝 Contribuciones

Este es un espacio abierto para la experimentación. Si tienes una propuesta de mejora, una refactorización más limpia o una nueva mecánica que quieras aportar a la biblioteca (2D o 3D), los *Pull Requests* son completamente bienvenidos.

---

<p align="center">
  <b>Desarrollado con orgullo y pasión por el código por <a href="#">Null Minds Labs</a></b>
</p>
