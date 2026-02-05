using System.Collections.Generic;

// El mundo contiene todos los componentes y el EntityManager.
public class World
{
    // Gestor de entidades.
    public EntityManager Entities { get; } = new EntityManager();

    // Diccionarios donde cada componente se almacena por ID de entidad.
    public Dictionary<int, TransformComponent> Transforms { get; } = new();
    public Dictionary<int, VelocityComponent> Velocities { get; } = new();
    public Dictionary<int, HealthComponent> Healths { get; } = new();
}
