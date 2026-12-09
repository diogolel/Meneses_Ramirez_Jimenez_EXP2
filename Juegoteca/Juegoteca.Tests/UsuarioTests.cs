using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class UsuarioTests
{
    [Fact]
    public void Constructor_NombreValido_AsignaNombreYColeccionesVacias()
    {
        // Arrange & Act
        var usuario = new Usuario("Ana");

        // Assert
        Assert.Equal("Ana", usuario.Nombre);
        Assert.NotNull(usuario.Colecciones);
        Assert.Empty(usuario.Colecciones);
    }

    [Fact]
    public void CrearColeccion_NombreNuevo_CreaClaveConListaVacia()
    {
        // Arrange
        var usuario = new Usuario("Ana");

        // Act
        usuario.CrearColeccion("Pendientes");

        // Assert
        Assert.True(usuario.Colecciones.ContainsKey("Pendientes"));
        Assert.Empty(usuario.Colecciones["Pendientes"]);
    }

    [Fact]
    public void CrearColeccion_NombreDuplicado_LanzaInvalidOperationException()
    {
        // Arrange
        var usuario = DatosPrueba.UsuarioConColecciones();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => usuario.CrearColeccion("Pendientes"));
    }

    [Fact]
    public void AgregarJuegoAColeccion_MismoJuegoDosVeces_SeAgregaUnaSolaVez()
    {
        // Arrange
        var usuario = new Usuario("Ana");
        usuario.CrearColeccion("Favoritos");
        var juego = DatosPrueba.Catalogo()[0];

        // Act
        usuario.AgregarJuegoAColeccion("Favoritos", juego);
        usuario.AgregarJuegoAColeccion("Favoritos", juego);

        // Assert
        Assert.Single(usuario.Colecciones["Favoritos"]);
    }

    [Fact]
    public void AgregarJuegoAColeccion_ColeccionInexistente_LanzaKeyNotFoundException()
    {
        // Arrange
        var usuario = new Usuario("Ana");
        var juego = DatosPrueba.Catalogo()[0];

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => usuario.AgregarJuegoAColeccion("NoExiste", juego));
    }

    [Fact]
    public void ContarJuegos_DosColeccionesConUnJuego_RetornaDos()
    {
        // Arrange
        var usuario = new Usuario("Ana");
        var catalogo = DatosPrueba.Catalogo();
        usuario.CrearColeccion("Pendientes");
        usuario.CrearColeccion("Completados");
        usuario.AgregarJuegoAColeccion("Pendientes", catalogo[0]);
        usuario.AgregarJuegoAColeccion("Completados", catalogo[1]);

        // Act
        int total = usuario.ContarJuegos();

        // Assert
        Assert.Equal(2, total);
    }

    [Fact]
    public void ContarJuegos_SinColecciones_RetornaCero()
    {
        // Arrange
        var usuario = new Usuario("Ana");

        // Act
        int total = usuario.ContarJuegos();

        // Assert
        Assert.Equal(0, total);
    }

    [Fact]
    public void ObtenerColeccion_ColeccionExistente_DevuelveListaConJuegos()
    {
        // Arrange
        var usuario = DatosPrueba.UsuarioConColecciones();

        // Act
        var lista = usuario.ObtenerColeccion("Pendientes");

        // Assert
        Assert.Single(lista);
        Assert.Equal("Celeste", lista[0].Titulo);
    }

    [Fact]
    public void EliminarColeccion_ExistenteYRepetida_RetornaTrueLuegoFalse()
    {
        // Arrange
        var usuario = DatosPrueba.UsuarioConColecciones();

        // Act
        bool primera = usuario.EliminarColeccion("Pendientes");
        bool segunda = usuario.EliminarColeccion("Pendientes");

        // Assert
        Assert.True(primera);
        Assert.False(segunda);
    }

    [Fact]
    public void CrearColeccion_EnUnUsuario_NoAfectaAOtroUsuario()
    {
        // Arrange
        var usuario1 = new Usuario("Ana");
        var usuario2 = new Usuario("Luis");

        // Act
        usuario1.CrearColeccion("Pendientes");

        // Assert
        Assert.True(usuario1.Colecciones.ContainsKey("Pendientes"));
        Assert.False(usuario2.Colecciones.ContainsKey("Pendientes"));
    }
}
