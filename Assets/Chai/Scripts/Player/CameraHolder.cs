using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform CameraPosition;

    private void Update()
    {
        if (CameraPosition == null) return;
        transform.position = CameraPosition.position;
    }
}
