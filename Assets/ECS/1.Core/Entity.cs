// Una entidad es solo un identificador único.
public readonly struct Entity
{
    // ID numérico de la entidad.
    public readonly int Id;

    // Constructor que asigna el ID.
    public Entity(int id)
    {
        Id = id;
    }
}
