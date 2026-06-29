using System.Collections;
using TMPro;
using UnityEngine;

public class ScorePopUp : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    Vector3 initialPosition;

    private void Start()
    {
        initialPosition = scoreText.transform.position;
        gameObject.SetActive(false);
    }

    public void ShowPopUp(char op,float score, Vector3 position)
    {
        scoreText.text =op + score.ToString();
        //Debug.Log("scoretext: " + scoreText.transform.position);
        gameObject.transform.position = position;
        gameObject.SetActive(true);
        StartCoroutine(PopUpEffect(position));
    }

    IEnumerator PopUpEffect(Vector3 position)
    {
        float duration = 0.5f;
        float elapsed = 0f;

        Vector3 startPos = position;
        Vector3 endPos = position + new Vector3(0, 10, position.z);
        //Debug.Log("scoretext: " + endPos);


        Vector3 startScale = Vector3.zero; //* 0.5f;
        Vector3 endsScale = Vector3.one;

        Color startColor = scoreText.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < duration) {
            float t = elapsed / duration;
            scoreText.transform.position = Vector3.Lerp(startPos, endPos, t + - 0.5f);
            scoreText.transform.localScale = Vector3.Lerp(endsScale, startScale, t - 0.5f);
            //scoreText.color = Color.Lerp(startColor, endColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        scoreText.transform.position = startPos;
        scoreText.transform.localScale = Vector3.one;
        //scoreText.color = startColor;
        gameObject.SetActive(false);
    }
}
