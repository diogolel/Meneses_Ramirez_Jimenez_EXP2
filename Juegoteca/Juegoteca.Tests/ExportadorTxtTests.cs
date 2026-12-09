using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class ExportadorTxtTests : IDisposable
{
    private readonly ExportadorTxt _exportador;
    private readonly Usuario _usuario;
    private readonly string _rutaTemporal;

    public ExportadorTxtTests()
    {
        _exportador = new ExportadorTxt();
        _usuario = DatosPrueba.UsuarioConColecciones();
        _rutaTemporal = Path.Combine(Path.GetTempPath(), $"juegoteca_test_{Guid.NewGuid()}.txt");
    }

    public void Dispose()
    {
        if (File.Exists(_rutaTemporal))
            File.Delete(_rutaTemporal);
    }

    [Fact]
    public void ExportarATxt_UsuarioConColecciones_CreaArchivoEnRutaIndicada()
    {
        // Act
        _exportador.ExportarATxt(_usuario, _rutaTemporal);

        // Assert
        Assert.True(File.Exists(_rutaTemporal));
    }

    [Fact]
    public void ExportarATxt_UsuarioConColecciones_IncluyeJugadorFechaColeccionJuegosYTotalHoras()
    {
        // Act
        _exportador.ExportarATxt(_usuario, _rutaTemporal);
        string contenido = File.ReadAllText(_rutaTemporal);

        // Assert
        Assert.Contains("Ana", contenido);
        Assert.Contains("Fecha:", contenido);
        Assert.Contains("Pendientes", contenido);
        Assert.Contains("Celeste", contenido);
        Assert.Contains("Total de horas: 8 h", contenido);
    }

    [Fact]
    public void ExportarATxt_UsuarioSinColecciones_CreaArchivoSoloConEncabezadoSinExcepcion()
    {
        // Arrange
        var usuarioSinColecciones = new Usuario("Luis");

        // Act
        _exportador.ExportarATxt(usuarioSinColecciones, _rutaTemporal);
        string[] lineas = File.ReadAllLines(_rutaTemporal);

        // Assert
        Assert.True(File.Exists(_rutaTemporal));
        Assert.Equal(2, lineas.Length);
        Assert.Contains("Luis", lineas[0]);
        Assert.Contains("Fecha:", lineas[1]);
    }

    [Fact]
    public void ExportarATxt_DosExportacionesMismaRuta_SobrescribeConUltimoContenido()
    {
        // Arrange
        var segundoUsuario = new Usuario("Carlos");
        segundoUsuario.CrearColeccion("Completados");
        segundoUsuario.AgregarJuegoAColeccion("Completados", new Videojuego("Hades", "Supergiant", 25));

        // Act
        _exportador.ExportarATxt(_usuario, _rutaTemporal);
        _exportador.ExportarATxt(segundoUsuario, _rutaTemporal);
        string contenido = File.ReadAllText(_rutaTemporal);

        // Assert
        Assert.Contains("Carlos", contenido);
        Assert.Contains("Completados", contenido);
        Assert.Contains("Hades", contenido);
        Assert.Contains("Total de horas: 25 h", contenido);
        Assert.DoesNotContain("Ana", contenido);
        Assert.DoesNotContain("Pendientes", contenido);
    }
}