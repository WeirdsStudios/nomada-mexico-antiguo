using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private CharacterController controller;
    private InputAction move;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        move = InputSystem.actions.FindAction("Player/Move", true);
    }

    private void Update()
    {
        Vector2 input = move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        controller.SimpleMove(direction * speed);

        if (direction != Vector3.zero)
            transform.forward = direction;
    }
}