using UnityEngine;
using TMPro;
using System;
using System.Collections;


public class ClueController : MonoBehaviour
{
    [SerializeField] LevelController levelController;
    [SerializeField] GameManager gameManager;
    [SerializeField] GameObject infoReceptorGO;
    [SerializeField] Animator infoReceptorAnimator;

    private TextMeshProUGUI clueText;
    private AudioClip backgroundMusic;
    private AudioClip currentDescriptionAudio;
    private AudioClip currentClueAudio;
    private GameObject currentCommunicationGO;

    private string currentIntroductionText = "";
    private string currentClue = "";
    private bool introduced = false;
    public bool IsIntroduced() => introduced;

    public event Action OnIntroduced;
    public event Action OnClueFinised;

    private void OnEnable()
    {
        levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        gameManager.OnGameOver += HandleGameOver;
        gameManager.OnCleanLevel += HandleCleanLevel;
    }
    private void OnDisable()
    {
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
        gameManager.OnGameOver -= HandleGameOver;
        gameManager.OnCleanLevel -= HandleCleanLevel;
    }
    private void HandleLevelDataLoaded(LevelData levelData)
    {
        currentIntroductionText = levelData.levelIntroductionText;
        currentClue = levelData.levelClueText;
        currentDescriptionAudio = levelData.descriptionVoice;
        currentClueAudio = levelData.clueVoice;
        backgroundMusic = levelData.backgroundMusic;
        if(clueText != null)
            clueText.maxVisibleWords = 0;
    }

    private void HandleStartIntroduction()
    {   
        //StartCoroutine(Introducing());
    }

    public IEnumerator ManageBubble(bool state, GameObject bubble)
    {
        bubble.SetActive(state);
        yield return null;
    }

    public IEnumerator Introducing(GameObject communicationGO)
    {
        currentCommunicationGO = communicationGO;
        currentCommunicationGO.GetComponentInParent<Animator>().SetBool("ReceptorOn", true);
        yield return new WaitForEndOfFrame();
        AudioManager.Instance.PlayMusic(backgroundMusic);
        AudioManager.Instance.PlaySfx(currentDescriptionAudio);
        ShowText(currentIntroductionText);
        Invoke("SetIntroduced", 16.0f);
        
    }

    private void AnimationReceptionGO(bool state)
    {
        currentCommunicationGO.GetComponentInParent<Animator>().SetBool("ReceptorOn", state);
    }

    private void ShowText(string text)
    {
        clueText = gameManager.CurrentVigneteController.ClueTextGO;

        clueText.SetText(text);
        clueText.maxVisibleWords = 0;

        clueText.ForceMeshUpdate();

        StartCoroutine(TypeText(text));
    }

    IEnumerator TypeText(string text)
    {
        int totalWords = clueText.textInfo.wordCount;
        for (int i = 1; i <= totalWords; i++)
        {
            AnimationReceptionGO(true);
            clueText.maxVisibleWords = i;
            yield return new WaitForSeconds(0.3f); // Adjust typing speed here
        }
        //Destapar el total del texto al final cuando no son palabras como puntos y comillas.
        clueText.maxVisibleWords = int.MaxValue;
        AnimationReceptionGO(false);
    }

    private void SetIntroduced()
    {
        introduced = true;
        
        OnIntroduced?.Invoke();
    }

    public void HandleGivetheClue()
    {
        AudioManager.Instance.PlaySfx(currentClueAudio);
        ShowText(currentClue);
        Invoke("SetClueFinished", 20.0f);
    }

    public IEnumerator GivetheClue(GameObject communicationGO)
    {
        communicationGO.GetComponentInParent<Animator>().SetBool("ReceptorOn", true);
        AudioManager.Instance.PlaySfx(currentClueAudio);
        ShowText(currentClue);
        yield return new WaitForSeconds(0.5f);
        Invoke("SetClueFinished", 20.0f);
        communicationGO.GetComponentInParent<Animator>().SetBool("ReceptorOn", false);
    }

    private void SetClueFinished()
    {
        OnClueFinised?.Invoke();
    }

    private void HandleGameOver()
    {
        introduced = false; 
    }

    private void HandleCleanLevel()
    {
        //clueText.text = "";
    }
}
