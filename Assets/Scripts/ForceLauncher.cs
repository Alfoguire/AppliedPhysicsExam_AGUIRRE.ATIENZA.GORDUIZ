using UnityEngine;

public class ForceLauncher : MonoBehaviour
{
    public Rigidbody ballRigidbody;
    public float pushStrength = 1000f;
    public Camera mainCam;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ApplyExplosiveForce();
        }
    }

    void ApplyExplosiveForce()
    {
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        int layerMask = ~(1 << LayerMask.NameToLayer("IgnoreClick"));

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            Vector3 direction = ballRigidbody.position - hit.point;
            direction.y = 0;
            ballRigidbody.AddForce(direction.normalized * pushStrength);

            Debug.Log("Force applied from: " + hit.point);
        }
    }
}