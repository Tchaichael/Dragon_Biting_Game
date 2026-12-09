using UnityEngine;
using System.Collections;

public class ExplosionScript : MonoBehaviour
{

    void Awake()
    {
        StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(3f);
        Destroy(this.gameObject);
    }
}
