using UnityEngine;

public class SceneController : MonoBehaviour
{
    [SerializeField]
    MemoryCard originalCard;

    [SerializeField]
    Sprite[] images;

    private void Start()
    {
        int id = Random.Range(0, images.Length);
        originalCard.SetCard(id, images[id]);
    }
}
