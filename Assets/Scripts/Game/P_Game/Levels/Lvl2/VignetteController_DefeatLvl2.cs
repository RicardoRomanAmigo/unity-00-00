using UnityEngine;
using System.Collections;

public class VignetteController_DefeatLvl2 : MonoBehaviour
{
    [SerializeField] VignetteController_Level2 vignetteController;
    [SerializeField] ParticleSystem rainParticle;
    [SerializeField] AudioClip defeatMusic;

    public void PlayDefeatMusic()
    {
        if (defeatMusic != null) AudioManager.Instance.PlayMusic(defeatMusic);
        StartCoroutine("StartGameOver");
    }

    IEnumerator StartGameOver()
    {
        yield return new WaitForSeconds(15f);
        //vignetteController.StartActionGameOver();
        yield return new WaitForSeconds(5f);
        AudioManager.Instance.StopMusic();
    }
}
