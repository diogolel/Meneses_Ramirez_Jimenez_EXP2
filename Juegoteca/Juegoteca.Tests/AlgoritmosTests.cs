using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class AlgoritmosTests
{
    private readonly GestorVideojuegos _gestor;

    public AlgoritmosTests()
    {
        _gestor = DatosPrueba.GestorPoblado();
    }

    [Fact]
    public void QuickSort_CatalogoPoblado_OrdenaEnElLugarAscendentePorHoras()
    {
        // Arrange
        var lista = _gestor.JuegosDisponibles;

        // Act
        _gestor.QuickSort(lista);

        // Assert
        Assert.Equal("Tetris", lista[0].Titulo);
        Assert.Equal("Zelda: BOTW", lista[^1].Titulo);
        for (int i = 0; i < lista.Count - 1; i++)
            Assert.True(lista[i].HorasJuego <= lista[i + 1].HorasJuego);
    }

    [Fact]
    public void MergeSort_CatalogoPoblado_RetornaNuevaListaOrdenadaSinModificarOriginal()
    {
        // Arrange
        var original = _gestor.JuegosDisponibles;
        var ordenOriginal = original.Select(j => j.Titulo).ToList();

        // Act
        var ordenada = _gestor.MergeSort(original);

        // Assert
        Assert.NotSame(original, ordenada);
        Assert.Equal("Tetris", ordenada[0].Titulo);
        Assert.Equal("Zelda: BOTW", ordenada[^1].Titulo);
        for (int i = 0; i < ordenada.Count - 1; i++)
            Assert.True(ordenada[i].HorasJuego <= ordenada[i + 1].HorasJuego);
        Assert.Equal(ordenOriginal, original.Select(j => j.Titulo).ToList());
    }

    [Fact]
    public void QuickSortYMergeSort_ListaVacia_NoLanzanExcepcion()
    {
        // Arrange
        var listaQuick = new List<Videojuego>();
        var listaMerge = new List<Videojuego>();

        // Act
        _gestor.QuickSort(listaQuick);
        var resMerge = _gestor.MergeSort(listaMerge);

        // Assert
        Assert.Empty(listaQuick);
        Assert.Empty(resMerge);
    }

    [Fact]
    public void QuickSortYMergeSort_UnElemento_NoLanzanExcepcionYConservanElemento()
    {
        // Arrange
        var juego = new Videojuego("Hades", "Supergiant", 25);
        var listaQuick = new List<Videojuego> { juego };
        var listaMerge = new List<Videojuego> { juego };

        // Act
        _gestor.QuickSort(listaQuick);
        var resMerge = _gestor.MergeSort(listaMerge);

        // Assert
        Assert.Single(listaQuick);
        Assert.Equal("Hades", listaQuick[0].Titulo);
        Assert.Single(resMerge);
        Assert.Equal("Hades", resMerge[0].Titulo);
    }

    [Fact]
    public void QuickSortYMergeSort_HorasRepetidas_OrdenanCorrectamente()
    {
        // Arrange
        var listaQuick = new List<Videojuego>
        {
            new Videojuego("Juego A", "Estudio", 20),
            new Videojuego("Juego B", "Estudio", 10),
            new Videojuego("Juego C", "Estudio", 20),
            new Videojuego("Juego D", "Estudio", 10)
        };
        var listaMerge = new List<Videojuego>(listaQuick);

        // Act
        _gestor.QuickSort(listaQuick);
        var resMerge = _gestor.MergeSort(listaMerge);

        // Assert
        for (int i = 0; i < listaQuick.Count - 1; i++)
        {
            Assert.True(listaQuick[i].HorasJuego <= listaQuick[i + 1].HorasJuego);
            Assert.True(resMerge[i].HorasJuego <= resMerge[i + 1].HorasJuego);
        }
    }

    [Fact]
    public void BusquedaBinaria_TitulosExistentes_RetornaIndiceValidoSinDistinguirMayusculas()
    {
        // Act
        int indiceHades = _gestor.BusquedaBinaria("Hades");
        int indicePortal = _gestor.BusquedaBinaria("PORTAL 2");

        // Assert
        Assert.True(indiceHades >= 0);
        Assert.True(indicePortal >= 0);
    }

    [Fact]
    public void BusquedaBinaria_TituloInexistente_RetornaMenosUno()
    {
        // Act
        int indice = _gestor.BusquedaBinaria("JuegoQueNoExiste");

        // Assert
        Assert.Equal(-1, indice);
    }

    [Fact]
    public void BusquedaBinaria_CatalogoVacio_RetornaMenosUno()
    {
        // Arrange
        var gestorVacio = new GestorVideojuegos();

        // Act
        int indice = gestorVacio.BusquedaBinaria("Hades");

        // Assert
        Assert.Equal(-1, indice);
    }

    [Fact]
    public void BusquedaBinaria_DespuesDeBuscar_NoAlteraOrdenOriginalDelCatalogo()
    {
        // Arrange
        var ordenOriginal = _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList();

        // Act
        _gestor.BusquedaBinaria("Hades");

        // Assert
        Assert.Equal(ordenOriginal, _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList());
    }
}