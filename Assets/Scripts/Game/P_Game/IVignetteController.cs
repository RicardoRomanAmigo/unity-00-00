using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public interface IVignetteController 
{
    public Transform CutterPos => CutterPos;

    public Transform BombAnchor => BombAnchor;

    public bool LastLevelSection => LastLevelSection;
    public bool LastLevel => LastLevel;
    public TextMeshProUGUI ClueTextGO => ClueTextGO;

    public TextMeshProUGUI EnemyTextGO => EnemyTextGO;

    CinemachineCamera OfficeCamera { get; }
    CinemachineCamera LevelCamera { get; }
    CinemachineCamera LevelVictoryCamera { get; }
    CinemachineCamera LevelDefeatCamera { get; }

    event Action OnStepFinished;
    event Action OnGameDefeat;
    event Action OnNextLevelSection;
    event Action OnNextLevel;
    event Action OnGameVictory;

    void ExecuteStep(string stepId);

    IEnumerator CutOnomatop(Vector3 pos);
    IEnumerator MistakeBubble();

    IEnumerator ExplossionOn();

    IEnumerator Defussion();
}
