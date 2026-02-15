using System.Collections.Generic;
using System;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] List<LevelData> levels = new();
    public LevelData CurrentLevelData { get; private set; }

    int idex = 0;

    public event Action<LevelData> OnLevelDataLoaded;

    private void OnEnable()
    {
        gameManager.OnStartLoadingLevel += HandleStartLoadingLevel;
    }

    private void OnDisable()
    {
        gameManager.OnStartLoadingLevel -= HandleStartLoadingLevel;
    }

    private void HandleStartLoadingLevel(int current)
    {
        LoadIndex(current);
    }

    public void LoadIndex(int index)
    {
        if (levels == null || levels.Count == 0) return;
        index = Mathf.Clamp(index, 0, levels.Count - 1);
        CurrentLevelData = levels[index];
        BombInstance();
        StartAction();
    }

    private void BombInstance()
    {
        
        if (CurrentLevelData == null) return;
        if (CurrentLevelData.bombPrefab == null) return;
        GameObject existingBomb = GameObject.FindWithTag("Bomb");
        if (existingBomb != null)
        {
            Destroy(existingBomb);
        }
        
        Vector3 spawnPosition = gameManager.CurrentVigneteController.BombAnchor.position;
        Instantiate(CurrentLevelData.bombPrefab, spawnPosition, Quaternion.identity);
    }

    private void StartAction()
    {
        Debug.Log("Start action en LevelController: Level Data Loaded: " + CurrentLevelData.levelName);
        OnLevelDataLoaded?.Invoke(CurrentLevelData);
    }
}
