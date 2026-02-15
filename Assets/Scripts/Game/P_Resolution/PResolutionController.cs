using System.Collections;
using UnityEngine;
using System;
using TMPro;

public class PResolutionController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] GameObject flash;
    [SerializeField] GameObject detention;
    [SerializeField] GameObject bubble;
    [SerializeField] AudioClip flashSound;
    [SerializeField] AudioClip policeVoice1;
    [SerializeField] AudioClip policeVoice2;
    [SerializeField] TextMeshProUGUI communicationText;
    [SerializeField] string detentionText1;
    [SerializeField] string detentionText2;


    private Animator flashAnimator;
    private Animator detentionAnimator;

    private bool isFlashing = false;

    public event Action OnResolutionComplete;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
        if (flash != null)
            flashAnimator = flash.GetComponent<Animator>();
        if (detention != null)
            detentionAnimator = detention.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        gameManager.OnVictory += HandleVictory;
    }
    private void OnDisable()
    {
        gameManager.OnVictory -= HandleVictory;
    }

    private void HandleVictory()
    {
        StartCoroutine(PlayResolutionSequence());

    }

    IEnumerator PlayResolutionSequence()
    {
        yield return new WaitForSeconds(2f);

        if (detentionAnimator != null)
        {
            detentionAnimator.SetTrigger("Appear");
            isFlashing = true;
            StartCoroutine(Flashing());
        }
        yield return new WaitForSeconds(2f);

        if (detentionAnimator != null)
        {
            detentionAnimator.SetTrigger("Move");
        }
        yield return new WaitForSeconds(6f);
        bubble.SetActive(true);
        TextRenderManager.Instance.ShowText(detentionText1, communicationText, 0.2f);
        AudioManager.Instance.PlaySfx(policeVoice1);
        yield return new WaitForSeconds(10f);
        TextRenderManager.Instance.ShowText(detentionText2, communicationText, 0.2f);
        AudioManager.Instance.PlaySfx(policeVoice2);
        yield return new WaitForSeconds(7f);
        bubble.SetActive(false);
        isFlashing = false;
        OnResolutionComplete?.Invoke();
    }

    IEnumerator Flashing()
    {
        
            for (int i = 0; i < 100; i++)
            {
                if (isFlashing)
                {
                    AudioManager.Instance.PlaySfx(flashSound);
                    float randomFlash = UnityEngine.Random.Range(0.2f, 2.0f);
                    if (flashAnimator != null)
                    {
                        flashAnimator.SetTrigger("Flash");
                    }
                    yield return new WaitForSeconds(randomFlash);
                }
                else
                {
                    break;
                }
                    
            }
        
    }
}
