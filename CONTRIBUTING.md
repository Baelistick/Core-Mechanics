# 🤝 Guía de Contribución | Core Mechanics

¡Gracias por tu interés en contribuir a **Core Mechanics**! Bajo la iniciativa de **Null Minds Labs**, buscamos que este proyecto sea una referencia de arquitectura limpia, modular y escalable para la comunidad de Godot 4 y C#.

Para mantener la alta calidad y coherencia del repositorio, te pedimos que sigas estas directrices antes de enviar tu propuesta de código (*Pull Request*).

---

## 🏛️ Estándares de Arquitectura y Código

Cualquier contribución que se envíe para revisión debe cumplir estrictamente con los siguientes puntos:

1. **Lenguaje Estricto (C# .NET):** Todo el sistema debe estar desarrollado en C#. No se aceptarán scripts en GDScript en las ramas principales de mecánicas para mantener la homogeneidad del entorno .NET.
2. **Idioma del Código (Inglés):** Todos los nombres de clases, métodos, variables, interfaces y comentarios dentro del código deben escribirse en **inglés**.
3. **Uso Obligatorio de Namespaces:** Ningún script debe flotar en el espacio global. Debes envolver tu código en un *Namespace* que refleje la ruta física del archivo:
   ```csharp
   namespace CoreMechanics.Mechanics3D.TuNuevaMecanica
   {
       // Tu código aquí
   }
   ```
4. **Principios SOLID (Desacoplamiento):**
   * Evita el uso de cadenas condicionales interminables (`if/else`) para detectar tipos de objetos o comparar strings (*Tags* / `Node.Name`).
   * Prioriza el uso de **Interfaces (`interface`)** o abstracciones para comunicar sistemas independientes.
5. **Optimización y Cuidado del Procesador:**
   * Prohíbido el *spam* de consola o cálculos pesados innecesarios dentro de los bucles de renderizado físicas (`_Process` o `_PhysicsProcess`).
   * Si tu mecánica requiere monitoreo constante en físicas, utiliza patrones como *State Change Detection* (Detección de Cambio de Estado) para que la CPU esté en 0% de sobrecarga cuando el estado sea estático.

---

## 🔄 Flujo para enviar un Pull Request (PR)

1. **Haz un Fork** del repositorio a tu propia cuenta de GitHub.
2. **Crea una nueva rama** para tu mecánica o mejora:
   ```bash
   git checkout -b feature/NombreDeTuMecanica
   ```
3. **Escribe tu código** respetando la jerarquía de carpetas (`res://Mechanics2D/` o `res://Mechanics3D/`).
4. **Crea una escena de prueba** (`Sandbox_TuMecanica.tscn`) donde se demuestre el funcionamiento aislado de tu sistema.
5. Haz un *Commit* con un mensaje claro y descriptivo (en inglés o español):
   ```bash
   git commit -m "Add: New 3D grid placement mechanic using interfaces"
   ```
6. Sube los cambios a tu repositorio remoto:
   ```bash
   git push origin feature/NombreDeTuMecanica
   ```
7. Abre un **Pull Request** hacia la rama `main` de este repositorio.

---

## 🔍 Proceso de Revisión (Code Review)

El líder arquitectónico (*Maintainer*) del proyecto revisará tu propuesta. 
* Si todo está limpio y cumple con las normas, ¡tu código será fusionado y aparecerás como colaborador oficial del proyecto!
* Si detectamos alguna oportunidad de mejora arquitectónica, te dejaremos comentarios constructivos en el PR para que podamos pulir el código juntos antes de integrarlo.

> *"Existen miles de formas de escribir código. Aquí celebramos las estructuras limpias que nos permiten construir mundos infinitos sin romper los cimientos."* — **Null Minds Labs**
