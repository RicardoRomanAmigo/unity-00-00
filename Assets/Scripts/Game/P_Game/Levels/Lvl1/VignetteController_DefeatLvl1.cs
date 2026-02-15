using System.Collections;
using UnityEngine;
using System;
using TMPro;

public class VignetteController_DefeatLvl1 : MonoBehaviour
{
    [SerializeField] VignetteController_Level1 vignetteController;
    [SerializeField] ParticleSystem rainParticle;
    [SerializeField] AudioClip defeatMusic;
    [SerializeField] GameObject pristBubble;
    [SerializeField] AudioClip pristVoice1;
    [SerializeField] AudioClip pristVoice2;
    [SerializeField] TextMeshProUGUI pristText;
    [SerializeField] string pristMessage1;
    [SerializeField] string pristMessage2;

    event Action OnDefeatSequenceComplete;

    
    public void Rain(bool state)
    {
        switch (state)
        {
            case true:
                rainParticle.Play();
                break;
            case false:
                rainParticle.Stop();
                break;
        }
    }

    public void PlayDefeatMusic()
    {
        if (defeatMusic != null) AudioManager.Instance.PlayMusic(defeatMusic, 1f);
        StartCoroutine("StartGameOver");
    }

    IEnumerator StartGameOver()
    {
        
        yield return new WaitForSeconds(6f);
        pristBubble.SetActive(true);
        TextRenderManager.Instance.ShowText(pristMessage1, pristText, 0.4f);
        AudioManager.Instance.PlaySfx(pristVoice1, 0.5f);
        yield return new WaitForSeconds(14f);
        TextRenderManager.Instance.ShowText(pristMessage2, pristText, 0.4f);
        AudioManager.Instance.PlaySfx(pristVoice2, 0.5f);
        yield return new WaitForSeconds(12f);
        pristBubble.SetActive(false);
        yield return new WaitForSeconds(4f);
        AudioManager.Instance.StopMusic();
        vignetteController.StartActionGameOver();
        yield return new WaitForSeconds(3f);
        Rain(false);
        
    }
}
