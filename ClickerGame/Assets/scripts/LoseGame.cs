using UnityEngine;

public class LoseGame : MonoBehaviour
{
    [SerializeField] GameObject loseScreen;
    [SerializeField] GameObject gameplayUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameOver(string loseReason)
    {
        FindAnyObjectByType<PlaythroughStats>().reasonForLosing = loseReason;
        loseScreen.SetActive(true);
        gameplayUI.SetActive(false);
        Time.timeScale = 0;
    }
}
