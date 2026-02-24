using TMPro;
using UnityEngine;

public class FinalScript : MonoBehaviour
{
    [SerializeField] private GameObject finalScreen;
    [SerializeField] private TMP_Text finalText;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private AudioSource dieSource;
    [SerializeField] private AudioClip dieSound;
    private string WinText = "YOU WIN!";
    private string LoseText = "GAME OVER!";


    private void OnEnable()
    {
        health.OnDied += ShowLose;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            finalScreen.SetActive(true);
            finalText.color = Color.darkSeaGreen;
            finalText.text = WinText;
        }
    }

    private void ShowLose()
    {
        finalScreen.SetActive(true);
        finalText.color = Color.red;
        finalText.text = LoseText;

        dieSource.PlayOneShot(dieSound);
    }
}
