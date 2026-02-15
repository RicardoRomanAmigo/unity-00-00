using System.Collections;

using UnityEngine;
using System;

public class PSplashController : MonoBehaviour
{
    [SerializeField] private GameObject cover;
    [SerializeField] private AudioClip splashSound;
    [SerializeField] private AudioClip vinilSound;
    [SerializeField] private Animator logoAnimator;
    [SerializeField] GameManager gameManager ;

    private Animator coverAnimator;

    public event Action OnSplashComplete;
    private void Awake()
    {
        if(gameManager == null) gameManager = GameObject.FindFirstObjectByType<GameManager>();
        if (cover != null)
            coverAnimator = cover.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        gameManager.OnStartSplash += HandleStartSplash;
    }

    private void OnDisable()
    {
        gameManager.OnStartSplash -= HandleStartSplash;
    }

    private void HandleStartSplash()
    {
        
        AudioManager.Instance.PlayMusic(vinilSound);
        StartCoroutine(SplashLogo(4.0f));
    }

    IEnumerator SplashLogo(float delay)
    {
        yield return new WaitForSeconds(5.0f);
        if (coverAnimator) coverAnimator.SetBool("Disappear", true);
        yield return new WaitForSeconds(3.0f);
        if (logoAnimator) logoAnimator.SetTrigger("FadeIn");
        
        StartCoroutine(LoadMainMenuAfterDelay(delay));
    }

    IEnumerator LoadMainMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(1.0f);
        
        AudioManager.Instance.PlaySfx(splashSound);
        yield return new WaitForSeconds(delay);
        SplashComplete();
    }

    

    private void SplashComplete()
    {
        OnSplashComplete?.Invoke();
    }

}
