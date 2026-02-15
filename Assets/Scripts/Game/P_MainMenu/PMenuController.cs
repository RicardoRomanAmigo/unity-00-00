using UnityEngine;

public class PMenuController : MonoBehaviour
{
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip musicMenu;
    [SerializeField] private GameManager gameManager;

    public event System.Action OnFinishMenuToOptions;
    //public event System.Action OnFinishMenuToPlay;

    private void OnEnable()
    {
        //gameManager.OnStartMenu += HandleStartMenu;
    }
    private void OnDisable()
    {
        //gameManager.OnStartMenu -= HandleStartMenu;
    }

    private void HandleStartMenu()
    {
        AudioManager.Instance.PlayMusic(musicMenu, true);
    }

    public void OnPlayButtonPressed()
    {
        AudioManager.Instance.PlaySfx(buttonClickSound);
        AudioManager.Instance.StopMusic();
        //OnFinishMenuToPlay?.Invoke();
    }
    public void OnOptionsButtonPressed()
    {
        AudioManager.Instance.PlaySfx(buttonClickSound);
        OnFinishMenuToOptions?.Invoke();
    }

    public void OnQuitButtonPressed()
    {
        AudioManager.Instance.PlaySfx(buttonClickSound);
        Application.Quit();
    }
}
