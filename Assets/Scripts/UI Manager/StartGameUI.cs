using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartGameUI : MonoBehaviour
{
    Button StartGameButton;
    Button QuitButton;
    const string START_BUTTTON_STRING = "StartButton";
    const string QUIT_BUTTTON_STRING = "QuitButton";
    const int nextScene = 1;
    private void Awake()
    {
        StartGameButton = transform.Find(START_BUTTTON_STRING).gameObject.GetComponent<Button>();
        StartGameButton.onClick.AddListener(StartGame);
        QuitButton = transform.Find(QUIT_BUTTTON_STRING).gameObject.GetComponent<Button>();
        QuitButton.onClick.AddListener(QuitGame);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void StartGame(){
        SceneManager.LoadScene(nextScene);
    }

    void QuitGame(){
        Application.Quit();
    }

}
