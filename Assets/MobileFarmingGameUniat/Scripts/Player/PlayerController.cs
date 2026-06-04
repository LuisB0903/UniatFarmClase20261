using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] private MobileJoyStick joyStick;
    [SerializeField] private PlayerAnimator playerAnimator;
    private CharacterController characterController;
    [Header("Parameters")]
    [SerializeField] private float moveSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        manageMovement();
    }

    private void manageMovement()
    {
        Vector3 moveVector = joyStick.GetMoveVector() * moveSpeed * Time.deltaTime / Screen.width;

        moveVector.z  = moveVector.y;
        moveVector.y = 0;

        characterController.Move(moveVector);

        playerAnimator.ManageAnimation(moveVector);
    }
}
