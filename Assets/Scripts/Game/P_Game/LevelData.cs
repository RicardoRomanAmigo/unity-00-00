using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Identification")]
    public int levelNumber;
    public string levelName = "Level1";

    [Header("Audio")]
    public AudioClip backgroundMusic;
    public AudioClip descriptionVoice;
    public AudioClip clueVoice;
    public AudioClip badGuyVoice;
    public AudioClip victorySound;
    public AudioClip victorySectionMusic;
    public AudioClip defuseBombSound;
    public AudioClip startTimer;
    public AudioClip cutterCut;
    public AudioClip mistakeBeep;
    public AudioClip officeMusic;

    [Header("Bomb")]
    public GameObject bombPrefab;

    [Header("Onomatopeias")]
    public GameObject zapCut;
    public GameObject beep;

    [Header("Cutter")]
    public GameObject cutterPref;
    public GameObject cutterShadowPref;

    [Header("Choose Client in person or not")]
    public bool clientInPerson;

    [Header("Client body")]
    public GameObject clientGO;

    [Header("Level Office Client text")]
    [TextArea(2, 5)]
    public string[] levelOfficeClientText;

    [Header("Level Office Client Audios")]
    public AudioClip[] levelOfficeClientAudios;

    [Header("Level Office Player text")]
    [TextArea(2, 5)]
    public string[] levelOfficePlayerText;

    [Header("Level Introduction text")]
    [TextArea(3, 10)]
    public string levelIntroductionText;

    [Header("Level Clue text")]
    [TextArea(3, 10)]
    public string levelClueText;

    [Header("Level Clue text")]
    [TextArea(3, 10)]
    public string levelBadGuyText;

    [Header("Right Sequence")]
    public CableColorList[] cutSequence;

    [Header("Time Settings")]
    [Min(1)] public float timeLimitInSeconds = 60f;

    [Header("Difficulty Tag")]
    public string difficultyTag = "Easy";

    [Header("Possible mistakes")]
    [Min(0)] public int allowedMistakes = 3;

    [Header("Possible mistakes")]
    public string[] stepIds;

    [Header("Is last level section?")]
    public bool isLastLevelSection = false;

    [Header("Is last level ?")]
    public bool isLastLevel = false;
}
