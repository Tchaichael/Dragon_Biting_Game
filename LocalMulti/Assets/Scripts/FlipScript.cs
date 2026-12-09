using UnityEngine;

public class FlipScript : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    void Awake()
    {
        //spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (this.gameObject.transform.eulerAngles.z > 95 && this.gameObject.transform.eulerAngles.z < 265)
        {
            spriteRenderer.flipY = true;
        }
        else
        {
            spriteRenderer.flipY = false;
        }


    }
}
