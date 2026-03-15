# 📝 Notes App - .NET MAUI

Aplicación móvil desarrollada con **.NET MAUI** que permite gestionar notas personales de forma sencilla.
La aplicación permite **crear, editar, visualizar y eliminar notas**, almacenando la información localmente mediante **SQLite**, lo que permite que los datos permanezcan guardados incluso después de cerrar la aplicación.

---

# 📱 Características

* Crear nuevas notas
* Editar notas existentes
* Eliminar notas
* Guardado automático en base de datos local
* Persistencia de datos entre cierres de la aplicación
* Ordenamiento de notas por fecha de actualización
* Interfaz simple y fácil de usar
* Validación de campos obligatorios

---

# 🏗 Arquitectura

La aplicación sigue el patrón **MVVM (Model - View - ViewModel)** para separar la lógica de negocio de la interfaz de usuario.

Estructura del proyecto:

```
NotesApp
│
├── Models
│   └── Note.cs
│
├── ViewModels
│   └── NotesViewModel.cs
│
├── Views
│   ├── MainPage.xaml
│   └── NotePage.xaml
│
├── Services
│   └── NoteDatabase.cs
│
└── App.xaml
```

---

# 🗄 Modelo de Datos

La entidad **Note** contiene la siguiente información:

* **Id** → Identificador único
* **Title** → Título de la nota
* **Content** → Contenido de la nota
* **CreatedAt** → Fecha de creación
* **UpdatedAt** → Fecha de última actualización
* **IsPinned** → Indica si la nota está fijada

---

# 💾 Persistencia de Datos

La aplicación utiliza **SQLite** como base de datos local.

Ventajas:

* No requiere conexión a internet
* Base de datos ligera
* Datos almacenados en el dispositivo
* Persistencia entre sesiones de la aplicación

---

# 📲 Funcionalidades principales

### Lista de notas

* Visualización de todas las notas almacenadas
* Ordenadas por fecha de actualización
* Acceso rápido a cada nota

### Crear nota

El usuario puede:

* Escribir un título
* Escribir contenido
* Guardar la nota en la base de datos

### Editar nota

Permite modificar:

* Título
* Contenido

### Eliminar nota

El usuario puede eliminar una nota con confirmación previa.

---

# ⚙ Requisitos Previos

Para ejecutar el proyecto se necesita:

* **Visual Studio 2022 o superior**
* **.NET 8 SDK**
* **Workload de .NET MAUI instalado**
* **Android SDK**

---

# 🚀 Instalación y ejecución

### 1 Clonar el repositorio

```
git clone https://github.com/tu-usuario/notes-maui-app.git
```

### 2 Entrar al proyecto

```
cd notes-maui-app
```

### 3 Restaurar dependencias

```
dotnet restore
```

### 4 Ejecutar la aplicación

Abrir el proyecto en **Visual Studio** y presionar **Run**.

---

# 📦 Tecnologías utilizadas

* .NET MAUI
* C#
* SQLite
* MVVM
* XAML

---

# 📌 Mejoras futuras

* Fijar notas importantes
* Búsqueda de notas
* Sincronización con la nube
* Notificaciones para recordatorios
* Modo oscuro

---

# 👨‍💻 Autor

Proyecto desarrollado con fines académicos para demostrar el uso de **.NET MAUI**, **SQLite** y el patrón **MVVM** en el desarrollo de aplicaciones móviles.

---

# 📄 Licencia

Este proyecto es de uso educativo y libre para aprendizaje.
