using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector3 moveDir = Vector3.zero;
        if (keyboard.wKey.isPressed) moveDir += Vector3.forward;
        if (keyboard.sKey.isPressed) moveDir += Vector3.back;
        if (keyboard.aKey.isPressed) moveDir += Vector3.left;
        if (keyboard.dKey.isPressed) moveDir += Vector3.right;

        if (moveDir.sqrMagnitude > 1f)
            moveDir.Normalize();

        _controller.Move(moveDir * moveSpeed * Time.deltaTime);
    }
}
