using Cafeteria.Models;

namespace Cafeteria.Services;

/// <summary>
/// Mantiene en memoria la lista de tareas compartida entre las páginas de la aplicación.
/// </summary>
public class TareaService
{
    private int _siguienteId = 1;

    public List<TareaItem> Tareas { get; } = new();

    public int TotalTareas => Tareas.Count;
    public int TareasCompletadas => Tareas.Count(t => t.Completada);
    public int TareasPendientes => Tareas.Count(t => !t.Completada);

    public void AgregarTarea(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            return;

        Tareas.Add(new TareaItem
        {
            Id = _siguienteId++,
            Titulo = titulo.Trim(),
            Completada = false
        });
    }

    public void EliminarTarea(int id)
    {
        var tarea = Tareas.FirstOrDefault(t => t.Id == id);
        if (tarea is not null)
        {
            Tareas.Remove(tarea);
        }
    }
}
