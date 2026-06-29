using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] float duration = 0.5f;
    [SerializeField] float shakeMagnititude = 0.5f;

    Vector3 initialPos;

    private void Start()
    {
        initialPos = transform.position;
    }

    public void PLayShake()
    {
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            transform.position = transform.position + (Vector3)Random.insideUnitCircle * shakeMagnititude;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = initialPos;
    }
}
