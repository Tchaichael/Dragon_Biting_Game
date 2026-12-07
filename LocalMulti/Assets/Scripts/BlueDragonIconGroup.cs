using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class BlueDragonIconGroup : MonoBehaviour
{
    [SerializeField, Min(0)] private int count = 2;
    [SerializeField, Min(0f)] private float spacing = 2.4f;
    [SerializeField, HideInInspector] private string iconNamePrefix = "BlueDragon";
    [SerializeField, HideInInspector] private List<Transform> icons = new List<Transform>();

    private bool layoutPending;
    private int? score;

    public void ShowScore(int value)
    {
        score = Mathf.Max(0, value);
        ApplyLayout();
    }

    private void OnEnable()
    {
        layoutPending = true;
    }

    private void OnValidate()
    {
        layoutPending = true;
    }

    private void Update()
    {
        if (!layoutPending)
            return;

        layoutPending = false;
        ApplyLayout();
    }

    private void ApplyLayout()
    {
        bool changed = icons.RemoveAll(icon => icon == null) > 0;
        if (icons.Count == 0)
            return;

        const int scoresPerRow = 5;
        int visibleCount = score ?? count;
        while (icons.Count < visibleCount)
        {
            Transform icon = Instantiate(icons[0], transform, false);
            icon.name = $"{iconNamePrefix}{icons.Count + 1}";
            icons.Add(icon);
            changed = true;
        }

        for (int i = 0; i < icons.Count; i++)
        {
            Transform icon = icons[i];
            int column = score.HasValue ? i % scoresPerRow : i;
            int row = score.HasValue ? i / scoresPerRow : 0;
            Vector3 position = new Vector3(-spacing * column, -spacing * 0.65f * row, 0f);
            if (icon.localPosition != position)
            {
                icon.localPosition = position;
                changed = true;
            }

            bool visible = i < visibleCount;
            if (icon.gameObject.activeSelf != visible)
            {
                icon.gameObject.SetActive(visible);
                changed = true;
            }
        }

#if UNITY_EDITOR
        if (changed && !Application.IsPlaying(gameObject))
        {
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif
    }
}
