using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct EntityObj
{
    public string typeName;      // Nombre que tú asignas en el inspector
    public GameObject prefab;    // Prefab que se instanciará

    public float minSpeed;       // Velocidad mínima aleatoria
    public float maxSpeed;       // Velocidad máxima aleatoria

    public float minRot;         // Rotación mínima aleatoria
    public float maxRot;         // Rotación máxima aleatoria
}

[System.Serializable]
public struct RemovedEntityInfo
{
    public int id;               // ID generado por el ECS
    public string name;          // Nombre asignado en EntityObj
}

public class ECSController : MonoBehaviour
{
    public static ECSController Instance;   // Singleton para acceder desde cualquier script

    public List<EntityObj> entities;        // Lista de tipos de entidades disponibles
    public int totalEntities = 20;          // Número total de entidades a generar

    public List<RemovedEntityInfo> removedEntities = new List<RemovedEntityInfo>(); // Lista de eliminados

    private World world;                    // Mundo ECS
    private MovementSystem movementSystem;  // Sistema de movimiento
    private SyncSystem syncSystem;          // Sistema de sincronización ECS → Unity
    private Dictionary<int, GameObject> views; // Diccionario entidad → GameObject

    void Awake()
    {
        Instance = this;                    // Guardamos referencia global

        world = new World();                // Creamos el mundo ECS
        views = new Dictionary<int, GameObject>(); // Inicializamos diccionario

        movementSystem = new MovementSystem(world); // Sistema de movimiento
        syncSystem = new SyncSystem(world, views);  // Sistema de sincronización
    }

    void Start()
    {
        // Bucle que genera todas las entidades
        for (int i = 0; i < totalEntities; i++)
        {
            int index = Random.Range(0, entities.Count); // Elegimos un tipo aleatorio
            EntityObj data = entities[index];             // Obtenemos ese tipo

            string typeName = data.typeName;              // Guardamos el nombre del tipo

            // Posición aleatoria en el mapa
            Vector3 pos = new Vector3(
                Random.Range(-10f, 10f),
                0,
                Random.Range(-10f, 10f)
            );

            // Instanciamos el prefab
            GameObject go = Instantiate(data.prefab, pos, Quaternion.identity);

            // Creamos una entidad ECS
            var entity = world.Entities.Create();
            int id = entity.Id;                           // ID único generado por ECS

            // Asignamos TransformComponent
            world.Transforms[id] = new TransformComponent
            {
                Position = pos,
                Rotation = Quaternion.identity
            };

            // Asignamos VelocityComponent con valores aleatorios
            world.Velocities[id] = new VelocityComponent
            {
                Linear = new Vector3(
                    Random.Range(data.minSpeed, data.maxSpeed),
                    0,
                    Random.Range(data.minSpeed, data.maxSpeed)
                ),
                Angular = new Vector3(
                    0,
                    Random.Range(data.minRot, data.maxRot),
                    0
                )
            };

            // Guardamos el GameObject asociado a esta entidad
            views[id] = go;

            // Añadimos el detector de colisiones integrado
            var col = go.AddComponent<ECSObjectCollision>();
            col.entityId = id;               // Pasamos ID ECS
            col.typeName = typeName;         // Pasamos nombre del tipo
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;           // Delta time del frame

        movementSystem.Update(dt);           // Actualiza posiciones ECS
        syncSystem.Update();                 // Copia ECS → Unity
    }

    // Método que se llama cuando una entidad es eliminada
    public void OnCollectibleHit(int entityId, string typeName, GameObject go)
    {
        // Guardamos ID + nombre en la lista
        removedEntities.Add(new RemovedEntityInfo
        {
            id = entityId,
            name = typeName
        });

        // Eliminamos componentes ECS
        world.Transforms.Remove(entityId);
        world.Velocities.Remove(entityId);

        // Eliminamos la vista
        views.Remove(entityId);

        // Destruimos el objeto visual
        Destroy(go);
    }
}

//
// ------------------------------------------------------------
//  SCRIPT DE COLISIÓN INTEGRADO
//  (Reemplaza completamente a CollectibleCollision.cs)
// ------------------------------------------------------------
//
public class ECSObjectCollision : MonoBehaviour
{
    public int entityId;      // ID ECS asignado
    public string typeName;   // Nombre del tipo asignado

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))     // Solo reaccionamos al Player
        {
            ECSController.Instance.OnCollectibleHit(entityId, typeName, gameObject);
        }
    }

    public void OnRaycastHit()
    {
        ECSController.Instance.OnCollectibleHit(entityId, typeName, gameObject);
    }
}
