using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private Transform camTransform;

    void LateUpdate()
    {
        if (camTransform == null) return;

        // Calculate direction away from camera instead of toward it
        Vector3 directionAwayFromCam = transform.position - camTransform.position;
        directionAwayFromCam.y = 0f;

        if (directionAwayFromCam != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(directionAwayFromCam);
        }
    }
}