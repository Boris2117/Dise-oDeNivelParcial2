using UnityEngine;
using UnityEngine.InputSystem;

public class Bob : MonoBehaviour
{
    public float smooth;
    public float swayAmount;

    // Update is called once per frame

  
    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = -mouseDelta.x * swayAmount;
        float mouseY = mouseDelta.y * swayAmount;

        Quaternion rotationX = Quaternion.AngleAxis(mouseY, Vector3.right);
        Quaternion rotationY = Quaternion.AngleAxis(-mouseX, Vector3.up);

        Quaternion targetRotation = rotationX * rotationY;

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smooth * Time.deltaTime);
    }
}
