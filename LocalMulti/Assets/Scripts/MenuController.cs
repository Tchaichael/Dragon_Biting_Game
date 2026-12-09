using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private PlayerReadyBar ready1;
    [SerializeField] private PlayerReadyBar ready2;

    //[SerializeField] private PlayerReadyBar ready2;

    [SerializeField] private Animation cameraAnim;

    private bool starting = false;

    void Update()
    {
        if (starting) {
            return;
        }

        if (ready1.ready && ready2.ready) {
            starting = true;
            go_to_scene();
        }
    }

    void go_to_scene()
    {
        cameraAnim.Play("startgamepan");
        StartCoroutine("test");
    }

    IEnumerator test()
    {
        yield return new WaitForSeconds(0.8f);
        SceneManager.LoadScene("SampleScene");
        //print("button pressed");
        //return;
    }
}
