using TMPro;
using UnityEngine;

public sealed class RoundHud : MonoBehaviour
{
    [SerializeField] private PlayerPickups pickups;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private TMP_Text scoreLabel;
    [SerializeField] private GameObject resultCard;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultDetail;

    [SerializeField] private EnemyChaser enemy;

    private bool roundEnded;

    private void OnEnable()
    {
        pickups.CountChanged += UpdateScore;
    }

    private void Start()
    {
        UpdateScore(pickups.Collected);
    }

    private void OnDisable()
    {
        pickups.CountChanged -= UpdateScore;
    }

    private void UpdateScore(int count)
    {
        scoreLabel.text = $"Koleksi {count} / {pickups.Total}";
        if (pickups.Total > 0 && count == pickups.Total)
            EndRound(true);
    }

    public void Lose()
    {
        EndRound(false);
    }

    private void EndRound(bool won)
    {
        if (roundEnded)
            return;

        roundEnded = true;
        movement.Stop();
        enemy.Stop();
        resultTitle.text = won ? "Menang!" : "Kalah!";
        resultDetail.text = won ? "Semua collectible terkumpul." : "Bola tertangkap musuh.";
        resultCard.SetActive(true);
    }
}
