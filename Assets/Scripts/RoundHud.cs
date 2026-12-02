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
            EndRound();
    }

    private void EndRound()
    {
        if (roundEnded)
            return;

        roundEnded = true;
        movement.Stop();
        resultTitle.text = "Menang!";
        resultDetail.text = "Semua collectible terkumpul.";
        resultCard.SetActive(true);
    }
}
