using UnityEngine;

public class FlashlightAim : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (Vector2)(mouseWorld - transform.position);

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.up = direction;
        }
    }
}