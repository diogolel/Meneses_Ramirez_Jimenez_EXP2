<div align="center">

# Sistema de Gestión de Videojuegos (Juegoteca)
### Examen Parcial 2 Técnicas de Programación

[![Stars](https://img.shields.io/github/stars/diogolel/Meneses_Ramirez_Jimenez_EXP2?style=for-the-badge&color=7C3AED)](https://github.com/diogolel/Meneses_Ramirez_Jimenez_EXP2/stargazers)
[![Issues](https://img.shields.io/github/issues/diogolel/Meneses_Ramirez_Jimenez_EXP2?style=for-the-badge&color=F59E0B)](https://github.com/diogolel/Meneses_Ramirez_Jimenez_EXP2/issues)
[![License](https://img.shields.io/github/license/diogolel/Meneses_Ramirez_Jimenez_EXP2?style=for-the-badge&color=10B981)](https://github.com/diogolel/Meneses_Ramirez_Jimenez_EXP2/blob/main/LICENSE)
</div>

---

Proyecto en C# (.NET 8) con pruebas unitarias en xUnit — Técnicas de Programación 2027-1 (Actividad opcional individual).

## Autor
- **Diego Jiménez Jiménez** — GitHub: [@diogolel](https://github.com/diogolel)

## Estructura

```
Meneses_Ramirez_Jimenez_EXP2/
├── 📁 Juegoteca/
│   ├── Juegoteca.sln
│   ├── 📁 Juegoteca.Consola/
│   │   └── Program.cs
│   ├── 📁 Juegoteca.Biblioteca/
│   │   ├── 📁 Interfaces/
│   │   ├── 📁 Modelos/
│   │   ├── 📁 Gestores/
│   │   └── 📁 Servicios/
│   └── 📁 Juegoteca.Tests/
│       ├── 📁 Datos/
│       ├── AlgoritmosTests.cs
│       ├── ExportadorTxtTests.cs
│       ├── GestorVideojuegosTests.cs
│       ├── ServicioVideojuegosTests.cs
│       ├── UsuarioTests.cs
│       └── VideojuegoTests.cs
├── .gitignore
└── README.md
```
## Ejecución y pruebas
```bash
dotnet build Juegoteca/Juegoteca.sln
dotnet test Juegoteca/Juegoteca.sln
dotnet run --project Juegoteca/Juegoteca.Consola
