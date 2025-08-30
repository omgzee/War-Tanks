using UnityEngine;

public class TankCameraFollow : MonoBehaviour
{
    public Transform tank;                     // This will be set from GameManager
    public Vector3 offset = new Vector3(0, 6, -10);
    public float smoothSpeed = 5f;

    public void SetTarget(Transform target)
    {
        tank = target;
        // Optionally snap camera to target instantly
        transform.position = tank.position + tank.rotation * offset;
        transform.LookAt(tank.position + Vector3.up * 5f);
    }

    void LateUpdate()
    {
        if (tank == null) return;

        Vector3 desiredPosition = tank.position + tank.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        transform.LookAt(tank.position + Vector3.up * 5f);
    }
}
