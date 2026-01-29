using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public Vector3 Offset;

    private Vector3 _velocity = Vector3.zero;

    void Update()
    {
        if(Target != null)
        {
            Vector3 targetPosition = Target.position + Offset;
            transform.position = targetPosition;
        }
    }
}
