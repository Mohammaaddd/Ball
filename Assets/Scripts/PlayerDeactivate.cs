using Unity.VisualScripting;
using UnityEngine;

public class PlayerDeactivate : MonoBehaviour
{
 PlayerMovement playerMovement;

    private void Awake()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
    }
    
    void OnPointerEnter()
    {
        if (!playerMovement.isAimimg)
        {
            playerMovement.enabled = false;
        }
    }

    void OnPointerExit()
    {
        playerMovement.enabled = true;
    }
}
