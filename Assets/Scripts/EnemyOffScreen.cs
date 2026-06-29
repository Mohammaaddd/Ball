using UnityEngine;

public class EnemyOffScreen : MonoBehaviour
{
    [SerializeField] float offScreenMaxTimer = 5.0f;

    float offScreenTimer = 0f;

    Camera mainCamera;

    private void OnEnable()
    {
        mainCamera = Camera.main;
        offScreenTimer = 0f;
    }

    private void Update()
    {
        if (IsOffScrenn())
        {
            offScreenTimer += Time.deltaTime;
            if (offScreenTimer >= offScreenMaxTimer)
            {
                gameObject.SetActive(false);
            }
        }
        else
        {
            offScreenTimer = 0;
        }
    }

    bool IsOffScrenn()
    {
        float margin = 0.5f;
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);
        return viewPos.x < -margin || viewPos.x > 1 + margin || viewPos.y < -margin || viewPos.y > 1 + margin;
    }
}
