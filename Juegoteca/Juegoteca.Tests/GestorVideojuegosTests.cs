using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class GestorVideojuegosTests
{
    private readonly GestorVideojuegos _gestor;

    public GestorVideojuegosTests()
    {
        _gestor = DatosPrueba.GestorPoblado();
    }

    [Fact]
    public void Constructor_NuevoGestor_TieneListaVaciaEIndependiente()
    {
        // Arrange & Act
        var gestor1 = new GestorVideojuegos();
        var gestor2 = new GestorVideojuegos();

        // Assert
        Assert.NotNull(gestor1.JuegosDisponibles);
        Assert.Empty(gestor1.JuegosDisponibles);
        Assert.NotSame(gestor1.JuegosDisponibles, gestor2.JuegosDisponibles);
    }

    [Fact]
    public void AgregarJuego_NuevoYDuplicado_PasaDeOchoANueveSinDuplicar()
    {
        // Arrange
        var nuevo = new Videojuego("Doom", "id Software", 15);

        // Act
        _gestor.AgregarJuego(nuevo);
        _gestor.AgregarJuego(nuevo);

        // Assert
        Assert.Equal(9, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void AgregarJuego_Nulo_LanzaArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _gestor.AgregarJuego(null!));
    }

    [Fact]
    public void EliminarJuego_Existente_RetornaTrueYQuedanSiete()
    {
        // Arrange
        var juego = _gestor.JuegosDisponibles[0];

        // Act
        bool eliminado = _gestor.EliminarJuego(juego);

        // Assert
        Assert.True(eliminado);
        Assert.Equal(7, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void EliminarJuego_Inexistente_RetornaFalseYSiguenOcho()
    {
        // Arrange
        var inexistente = new Videojuego("NoExiste", "Nadie", 10);

        // Act
        bool eliminado = _gestor.EliminarJuego(inexistente);

        // Assert
        Assert.False(eliminado);
        Assert.Equal(8, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void EliminarPorIndice_IndiceValido_RetornaTrueYQuedanSiete()
    {
        // Act
        bool eliminado = _gestor.EliminarPorIndice(0);

        // Assert
        Assert.True(eliminado);
        Assert.Equal(7, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void EliminarPorIndice_IndiceFueraDeRango_RetornaFalseYSiguenOcho()
    {
        // Act
        bool negativo = _gestor.EliminarPorIndice(-1);
        bool mayor = _gestor.EliminarPorIndice(99);

        // Assert
        Assert.False(negativo);
        Assert.False(mayor);
        Assert.Equal(8, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void BuscarPorTitulo_CoincidenciaParcialSinMayusculas_EncuentraHollowKnight()
    {
        // Act
        var resultados = _gestor.BuscarPorTitulo("KNIGHT");

        // Assert
        Assert.Single(resultados);
        Assert.Equal("Hollow Knight", resultados[0].Titulo);
    }

    [Fact]
    public void BuscarPorTitulo_SinCoincidencias_RetornaListaVacia()
    {
        // Act
        var resultados = _gestor.BuscarPorTitulo("xyz");

        // Assert
        Assert.Empty(resultados);
    }

    [Fact]
    public void LimpiarCatalogo_GestorPoblado_DejaListaVacia()
    {
        // Act
        _gestor.LimpiarCatalogo();

        // Assert
        Assert.Empty(_gestor.JuegosDisponibles);
    }

    [Fact]
    public void CatalogoVacio_BuscarOEliminar_NoLanzaExcepcion()
    {
        // Arrange
        var vacio = new GestorVideojuegos();
        var juego = DatosPrueba.Catalogo()[0];

        // Act
        var encontrados = vacio.BuscarPorTitulo("Celeste");
        bool elimJuego = vacio.EliminarJuego(juego);
        bool elimIndice = vacio.EliminarPorIndice(0);

        // Assert
        Assert.Empty(encontrados);
        Assert.False(elimJuego);
        Assert.False(elimIndice);
    }
}