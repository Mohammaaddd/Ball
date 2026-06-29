using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100;
    [SerializeField] public Slider healthSlider;
     
    private void Update()
    {
        health -= Time.deltaTime * 15;
        health = Mathf.Clamp(health, 0, 100);
        //Debug.Log(health + "health");
        healthSlider.value = health;
        //Death();
    }

    public void Death()
    {
        if(health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
