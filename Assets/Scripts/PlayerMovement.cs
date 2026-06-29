using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float smoothScaleTime = 0.1f;
    [SerializeField] float scaleTime = 0.05f;

    float velocity;
    Rigidbody2D rb;
    LineRenderer lineRenderer;
    Vector2 forceVector;
    float forcePower;
    float forcePowerTouch;
    PlayerHealth playerHealth;

    //scale
    Vector3 squashScale, defaultScale;
    Vector3 squashVelocity;
    Vector3 accelScale;

    //slider
    Vector3 sliderScaleVelocity;
    Vector3 sliderShrinkVelocity;

    //accelScale
    Vector3 scale;
    [SerializeField] float scaleTimeSmooth = 0.1f;
    [SerializeField] float speedForMaxScale = 10.0f;
    [SerializeField] float scaleMultiplier = 1.5f;

    public bool hasMoved = false;
    

    // score
    float scoreMultiplier = 1.0f;
    float scoreTimer = 1.0f;
    //float amountToIncrease;
    [SerializeField] ScorePopUp scorePopUp;

    

    CameraShake cameraShake;


    public bool canJump;
    public bool isAimimg;

    private void Awake()
    {
        cameraShake = FindAnyObjectByType<CameraShake>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        //scorePopUp = FindAnyObjectByType<ScorePopUp>();

        lineRenderer.enabled = false;
        squashScale = new Vector3(0.8f, 0.6f, 1.0f);
        defaultScale = transform.localScale;
        accelScale = new Vector3(0.9f, 1.25f, 1.0f);
        canJump = true;
        isAimimg = false;
        scoreMultiplier = 1.0f;
        AudioManager.instance.music.pitch = 1.0f;
        Time.timeScale = 1.0f;

       
    }


    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float angle2 = Mathf.Atan2(rb.linearVelocity.y, 10) * Mathf.Rad2Deg;
        if (rb.linearVelocity.x > 0)
            transform.rotation = Quaternion.AngleAxis(angle2 - 90, Vector3.forward);
        else
            transform.rotation = Quaternion.AngleAxis((angle2 - 90) * -1, Vector3.forward);
        //if (Input.touchCount > 0)
        //{
            //Touch touch = Input.GetTouch(0);
            //Vector2 touchPos = Camera.main.ScreenToWorldPoint(touch.position);
            //float angle3 = Mathf.Atan2(rb.linearVelocity.y, 10) * Mathf.Rad2Deg;
            //if (rb.linearVelocity.x > 0)
            //    transform.rotation = Quaternion.AngleAxis(angle3 - 90, Vector3.forward);
            //else
            //    transform.rotation = Quaternion.AngleAxis((angle3 - 90) * -1, Vector3.forward);

            //    forcePowerTouch = Vector2.Distance(touch.position, transform.position);
        //}

        forcePower = Vector2.Distance(mousePos, transform.position);
        if (Input.GetMouseButton(0) && canJump)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, mousePos);
            Time.timeScale = Mathf.SmoothDamp(Time.timeScale, scaleTime, ref velocity, smoothScaleTime);
            //AudioManager.instance.music.pitch = Mathf.SmoothDamp(AudioManager.instance.music.pitch, 0.6f, ref velocity, smoothScaleTime);
            rb.gravityScale = 0f;
            //rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, 0.1f);
            rb.linearVelocity = Vector2.zero;
            transform.localScale = Vector3.SmoothDamp(transform.localScale, squashScale, ref squashVelocity, 0.2f);
            Vector2 mousePos2 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos2 = mousePos2 - (Vector2)transform.position;
            float angle = Mathf.Atan2(mousePos2.y, mousePos2.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward);
            isAimimg = true;
        }
        
        if (Input.GetMouseButtonUp(0) && canJump)
        {
            //AudioManager.instance.music.pitch = Mathf.SmoothDamp(AudioManager.instance.music.pitch,1f, ref velocity, 0.0001f);
            rb.gravityScale = 0f;
            transform.localScale = defaultScale;
            lineRenderer.enabled = false;
            Time.timeScale = 1f;
            forceVector = (Vector2)transform.position - mousePos;
            rb.gravityScale = 1f;
            rb.AddForce(forceVector.normalized * forcePower * -1 * 5, ForceMode2D.Impulse);
            canJump = false;
            hasMoved = true;
            isAimimg = false;


            //transform.localScale = Vector3.Lerp(transform.localScale, accelScale, rb.linearVelocity.magnitude);
            //transform.localScale = Vector3.SmoothDamp(transform.localScale, accelScale, ref scale, scaleTimeSmooth);
            //transform.localScale = Vector3.MoveTowards(transform.localScale, accelScale, scaleTimeSmooth);
            //Debug.Log("ForcePower: " + forcePower);
        }   
        float speed = rb.linearVelocity.magnitude;

        float t = Mathf.Clamp01(speed / speedForMaxScale);
        Vector3 targetScale = Vector3.Lerp(defaultScale, defaultScale * scaleMultiplier, t);
        if(t > 0.2)
            transform.localScale = Vector3.Lerp(transform.localScale, accelScale, Time.deltaTime * t);
        else
            transform.localScale = Vector3.Lerp(transform.localScale, defaultScale, Time.deltaTime * scaleMultiplier);

        if (scoreTimer <= 0)
        {
            scaleMultiplier = 1f;
        }
        else
        {
            scoreTimer -= Time.deltaTime;
        }
    }

    private void LateUpdate()
    {
        if(Input.GetMouseButton(0))
        {

        }
        else if (Input.GetMouseButtonUp(0))
        {
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Vector2 collisionVector = collision.contacts[0].normal;

            playerHealth.health += 20;

            StartCoroutine(SliderScale());

            rb.AddForce(collisionVector * forcePower, ForceMode2D.Impulse);

            canJump = true;

            scoreTimer = 1f;

            float amountToIncrease = 50 * scaleMultiplier;
            amountToIncrease = Mathf.Clamp(amountToIncrease, 50, 500);
            scorePopUp.scoreText.color = collision.gameObject.GetComponent<SpriteRenderer>().color;
            scorePopUp.ShowPopUp('+' ,(int)amountToIncrease, transform.position);
            //Debug.Log("player" + transform.position);
            //Debug.Log("Enemy: " + amountToIncrease);
            scaleMultiplier += 0.5f;

            GameManager.instance.score += (int)amountToIncrease;
            AudioManager.instance.PlayJumpSound();
            
        }

        if(collision.gameObject.CompareTag("Enemy03"))
        {
            //Vector2 RandomDirection = Random.insideUnitCircle.normalized;
            float x = Random.Range(-1, 1);
            float y = Random.Range(-1, 1);
            Vector2 RandomDirection = new Vector2(x, y).normalized;
            playerHealth.health += 20;

            StartCoroutine(SliderScale());

            rb.AddForce(RandomDirection * forcePower, ForceMode2D.Impulse);

            canJump = true;

            scoreTimer = 1f;

            float amountToIncrease = 75 * scaleMultiplier;
            amountToIncrease = Mathf.Clamp(amountToIncrease, 50, 500);
            scorePopUp.scoreText.color = collision.gameObject.GetComponent<SpriteRenderer>().color;
            scorePopUp.ShowPopUp('+', (int)amountToIncrease, transform.position);
            //Debug.Log("player" + transform.position);
            //Debug.Log("Enemy03: " + amountToIncrease);
            scaleMultiplier += 0.5f;


            AudioManager.instance.PlayJumpSound();
            GameManager.instance.score += (int)amountToIncrease;
            ShakeCamera();
        }

        if (collision.gameObject.CompareTag("Enemy02"))
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            playerHealth.health -= 60;

            StartCoroutine(SliderScale());

            rb.AddForce(randomDirection * forcePower, ForceMode2D.Impulse);

            canJump = true;

            float amountToDecrease = 100 * scaleMultiplier;
            scorePopUp.scoreText.color = collision.gameObject.GetComponent<SpriteRenderer>().color;
            scorePopUp.ShowPopUp('-', (int)amountToDecrease, transform.position);
            scaleMultiplier = 1;

            GameManager.instance.score -= (int)amountToDecrease;

        }

        if (collision.gameObject.CompareTag("Enemy04"))
        {
            Vector2 collisionVector = collision.contacts[0].normal;

            playerHealth.health += 40;

            StartCoroutine(SliderScale());

            rb.AddForce(collisionVector * forcePower, ForceMode2D.Impulse);

            canJump = true;

            scoreTimer = 1f;

            float amountToIncrease = 100 * scaleMultiplier;
            amountToIncrease = Mathf.Clamp(amountToIncrease, 50, 500);
            scorePopUp.scoreText.color = collision.gameObject.GetComponent<SpriteRenderer>().color;
            scorePopUp.ShowPopUp('+', (int)amountToIncrease, transform.position);
            //Debug.Log("player" + transform.position);
            //Debug.Log("Enemy04: " + amountToIncrease);

            scaleMultiplier += 0.5f;


            AudioManager.instance.PlayJumpSound();
            GameManager.instance.score += (int)amountToIncrease;
            
        }

        if (collision.gameObject.CompareTag("Lava"))
        {
            playerHealth.health = 0;
        }
    }


    IEnumerator SliderScale()
    {
        playerHealth.healthSlider.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        yield return new WaitForSeconds(0.2f);
        playerHealth.healthSlider.transform.localScale = defaultScale;
    }

    void ShakeCamera()
    {
        if (cameraShake != null) {
            cameraShake.PLayShake();
    
        }   
    }

    

}
