using UnityEngine;

public class LavaFollowPlayer : MonoBehaviour
{
    [SerializeField] Transform player;

    private void Start()
    {
        //transform.position = Vector3.zero;
    }

    private void Update()
    {
        float xPos = (transform.position.x  + player.position.x) / 2;

        transform.position = new Vector3(xPos, -9, 0);
    }
}
