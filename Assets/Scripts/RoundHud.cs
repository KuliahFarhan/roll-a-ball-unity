using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RoundHud : MonoBehaviour
{
    [SerializeField] private PlayerPickups pickups;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private EnemyChaser[] enemies;
    [SerializeField] private TMP_Text scoreLabel;
    [SerializeField] private TMP_Text timerLabel;
    [SerializeField, Min(1f)] private float timeLimit = 60f;
    [SerializeField] private string nextScene;

    [SerializeField] private GameObject resultCard;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultDetail;
    [SerializeField] private Button resultButton;
    [SerializeField] private TMP_Text resultButtonLabel;
    [SerializeField] private Button resetButton;

    private InputAction resetLevel;
    private float secondsRemaining;
    private int shownSeconds = -1;
    private bool roundEnded;
    private bool advancedOnResult;
    private bool changingScene;

    private void OnEnable()
    {
        pickups.CountChanged += UpdateScore;
        resetButton.onClick.AddListener(ResetLevel);
        resultButton.onClick.AddListener(SelectResultAction);
    }

    private void Start()
    {
        secondsRemaining = timeLimit;
        UpdateTimer();
        UpdateScore(pickups.Collected);

        resetLevel = movement.GetComponent<PlayerInput>().actions.FindAction("Player/ResetLevel", true);
        resetLevel.performed += HandleResetInput;
    }

    private void Update()
    {
        if (roundEnded || changingScene)
            return;

        secondsRemaining = Mathf.Max(0f, secondsRemaining - Time.deltaTime);
        UpdateTimer();
        if (secondsRemaining <= 0f)
            EndRound("Waktu habis!", "Kumpulkan semua item sebelum waktu habis.");
    }

    private void OnDisable()
    {
        pickups.CountChanged -= UpdateScore;
        resetButton.onClick.RemoveListener(ResetLevel);
        resultButton.onClick.RemoveListener(SelectResultAction);
    }

    private void OnDestroy()
    {
        if (resetLevel != null)
            resetLevel.performed -= HandleResetInput;
    }

    private void UpdateTimer()
    {
        int totalSeconds = Mathf.CeilToInt(secondsRemaining);
        if (totalSeconds == shownSeconds)
            return;

        shownSeconds = totalSeconds;
        timerLabel.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        if (totalSeconds <= 10)
            timerLabel.color = new Color32(255, 125, 135, 255);
    }

    private void UpdateScore(int count)
    {
        if (roundEnded || changingScene)
            return;

        scoreLabel.text = $"Koleksi {count} / {pickups.Total}";
        if (pickups.Total > 0 && count == pickups.Total)
            EndRound("Menang!", "Semua collectible terkumpul.", true);
    }

    public void Lose()
    {
        EndRound("Kalah!", "Bola tertangkap musuh.");
    }

    private void HandleResetInput(InputAction.CallbackContext _)
    {
        if (isActiveAndEnabled)
            ResetLevel();
    }

    private void ResetLevel()
    {
        LoadLevel(gameObject.scene.name);
    }

    private void SelectResultAction()
    {
        LoadLevel(advancedOnResult ? nextScene : gameObject.scene.name);
    }

    private void LoadLevel(string sceneName)
    {
        if (changingScene)
            return;

        changingScene = true;
        SceneManager.LoadScene(sceneName);
    }

    private void EndRound(string title, string detail, bool won = false)
    {
        if (roundEnded || changingScene)
            return;

        roundEnded = true;
        movement.Stop();
        foreach (var enemy in enemies)
            enemy.Stop();

        advancedOnResult = won && !string.IsNullOrEmpty(nextScene);
        resultTitle.text = title;
        resultDetail.text = detail;
        resultButtonLabel.text = advancedOnResult ? "Level Berikutnya" : "Ulangi";
        resultCard.SetActive(true);
    }
}
