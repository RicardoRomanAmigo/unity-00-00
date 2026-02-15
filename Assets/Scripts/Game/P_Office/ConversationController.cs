using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;
using System.Collections;

public class ConversationController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] OfficeController officeController;
    [SerializeField] GameObject clientBubble;
    [SerializeField] GameObject telefoneBubble;
    [SerializeField] GameObject playerBubble;
    [SerializeField] Transform clientBodyPos;
    [SerializeField] GameObject emptyChair;
    [SerializeField] Animator emptyChairAnim;
    [SerializeField] LevelController levelController;
    [SerializeField] TextMeshProUGUI clientTextLocation;
    [SerializeField] TextMeshProUGUI telephoneTextLocation;
    [SerializeField] TextMeshProUGUI playerTextLocation;

    private GameObject currentBubble;
    private TextMeshProUGUI currentTextLocation;
    private GameObject currentClientBody;
    private Animator currentClientAnim;

    private AudioClip[] currentClientDialogueVoice;
    
    private string[] clientText;
    private string[] playerText;

    public event Action OnDialogueEnd;

    private void OnEnable()
    {
        if(levelController) levelController.OnLevelDataLoaded += HandleDataLoading;
        if(gameManager) gameManager.OnGameOver += HandleGameOver;
    }

    private void OnDisable()
    {
        if (levelController) levelController.OnLevelDataLoaded -= HandleDataLoading;
        if (gameManager) gameManager.OnGameOver -= HandleGameOver;
    }

    private void HandleDataLoading(LevelData levelData)
    {
        clientText = levelData.levelOfficeClientText;
        playerText = levelData.levelOfficePlayerText;
        currentClientDialogueVoice = levelData.levelOfficeClientAudios;

        if (levelData.clientInPerson) 
        {
            currentClientBody = Instantiate(levelData.clientGO, clientBodyPos);
            currentClientBody.transform.localPosition = Vector3.zero;
            currentClientBody.transform.localRotation = Quaternion.identity;
            currentClientAnim = currentClientBody.GetComponent<Animator>();
        } 
        
        
    }

    public IEnumerator StartDialogue(bool client)
    {
        if (client)
        {
            yield return new WaitForEndOfFrame();
            officeController.Legs(false);
            emptyChairAnim.SetBool("Visible", false);
            yield return new WaitForSeconds(1f);
            currentClientAnim.SetBool("Visible", true);
            yield return new WaitForSeconds(2f);
            currentBubble = clientBubble;
            currentTextLocation = clientTextLocation;
            StartCoroutine(PlayDialogueCoroutine());
        }
        else
        {
            currentBubble = telefoneBubble;
            currentTextLocation = telephoneTextLocation;
            yield return new WaitForSeconds(10f);
            officeController.Legs(false);
            StartCoroutine(PlayDialogueCoroutine());
        }
        
    }

    private IEnumerator PlayDialogueCoroutine()
    {
        clientBubble.SetActive(false);
        telefoneBubble.SetActive(false);
        playerBubble.SetActive(false);

        int linesCount =  Mathf.Min(clientText.Length, playerText.Length);

        //Pausa para la aparicion del cliente
        yield return new WaitForSeconds(3f);

        for (int i = 0; i < linesCount; i++)
        {
            currentBubble.SetActive(true);
            playerBubble.SetActive(false);

            AudioManager.Instance.PlaySfx(currentClientDialogueVoice[i]);
            yield return StartCoroutine(TypeLine(clientText[i], currentTextLocation));

            yield return new WaitForSeconds(3f);

            currentBubble.SetActive(false);
            playerBubble.SetActive(true);

            yield return StartCoroutine(TypeLine(playerText[i], playerTextLocation));
            yield return new WaitForSeconds(3f);   
        }

        currentBubble.SetActive(false);
        playerBubble.SetActive(false);

        if (currentClientBody != null)
        {
            currentClientAnim.SetBool("Visible", false);
            emptyChairAnim.SetBool("Visible", true);
            currentClientBody = null;
        }

        OnDialogueEnd?.Invoke();
    }

    IEnumerator TypeLine(string text, TextMeshProUGUI caption)
    {
        caption.SetText(text);
        caption.maxVisibleWords = 0;

        caption.ForceMeshUpdate();

        int totalWords = caption.textInfo.wordCount;
        for (int i = 1; i <= totalWords; i++)
        {
            caption.maxVisibleWords = i;
            yield return new WaitForSeconds(0.3f); // Adjust typing speed here
        }
        //Destapar el total del texto al final cuando no son palabras como puntos y comillas.
        caption.maxVisibleWords = int.MaxValue;
    }

    private void HandleGameOver()
    {
        currentBubble = null;
        currentTextLocation = null;
        currentClientBody = null;
        currentClientAnim = null;
        currentClientDialogueVoice = null;
        clientText = null;
        playerText = null;
    }
}
