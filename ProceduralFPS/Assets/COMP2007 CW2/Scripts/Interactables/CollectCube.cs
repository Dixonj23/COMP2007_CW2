using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CollectCube : Interactable
{
    public GameObject particle;


    protected override void Interact()
    {
        particle.SetActive(true);
        Instantiate(particle, transform.position, Quaternion.Euler(-90, 0, 0));
        Destroy(gameObject);
    }
}
