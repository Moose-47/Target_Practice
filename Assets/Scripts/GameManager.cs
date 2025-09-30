using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    #region GameManager Instance
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    #endregion
    #region Score + Targets Destroyed
    public UnityEvent<int> OnScoreGained;
    private int _score = 0;
    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            Debug.Log(Score);
            OnScoreGained?.Invoke(_score);
        }
    }

    private int _targetsDestroyed = 0;
    public int TargetsDestroyed
    {
        get => _targetsDestroyed;
        set
        {
            _targetsDestroyed = value;
            Debug.Log(TargetsDestroyed);
        }
    }
    #endregion
    #region Target Variables
    public GameObject targetPrefab;
    public Vector2 spawnMin = new Vector2(-7f, -3f);
    public Vector2 spawnMax = new Vector2(7f, 3f);

    #endregion
    #region Arrows
    public UnityEvent<int> OnArrowsChanged;
    private int _arrowsRemaining = 7;
    public int ArrowsRemaining
    {
        get => _arrowsRemaining;
        set
        {
            _arrowsRemaining = value;
            if (_arrowsRemaining > 7) _arrowsRemaining = 7;
            Debug.Log(_arrowsRemaining);
            OnArrowsChanged?.Invoke(_arrowsRemaining);
        }
    }

    #endregion
    public GameObject gameOverPanel;
    private void Awake()
    {
        if (!_instance)
        {
            _instance = this;
        }
    }

    public void SpawnTarget()
    {
        Vector2 spawnPos = new Vector2( Random.Range(spawnMin.x, spawnMax.x), Random.Range(spawnMin.y, spawnMax.y));

        Instantiate(targetPrefab, spawnPos, Quaternion.identity);
    }    

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
    }
}
