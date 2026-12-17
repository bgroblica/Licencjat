using UnityEngine;
using UnityEngine.InputSystem;
using static GameStateManager;

public class Interactor : MonoBehaviour
{
    [SerializeField] private float castDistance = 5f;
    [SerializeField] private Vector3 rayCastOffset = new Vector3(0, 1f, 0);

    private InputAction interactInput;

    public bool CanInteract
    {
        get
        {
            var manager = GameStateManager.Instance;

            return manager != null && (manager.CurrentState == GameState.Playing || manager.CurrentState == GameState.Tutorial);
        }
    }
    private void Start()
    {
        interactInput = InputSystem.actions.FindAction("Interact");
    }

    private void Update()
    {
        if (!CanInteract)
            return;

        if (interactInput == null)
            return;

        if (!interactInput.WasPressedThisFrame())
            return;

        if (DoInteractionTest(out IInteractable interactable))
        {
            if (interactable.CanInteract())
            {
                interactable.Interact(this);
            }
        }
    }
    private bool DoInteractionTest(out IInteractable interactable)
    {
        interactable = null;
    
        Ray ray = new Ray(transform.position + rayCastOffset, transform.forward);
    
        Debug.DrawRay(ray.origin, ray.direction * castDistance, Color.red);
    
        if (Physics.Raycast(ray, out RaycastHit hitinfo, castDistance))
        {
            //Debug.Log("Raycast hit: " + hitinfo.collider.name);
    
            interactable = hitinfo.collider.GetComponent<IInteractable>();
    
            if (interactable != null)
            {
                //Debug.Log("Found an interactable object: " + hitinfo.collider.name);
                return true;
            }
    
            //Debug.Log("Object is NOT interactable!");
        }
        else
        {
            //Debug.Log("Raycast didn't hit anything!");
        }
    
        return false;
    }
}
