<div align="center">

# 👥 Práctica 7 — App de Contactos con CollectionView (.NET MAUI)

**Agenda de contactos multiplataforma con `CollectionView`, `DataTemplate` con avatares, búsqueda en tiempo real, contador dinámico y arquitectura MVVM**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Android](https://img.shields.io/badge/Android-API%2033-3DDC84?style=for-the-badge&logo=android&logoColor=black)](https://developer.android.com/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-mvvm) • [Flujo de Interacción](#-flujo-de-búsqueda-y-selección) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Implementa una **Agenda de Contactos** enfocada en el uso avanzado de `CollectionView` bajo el patrón **MVVM**, incorporando un `DataTemplate` personalizado con avatares, filtrado de búsqueda en tiempo real, contador dinámico de resultados, visualización de detalles al seleccionar un contacto y creación de nuevos registros mediante `DisplayPromptAsync`.

---

## 🧭 Arquitectura MVVM

```mermaid
flowchart TD
    UI[MainPage.xaml<br/>SearchBar + CollectionView + DataTemplate] -->|DataBinding & Commands| VM[ContactsViewModel<br/>INotifyPropertyChanged]
    UI -->|SelectionChanged / Eventos| CB[MainPage.xaml.cs<br/>Code-Behind]
    CB -->|Muestra detalles / DisplayPromptAsync| UI
    VM -->|Filtra y gestiona| OC[ObservableCollection&lt;Contact&gt;<br/>Lista Filtrada + Contador]
    OC -->|Renderiza ítems| M[Models/Contact.cs<br/>Nombre, Teléfono, Avatar]
```

---

## ⚡ Flujo de Búsqueda y Selección

Ciclo de interacción al filtrar, seleccionar o agregar un contacto:

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as MainPage (SearchBar / CollectionView)
    participant VM as ContactsViewModel
    participant Page as Página Activa (DisplayAlert / Prompt)

    Usuario->>UI: Escribe en la barra de búsqueda
    UI->>VM: Actualiza SearchText
    VM->>VM: Filtra colección y recalcula contador
    VM-->>UI: Notifica cambios (CollectionView actualizado)

    Usuario->>UI: Toca un contacto de la lista
    UI->>Page: Dispara selección y abre detalles del contacto
    Page-->>Usuario: Muestra información completa del contacto

    Usuario->>UI: Presiona Agregar Contacto (Bonus)
    UI->>Page: Solicita datos con DisplayPromptAsync
    Page->>VM: Inserta nuevo Contact en la colección
    VM-->>UI: Actualiza lista y contador dinámico
```

---

## 🧩 Componentes Implementados

| Componente | Responsabilidad |
| :--- | :--- |
| **Modelo (`Models/`)** | Define la estructura del contacto (nombre, teléfono, correo e iniciales/avatar) para el enlace de datos. |
| **ViewModel (`ViewModels/`)** | Implementa `INotifyPropertyChanged`, gestiona la colección completa y filtrada (`ObservableCollection`), la lógica de búsqueda en tiempo real y el contador dinámico de resultados. |
| **Vista (`MainPage.xaml`)** | Contiene `SearchBar`, etiqueta de contador dinámico y `CollectionView` con `DataTemplate` personalizado con avatares. |
| **Interacción (`MainPage.xaml.cs`)** | Maneja la selección de contactos mostrando sus detalles en la página activa y permite agregar nuevos registros con `DisplayPromptAsync` *(Bonus)*. |

---

## 📁 Estructura del Proyecto

```text
AppDeContactos_Practica7_AnderssonBeltre/
├── Models/                     # Modelo de contacto y propiedades de avatar
├── ViewModels/                 # Lógica MVVM, búsqueda en tiempo real y contador
├── Platforms/                  # Configuración nativa (Android, iOS, Windows)
├── Resources/                  # Estilos, fuentes, colores e íconos
├── App.xaml / AppShell.xaml    # Configuración global y navegación
├── MainPage.xaml(.cs)          # CollectionView, DataTemplate, selección y DisplayPromptAsync
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/AppDeContactos_Practica7_AnderssonBeltre.git]
   cd AppDeContactos_Practica7_AnderssonBeltre
   ```
2. Abrir la solución `.sln` en **Visual Studio 2022**.
3. Restaurar paquetes y recompilar (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)