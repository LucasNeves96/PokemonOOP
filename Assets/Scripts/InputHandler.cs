using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            mousePos.z = 10f; // Set Z distance for 3D to 2D conversion
            Vector3 worldMousePos = mainCamera.ScreenToWorldPoint(mousePos);
            RaycastHit2D hit = Physics2D.Raycast(worldMousePos, Vector2.zero);
            if (hit.collider != null)
            {
                Card card = hit.collider.GetComponent<Card>();
                if (card != null)
                {
                    card.OnPointerClick(null); // Pass null since we're not using event data here
                }
            }
        }
    }


}
