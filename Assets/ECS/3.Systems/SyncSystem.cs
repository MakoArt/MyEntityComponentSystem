using System.Collections.Generic;
using UnityEngine;

// Sistema que actualiza los GameObjects según los componentes ECS.
public class SyncSystem
{
    private readonly World _world;                       // Mundo ECS.
    private readonly Dictionary<int, GameObject> _views; // Vistas 3D.

    // Constructor que recibe el mundo y las vistas.
    public SyncSystem(World world, Dictionary<int, GameObject> views)
    {
        _world = world;
        _views = views;
    }

    // Actualiza todos los GameObjects.
    public void Update()
    {
        // Recorremos todas las entidades con Transform.
        foreach (var kvp in _world.Transforms)
        {
            int id = kvp.Key;

            // Si no hay GameObject asociado, saltamos.
            if (!_views.TryGetValue(id, out var go) || go == null)
                continue;

            // Obtenemos el Transform ECS.
            var t = kvp.Value;

            // Aplicamos posición y rotación al GameObject.
            go.transform.position = t.Position;
            go.transform.rotation = t.Rotation;
        }
    }
}
