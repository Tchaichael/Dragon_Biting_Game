using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DEBUGPARTICLEDELETE : MonoBehaviour
{
    [SerializeField] GameObject fireWorkPrefab;

    void Awake()
    {
        StartCoroutine(Fireworking());
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        
    }

    void SpawnParticle()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-16, 16), -18, 0);
        Instantiate(fireWorkPrefab, spawnPos, Quaternion.identity);
    }

    IEnumerator Fireworking()
    {
        yield return new WaitForSeconds(Random.Range(5, 8));
        SpawnParticle();
        StartCoroutine(Fireworking());
    }
}
