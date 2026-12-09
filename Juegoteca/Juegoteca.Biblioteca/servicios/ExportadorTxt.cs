using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Servicios;

public class ExportadorTxt : IExportador
{
    public void ExportarATxt(Usuario usuario, string rutaArchivo)
    {
        List<string> lineas = new List<string>
        {
            $"Jugador: {usuario.Nombre}",
            $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}"
        };

        foreach (var c in usuario.Colecciones)
        {
            lineas.Add("");
            lineas.Add($"Colección: {c.Key}");
            int totalHoras = 0;
            foreach (var j in c.Value)
            {
                lineas.Add($" - {j}");
                totalHoras += j.HorasJuego;
            }
            lineas.Add($"Total de horas: {totalHoras} h");
        }

        File.WriteAllLines(rutaArchivo, lineas);
    }
}