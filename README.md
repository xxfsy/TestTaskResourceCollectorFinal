## Resource Collector

### Description
A prototype of a gameplay mechanic developed as a test task for a Unity Developer position.  
The player controls a character on an isometric map, collects resources from production buildings, and can freely move the camera to explore the scene.  

The project demonstrates skills in **architecture, clean code, and design patterns**.

Try project: https://xxfsy.itch.io/testtaskresourcescollector

---

### Key Features
- 3D scene with five production buildings, each producing a unique resource.  
- Character control: click on the scene or building → move to target → collect resource.  
- Character animations: *Idle*, *Move*, *Gather*.  
- Display of produced and collected resources.  
- Adaptive UI (supports Android and WebGL).  
- Independent camera movement.  
- Data saving:
  - Number of collected and produced resources.  

---

### Technologies & Architecture
- **Unity 6000.0.59f2**  
- **C#**  
- Architecture focused on clean, extendable code.  
- Principles: **SOLID**, **OOP**.  
- Design patterns used: **MVP**, **DI**, **Observer**, **EntryPoint**.  
- Animations handled via **Animator Controller**.  
- Save system implemented with **JSON**.  
- Input handled through the **New Input System**.

---

### Notes & Limitations
Due to time constraints: 
- The **camera script** was implemented using the **legacy Input System**.  
- The check for stopping UI input is a bit **rough** and could be refactored for better clarity.

---

### Supported Platforms
- **WebGL**  

---

### Goal of the Test Task
To demonstrate:  
- Ability to design **clean and scalable architecture**.  
- Proficiency with Unity tools.  
- Understanding of **performance and code readability**.

---