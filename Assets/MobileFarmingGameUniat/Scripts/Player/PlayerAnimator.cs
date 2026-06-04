using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerAnimator : MonoBehaviour
{

    [Header("Elementos")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform renderTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ManageAnimation(Vector3 moveVector)
    {
        if (moveVector.magnitude > 0)
        {
            animator.Play("Run");
            renderTransform.forward = moveVector.normalized;
        }else {
            animator.Play("Happy Idle");
        }
    }
}
