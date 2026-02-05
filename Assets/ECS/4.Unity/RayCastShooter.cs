using UnityEngine;

public class RaycastShooter : MonoBehaviour
{
    public float distance = 100f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, distance))
            {
                // IMPORTANTE: buscar en el padre también
                ECSObjectCollision col = hit.collider.GetComponentInParent<ECSObjectCollision>();

                if (col != null)
                {
                    col.OnRaycastHit();
                }
            }
        }
    }
}
