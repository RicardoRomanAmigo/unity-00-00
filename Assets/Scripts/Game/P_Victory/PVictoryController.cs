using System.Collections;
using UnityEngine;
using TMPro;

public class PVictoryController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioClip victoryMusic;
    [SerializeField] private AudioClip endMusic;
    [SerializeField] private AudioClip siren;
    [SerializeField] private AudioClip tvNews;
    [SerializeField] private AudioClip newsVoice;
    [SerializeField] private AudioClip newsVoice2;
    [SerializeField] private AudioClip laught;
    [SerializeField] private ParticleSystem psBigConfetty;
    [SerializeField] private ParticleSystem psSmallConfetty;
    [SerializeField] private GameObject blackboard;
    [SerializeField] private GameObject bubble;
    [SerializeField] private TextMeshProUGUI communicationText;
    [SerializeField] private TextMeshProUGUI centerText;
    [SerializeField] private string sentence1;
    [SerializeField] private string sentence2;
    [SerializeField] private string finalSentence;

    private Animator blackboardAnimator;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
        if (blackboard != null)
            blackboardAnimator = blackboard.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        gameManager.OnVictoryEnd += HandleVictoryEnd;
    }
    private void OnDisable()
    {
        gameManager.OnVictoryEnd -= HandleVictoryEnd;
    }

    private void HandleVictoryEnd()
    {
        AudioManager.Instance.PlayMusic(victoryMusic);
        psBigConfetty.Play();
        psSmallConfetty.Play();
        StartCoroutine(PlayVictorySequence());
    }

    IEnumerator PlayVictorySequence()
    {
        yield return new WaitForSeconds(7f);
        blackboard.SetActive(true);
        yield return new WaitForSeconds(3f);
        AudioManager.Instance.StopMusic();
        yield return new WaitForSeconds(2f);
        AudioManager.Instance.PlaySfx(siren);
        yield return new WaitForSeconds(3f);
        blackboardAnimator.SetTrigger("Appear");
        psBigConfetty.Stop();
        psSmallConfetty.Stop();
        yield return new WaitForSeconds(4f);
        AudioManager.Instance.PlaySfx(tvNews);
        yield return new WaitForSeconds(5f);
        bubble.SetActive(true);
        AudioManager.Instance.PlaySfx(newsVoice);
        TextRenderManager.Instance.ShowText(sentence1, communicationText, 0.2f);
        yield return new WaitForSeconds(6f);
        AudioManager.Instance.PlaySfx(newsVoice2);
        TextRenderManager.Instance.ShowText(sentence2, communicationText, 0.2f);
        yield return new WaitForSeconds(6f);
        bubble.SetActive(false);
        yield return new WaitForSeconds(4f);
        TextRenderManager.Instance.ShowText(finalSentence, centerText, 1.0f, "characters");
        yield return new WaitForSeconds(4f);
        AudioManager.Instance.PlaySfx(laught);
        yield return new WaitForSeconds(7f);
        AudioManager.Instance.PlayMusic(endMusic);
        yield return new WaitForSeconds(8f);
        QuitGame();
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
