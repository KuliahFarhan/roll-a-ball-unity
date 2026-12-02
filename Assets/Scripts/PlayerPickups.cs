using System;
using UnityEngine;

public sealed class PlayerPickups : MonoBehaviour
{
    [SerializeField] private Transform collectibleGroup;

    public int Collected { get; private set; }
    public int Total { get; private set; }
    public event Action<int> CountChanged;

    private void Awake()
    {
        Total = collectibleGroup.GetComponentsInChildren<Collectible>().Length;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Collectible collectible) || !collectible.TryCollect())
            return;

        Collected++;
        CountChanged?.Invoke(Collected);
    }
}
