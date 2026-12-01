using UnityEngine;

public class GlobeTilt : MonoBehaviour
{
    [SerializeField] private float keySpeed = 60f;     
    [SerializeField] private float dragSpeed = 0.3f;   
    [SerializeField] private float maxTilt = 90f;

    private float tilt;
    private Vector3 lastMouse;
    private bool dragging;

    void Update()
    {
        if (Input.GetKey(KeyCode.I)) tilt += keySpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.K)) tilt -= keySpeed * Time.deltaTime;

        if (Input.GetMouseButtonDown(2)) { dragging = true; lastMouse = Input.mousePosition; }
        if (Input.GetMouseButtonUp(2)) dragging = false;
        if (dragging)
        {
            tilt += (Input.mousePosition.y - lastMouse.y) * dragSpeed;
            lastMouse = Input.mousePosition;
        }

        tilt = Mathf.Clamp(tilt, -maxTilt, maxTilt);
        transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
    }
}