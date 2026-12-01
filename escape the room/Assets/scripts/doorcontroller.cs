

using UnityEngine;


public class DoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float speed = 3f;


    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;


    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            isOpen = !isOpen;
        }


        Quaternion targetRotation = isOpen
            ? openRotation
            : closedRotation;


        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * speed
        );
    }
}

