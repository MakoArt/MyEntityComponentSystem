using UnityEngine;
using System.Collections.Generic;

public class MovementSystem
{
    private readonly World _world; // Referencia al mundo ECS

    public MovementSystem(World world)
    {
        _world = world;
    }

    public void Update(float dt)
    {
        // 🔥 Copiamos las claves del diccionario para evitar modificarlo mientras lo recorremos
        List<int> ids = new List<int>(_world.Transforms.Keys);

        // Recorremos SOLO la lista de IDs, no el diccionario
        foreach (int id in ids)
        {
            // Si la entidad no tiene velocidad, la saltamos
            if (!_world.Velocities.TryGetValue(id, out var vel))
                continue;

            // Obtenemos el TransformComponent actual
            var t = _world.Transforms[id];

            // Aplicamos movimiento lineal
            t.Position += vel.Linear * dt;

            // Aplicamos rotación angular
            t.Rotation *= Quaternion.Euler(vel.Angular * dt);

            // Guardamos el TransformComponent actualizado
            _world.Transforms[id] = t;
        }
    }
}
