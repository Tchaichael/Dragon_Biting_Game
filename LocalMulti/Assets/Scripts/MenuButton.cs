using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    public Button button;
    public string destination_name;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button.onClick.AddListener(Test);
    }

    void Test()
    {
        SceneManager.LoadScene(destination_name);
        print("button pressed");
    }
}
