using UnityEngine;

public sealed class Collectible : MonoBehaviour
{
    [SerializeField] private Transform gem;
    [SerializeField] private float spinSpeed = 95f;

    private void Awake()
    {
        if (gem == null)
            gem = transform.GetChild(0);
    }

    private void Update()
    {
        gem.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }

    public bool TryCollect()
    {
        if (!gameObject.activeSelf)
            return false;

        gameObject.SetActive(false);
        return true;
    }
}
