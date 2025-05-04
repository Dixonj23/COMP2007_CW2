using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    //Add of remove an InteractionEvent component to this gameobject
    public bool useEvents;

    //message displayed when looking at interactable.
    [SerializeField]
    public string promptMessage;


    public void BaseInteract()
    {
        if (useEvents)
        {
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        }

        Interact();
    }

    protected virtual void Interact()
    {
        //codeless template function to be overwritten
    }
}
