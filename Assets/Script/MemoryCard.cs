using UnityEngine;

public class MemoryCard : MonoBehaviour
{
    [SerializeField]
    GameObject cardBack;

    private void OnMouseDown()
    {
        if (cardBack.activeSelf)
        {
            cardBack.SetActive(false);
        }
    }
}
