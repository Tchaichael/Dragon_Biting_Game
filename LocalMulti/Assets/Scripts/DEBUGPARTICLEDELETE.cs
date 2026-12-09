using UnityEngine;
using UnityEngine.InputSystem;

public class DEBUGPARTICLEDELETE : MonoBehaviour
{
    [SerializeField] GameObject fireWorkPrefab;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            SpawnParticle();
        }
    }

    void SpawnParticle()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-16, 16), -18, 0);
        Instantiate(fireWorkPrefab, spawnPos, Quaternion.identity);
    }
}
