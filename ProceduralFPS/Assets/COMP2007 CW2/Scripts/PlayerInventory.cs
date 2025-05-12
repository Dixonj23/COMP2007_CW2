using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public class PlayerInventory : MonoBehaviour
{
    public List<GameObject> leftHandItems = new List<GameObject>();
    public List<GameObject> rightHandItems = new List<GameObject>();

    private int leftHandIndex = 0;
    private int rightHandIndex = 0;

    public Transform leftHandSocket;  // where items get attached
    public Transform rightHandSocket;

    public GameObject equippedLeftItem;
    public GameObject equippedRightItem;

    public DualSwinging DualSwinging;

    // Lists to hold references to instantiated left and right hand items
    private List<GameObject> instantiatedLeftItems = new List<GameObject>();
    private List<GameObject> instantiatedRightItems = new List<GameObject>();

    void Start()
    {
        // Equip each item on start (for initialization purposes)
        EquipAllItems();
    }

    void Update()
    {
        HandleLeftHandInput();
        HandleRightHandInput();
    }


    void HandleLeftHandInput()
    {
        if (Input.GetKeyDown(KeyCode.Q)) // scroll left hand down
        {
            leftHandIndex = (leftHandIndex - 1 + leftHandItems.Count) % leftHandItems.Count;
            EquipLeftItem();
        }
        if (Input.GetKeyDown(KeyCode.Z)) // scroll left hand up
        {
            leftHandIndex = (leftHandIndex + 1) % leftHandItems.Count;
            EquipLeftItem();
        }
    }

    void HandleRightHandInput()
    {
        if (Input.GetKeyDown(KeyCode.E)) // scroll right hand down
        {
            rightHandIndex = (rightHandIndex - 1 + rightHandItems.Count) % rightHandItems.Count;
            EquipRightItem();
        }
        if (Input.GetKeyDown(KeyCode.C)) // scroll right hand up
        {
            rightHandIndex = (rightHandIndex + 1) % rightHandItems.Count;
            EquipRightItem();
        }
    }

    void EquipAllItems()
    {
        // Loop through left-hand items and instantiate them
        for (int i = 0; i < leftHandItems.Count; i++)
        {
            if (instantiatedLeftItems.Count <= i)
            {
                GameObject item = leftHandItems[i];

                // Instantiate the item and set it up at the left hand socket
                GameObject itemClone = Instantiate(item, leftHandSocket.position, leftHandSocket.rotation, leftHandSocket);
                itemClone.name = item.name;  // Name it after the prefab

                // Optionally, set it to inactive immediately
                itemClone.SetActive(false);

                // Store the instantiated item in the left-hand list
                instantiatedLeftItems.Add(itemClone);
            }
        }

        // Loop through right-hand items and instantiate them
        for (int i = 0; i < rightHandItems.Count; i++)
        {
            if (instantiatedRightItems.Count <= i)
            {
                GameObject item = rightHandItems[i];

                // Instantiate the item and set it up at the right hand socket
                GameObject itemClone = Instantiate(item, rightHandSocket.position, rightHandSocket.rotation, rightHandSocket);
                itemClone.name = item.name;  // Name it after the prefab

                // Optionally, set it to inactive immediately
                itemClone.SetActive(false);

                // Store the instantiated item in the right-hand list
                instantiatedRightItems.Add(itemClone);
            }
        }
    }

    void EquipLeftItem()
    {
        // Deactivate all items first to reset (for left hand)
        for (int i = 0; i < leftHandSocket.childCount; i++)
        {
            leftHandSocket.GetChild(i).gameObject.SetActive(false);
        }

        // Check if there are any instantiated left-hand items
        if (instantiatedLeftItems.Count > 0)
        {
            // Get the left-hand item we want to equip (using leftHandIndex or another selection)
            GameObject itemToEquip = instantiatedLeftItems[leftHandIndex];

            // Activate the item and set it in the appropriate position
            itemToEquip.SetActive(true);
            equippedLeftItem = itemToEquip;

            // Position the item correctly in the hand (optional)
            itemToEquip.transform.SetParent(leftHandSocket);

            // After setting the item’s parent
            Transform grip = itemToEquip.transform.Find("Grip");

            if (grip != null)
            {
                itemToEquip.transform.position = leftHandSocket.position;
                itemToEquip.transform.rotation = leftHandSocket.rotation;

                // Offset by the local position/rotation of the grip
                itemToEquip.transform.position -= (grip.position - itemToEquip.transform.position);
                itemToEquip.transform.rotation = grip.rotation;
            }
            else
            {
                // fallback: just snap to zero
                itemToEquip.transform.localPosition = Vector3.zero;
                itemToEquip.transform.localRotation = Quaternion.identity;
            }


            if (itemToEquip.name == "Grapple Gun L")
            {
                DualSwinging.isLeftGrappleGunEquipped = true;
            }
            else
            {
                DualSwinging.isLeftGrappleGunEquipped = false;
            }

            // Handle specific components like LineRenderer (if applicable)
            LineRenderer lr = itemToEquip.GetComponent<LineRenderer>();
            if (lr != null)
            {
                if (DualSwinging == null)
                {
                    DualSwinging = gameObject.AddComponent<DualSwinging>();
                }

                // Ensure the lineRenderers list has enough slots
                while (DualSwinging.lineRenderers.Count < 2)
                {
                    DualSwinging.lineRenderers.Add(null);
                }

                // Assign the LineRenderer to the left hand slot
                DualSwinging.lineRenderers[0] = lr;
            }

            // Get all children (including nested ones) of itemToEquip
            Transform[] children = itemToEquip.GetComponentsInChildren<Transform>();

            // Loop through each child and check if it is named "gunTip"
            foreach (Transform child in children)
            {
                if (child.name == "Gun Tip L")
                {
                    Transform gunTip = child;
                    if (DualSwinging == null)
                    {
                        DualSwinging = gameObject.AddComponent<DualSwinging>();
                    }

                    // Ensure the lineRenderers list has enough slots
                    while (DualSwinging.gunTips.Count < 2)
                    {
                        DualSwinging.gunTips.Add(null);
                    }

                    // Assign the LineRenderer to the right hand slot
                    DualSwinging.gunTips[0] = gunTip;
                }
            }
        }
    }


    void EquipRightItem()
    {
        // Deactivate all items first to reset (for right hand)
        for (int i = 0; i < rightHandSocket.childCount; i++)
        {
            rightHandSocket.GetChild(i).gameObject.SetActive(false);
        }

        // Check if there are any instantiated right-hand items
        if (instantiatedRightItems.Count > 0)
        {
            // Get the right-hand item we want to equip (using rightHandIndex or another selection)
            GameObject itemToEquip = instantiatedRightItems[rightHandIndex];

            // Activate the item and set it in the appropriate position
            itemToEquip.SetActive(true);
            equippedRightItem = itemToEquip;

            // Position the item correctly in the hand (optional)
            itemToEquip.transform.SetParent(rightHandSocket);
            // After setting the item’s parent
            Transform grip = itemToEquip.transform.Find("Grip");

            if (grip != null)
            {
                itemToEquip.transform.position = rightHandSocket.position;
                itemToEquip.transform.rotation = rightHandSocket.rotation;

                // Offset by the local position/rotation of the grip
                itemToEquip.transform.position -= (grip.position - itemToEquip.transform.position);
                itemToEquip.transform.rotation = grip.rotation;
            }
            else
            {
                // fallback: just snap to zero
                itemToEquip.transform.localPosition = Vector3.zero;
                itemToEquip.transform.localRotation = Quaternion.identity;
            }


            if (itemToEquip.name == "Grapple Gun R")
            {
                DualSwinging.isRightGrappleGunEquipped = true;
            }
            else
            {
                DualSwinging.isRightGrappleGunEquipped = false;
            }

            // Handle specific components like LineRenderer (if applicable)
            LineRenderer lr = itemToEquip.GetComponent<LineRenderer>();
            if (lr != null)
            {
                if (DualSwinging == null)
                {
                    DualSwinging = gameObject.AddComponent<DualSwinging>();
                }

                // Ensure the lineRenderers list has enough slots
                while (DualSwinging.lineRenderers.Count < 2)
                {
                    DualSwinging.lineRenderers.Add(null);
                }

                // Assign the LineRenderer to the right hand slot
                DualSwinging.lineRenderers[1] = lr;
            }

            // Get all children (including nested ones) of itemToEquip
            Transform[] children = itemToEquip.GetComponentsInChildren<Transform>();

            // Loop through each child and check if it is named "gunTip"
            foreach (Transform child in children)
            {
                if (child.name == "Gun Tip R")
                {
                    Transform gunTip = child;
                    if (DualSwinging == null)
                    {
                        DualSwinging = gameObject.AddComponent<DualSwinging>();
                    }

                    // Ensure the lineRenderers list has enough slots
                    while (DualSwinging.gunTips.Count < 2)
                    {
                        DualSwinging.gunTips.Add(null);
                    }

                    // Assign the guntip to the right hand slot
                    DualSwinging.gunTips[1] = gunTip;
                }
            }
        }
    }



}
