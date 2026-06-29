using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] GameObject target;
    PlayerMovement playerMovement;
    [SerializeField] float smoothZoomSpeed = 0.25f;
    //[SerializeField] float smoothSpeed = 0.1f;

    //[SerializeField] float minZOffset = 10f;
    //[SerializeField] float maxZOffset = 18f;
    [SerializeField] float maxSpeed = 8f;

    float defaultZoom = 9f;
    //float zoomSpeed = 0.2f;
    float zoomVel;

    float yMin = 2f;

    //Vector3 offset = new Vector3 (0, 0, -10);
    //Vector2 velocity = Vector3.zero;
    //float velocityf = 0f;
    Rigidbody2D targetrb;

    public static CameraFollow instance;

    //post peocessing
    public float fadeDuration = 1f;
    public Color vignetteColor = Color.black;
    public float targetIntensity = 0.3f;
    [SerializeField] Volume volume;

    private Vignette vignette;
    private Coroutine fadeCoroutine;
    private bool isHolding = false;
    private bool isFading = false;





    private void Awake()
    {

        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        targetrb = target.GetComponent<Rigidbody2D>();
        playerMovement = target.GetComponent <PlayerMovement>();
        volume.profile.TryGet(out vignette);
         
        vignette.intensity.value = 0f;
        vignette.color.value = vignetteColor;
        vignette.active = true;
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isHolding && playerMovement.canJump)
        {
            isHolding = true;
            StartFade(targetIntensity);
        }

        if (Input.GetMouseButtonUp(0) && isHolding)
        {
            isHolding = false;
            StartFade(0f);
        }
    }

    void LateUpdate()
    {
        //float speed = targetrb.linearVelocity.magnitude;
        //speed = Mathf.Clamp(speed, 0 , maxSpeed);

        //float zOffset = Mathf.Lerp(minZOffset, maxZOffset, speed / maxSpeed);

        //float desiredZoom = defaultZoom + Vector3.Distance(transform.position, target.transform.position);
        //if (desiredZoom > 18)
        //{
        //    desiredZoom = 18;
        //}

        //Vector3 targetPos = new Vector3 (target.transform.position.x, target.transform.position.y ,/*zOffset*/ -desiredZoom);
        //transform.position = new Vector3(transform.position.x, transform.position.y, -1);
        //transform.position = Vector3.SmoothDamp(transform.position, target.transform.position, ref velocity, smoothTime);
        //Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize, desiredZoom, ref zoomVel, zoomSpeed);
        //transform.position = new Vector3(transform.position.x, transform.position.y, -5);

        transform.position = new Vector3(target.transform.position.x, target.transform.position.y, -5);

        //transform.position = Vector2.SmoothDamp(transform.position, target.transform.position, ref velocity, smoothSpeed);

        //float desiredZoom = defaultZoom + Vector2.Distance(transform.position, target.transform.position);
        //if (desiredZoom > 18)
        //{
        //    desiredZoom = 18;
        //}
        //Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize, desiredZoom, ref zoomVel, smoothZoomSpeed);

        float speed = targetrb.linearVelocity.magnitude;
        float desiredZoom = defaultZoom + (speed / maxSpeed);
        desiredZoom = Mathf.Clamp(desiredZoom, defaultZoom, 18);
        Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize, desiredZoom, ref zoomVel, smoothZoomSpeed);

        if(transform.position.y < yMin)
            transform.position = new Vector3(transform.position.x, yMin, transform.position.z);

    }

    //public void ActivatePostPro()
    //{
    //    if (vignette != null)
    //    {
    //        vignette.active = true;
    //        vignette.intensity.value = Mathf.Lerp(0f, 0.3f, vignetteSmoothness);
    //        //Mathf.SmoothDamp(0f, 0.3f, ref vignetteVel, vignetteSmoothness);
    //        vignette.smoothness.value = 0.6f;
    //        vignette.color.value = Color.black;
    //    }
    //}

    //public void DeactivateSlowMo()
    //{
    //    if (vignette != null)
    //    {
    //        vignette.intensity.value = 0f;
    //        vignette.active = false;
    //        //vignette.color.value = new Color(11, 195, 244);
    //    }
    //}

    void StartFade(float target)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeTo(target));
    }

    IEnumerator FadeTo(float target)
    {
        isFading = true;

        float start = vignette.intensity.value;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            float t = timer / fadeDuration;
            vignette.intensity.value = Mathf.Lerp(start, target, t);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        vignette.intensity.value = target;
        isFading = false;
    }
}



