using UnityEngine;
using System.Collections;
using TMPro;

public class EnemyDialogueController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] LevelController levelController;

    
    private TextMeshProUGUI enemyText;
    private AudioClip enemyDialog;
    private string currentEnemyDialogue = "";

    private void OnEnable()
    {
        levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
    }
    private void OnDisable()
    {
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
    }

    private void HandleLevelDataLoaded(LevelData levelData)
    {
        currentEnemyDialogue = levelData.levelBadGuyText;
        enemyDialog = levelData.badGuyVoice;   
    }

    public void ManageBubble(bool state, GameObject bubble)
    {
        bubble.SetActive(state);
        //yield return null;
    }

    public void EnemyTalking()
    {
        AudioManager.Instance.PlaySfx(enemyDialog);
        ShowText(currentEnemyDialogue);
        //yield return null;
    }

    private void ShowText(string text)
    {
        enemyText = gameManager.CurrentVigneteController.EnemyTextGO;

        enemyText.SetText(text);
        enemyText.maxVisibleWords = 0;

        enemyText.ForceMeshUpdate();

        StartCoroutine(TypeText(text));
    }

    IEnumerator TypeText(string text)
    {
        int totalWords = enemyText.textInfo.wordCount;
        for (int i = 1; i <= totalWords; i++)
        {
            
            enemyText.maxVisibleWords = i;
            yield return new WaitForSeconds(0.3f); // Adjust typing speed here
        }
        //Destapar el total del texto al final cuando no son palabras como puntos y comillas.
        enemyText.maxVisibleWords = int.MaxValue;
    }
}
