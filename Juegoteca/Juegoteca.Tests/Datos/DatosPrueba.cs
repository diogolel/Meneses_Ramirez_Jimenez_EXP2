using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using System.Numerics;
namespace Juegoteca.Tests.Datos;
public static class DatosPrueba
{
    public static List<Videojuego> Catalogo()
    {
        return new List<Videojuego> {
new Videojuego("Celeste", "Maddy", 8),
new Videojuego("Tetris", "TetrisCo", 5),
new Videojuego("Hades", "Supergiant", 25),
new Videojuego("Tetris", "The Tetris Company", 5),
new Videojuego("Portal 2", "Valve", 10),
new Videojuego("Stardew Valley", "ConcernedApe", 60),
new Videojuego("Hades", "Supergiant", 25),
new Videojuego("Zelda: BOTW", "Nintendo", 120)
};
    }
    public static GestorVideojuegos GestorPoblado()
    {
        var g = new GestorVideojuegos();
        foreach (var j in Catalogo()) g.AgregarJuego(j);
        return g;
    }
    public static Usuario UsuarioConColecciones()
    {
        var u = new Usuario("Ana");
        u.CrearColeccion("Pendientes");
        u.AgregarJuegoAColeccion("Pendientes", new Videojuego("Celeste", "Maddy", 8));
        return u;
    }
}