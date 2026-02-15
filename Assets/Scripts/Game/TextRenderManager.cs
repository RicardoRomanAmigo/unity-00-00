using UnityEngine;
using TMPro;
using System.Collections;

public class TextRenderManager : MonoBehaviour
{
    private TextMeshProUGUI activeText;

    public static TextRenderManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void ShowText(string text, TextMeshProUGUI textGO, float textSpeed, string type)
    {
        activeText = textGO;
        if (activeText)
        {
            activeText.SetText(text);
            activeText.maxVisibleCharacters = 0;
            activeText.ForceMeshUpdate();

             if (type == "characters")
            {
                StartCoroutine(RevealCharactersCoroutine(text, textSpeed));
            }
            
        }
    }

    public void ShowText(string text, TextMeshProUGUI textGO, float textSpeed)
    {
        activeText = textGO;
        if (activeText)
        {
            activeText.SetText(text);
            activeText.maxVisibleWords = 0;
            
            activeText.ForceMeshUpdate();

            StartCoroutine(RevealTextCoroutine(text, textSpeed));
        }
    }

    IEnumerator RevealCharactersCoroutine(string text, float speed)
    {
        int totalCharacters = activeText.textInfo.characterCount;
        for (int i = 1; i <= totalCharacters; i++)
        {
            activeText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(speed); // Adjust the speed of text reveal here
        }
        activeText.maxVisibleCharacters = int.MaxValue;
    }

    IEnumerator RevealTextCoroutine(string text, float speed)
    {
        int totalWords = activeText.textInfo.wordCount;
        for (int i = 1; i <= totalWords; i++)
        {
            activeText.maxVisibleWords = i;
            yield return new WaitForSeconds(speed); // Adjust the speed of text reveal here
        }
        activeText.maxVisibleWords = int.MaxValue;

    }

    
}
