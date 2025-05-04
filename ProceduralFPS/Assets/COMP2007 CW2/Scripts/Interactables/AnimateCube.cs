using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimateCube : Interactable
{

    Animator animator;
    private string startPrompt;
    private bool animating;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        startPrompt = promptMessage;
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Default"))
        {
            promptMessage = startPrompt;
        }
        else
        {
            promptMessage = "Stop";
        }
    }

    protected override void Interact()
    {
        if (animating)
        {
            animating = false;
            animator.Play("Default");
        }
        else
        {
            animating = true;
            animator.Play("Spin");
        }
        
    }
}
