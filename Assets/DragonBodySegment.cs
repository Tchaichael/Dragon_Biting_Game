using UnityEngine;

public sealed class DragonBodySegment : MonoBehaviour
{
    [SerializeField] private Transform artwork;

    private Vector3 artworkScale;
    private bool mirrored;

    public SpriteRenderer SpriteRenderer { get; private set; }

    private void Awake()
    {
        if (artwork != null)
        {
            artworkScale = artwork.localScale;
            artworkScale.y = Mathf.Abs(artworkScale.y);
            SpriteRenderer = artwork.GetComponent<SpriteRenderer>();
        }
    }

    public float HalfLength
    {
        get
        {
            if (SpriteRenderer == null || SpriteRenderer.sprite == null)
                return 0.245f;

            return Mathf.Abs(artwork.lossyScale.x) * SpriteRenderer.sprite.bounds.extents.x;
        }
    }

    public void Place(Vector2 position, Vector2 tangent)
    {
        transform.position = new Vector3(position.x, position.y, transform.position.z);
        if (artwork == null)
            return;

        if (Mathf.Abs(tangent.x) > 0.1f)
            mirrored = tangent.x < 0f;

        float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
        artwork.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        artwork.localScale = new Vector3(
            artworkScale.x, mirrored ? -artworkScale.y : artworkScale.y, artworkScale.z);
    }

}
