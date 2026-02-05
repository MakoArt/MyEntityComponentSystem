// Gestor encargado de crear entidades nuevas.
public class EntityManager
{
    // Contador interno para generar IDs únicos.
    private int _nextId = 0;

    // Crea una nueva entidad y devuelve su ID.
    public Entity Create()
    {
        return new Entity(_nextId++);
    }
}
