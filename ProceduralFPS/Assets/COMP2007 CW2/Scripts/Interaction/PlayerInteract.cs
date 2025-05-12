using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public Transform cam;

    private float interactCooldown = 0.5f; // half a second cooldown
    private float lastInteractTime = -Mathf.Infinity;

    [Header("Keybinds")]
    public KeyCode interactKey = KeyCode.X;

    [SerializeField]
    private float distance = 3f;
    [SerializeField]
    private LayerMask mask;
    private PlayerUI playerUI;

    public GameObject inventoryManager;
    private PlayerInventory playerInventory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerUI = GetComponent < PlayerUI>();

        playerInventory = inventoryManager.GetComponent<PlayerInventory>();
    }

    // Update is called once per frame
    void Update()
    {
       playerUI.UpdateText(string.Empty);
       Ray ray = new Ray(cam.transform.position, cam.transform.forward);
       Debug.DrawLine(ray.origin, ray.direction * distance);
       RaycastHit hitInfo; //stores collision info
       if (Physics.Raycast(ray, out hitInfo, distance, mask))
       {
           if (hitInfo.collider.GetComponent<Interactable>() != null)
           {
               Interactable interactable = hitInfo.collider.gameObject.GetComponent<Interactable>();
               playerUI.UpdateText(interactable.promptMessage);

                if (Input.GetKey(interactKey) && Time.time >= lastInteractTime + interactCooldown)
                {

                    if ((playerInventory.equippedLeftItem != null && playerInventory.equippedLeftItem.name == "Left Hand") || 
                        (playerInventory.equippedRightItem != null && playerInventory.equippedRightItem.name == "Right Hand"))
                    {

                        interactable.BaseInteract();
                        lastInteractTime = Time.time;
                    }
                    
                    else if (playerInventory.equippedLeftItem == null && playerInventory.equippedRightItem == null)
                    {
                        interactable.BaseInteract();
                        lastInteractTime = Time.time;
                    }
                    
                    
                }
            }
       }

    }
}
