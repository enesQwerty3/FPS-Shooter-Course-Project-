using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    //level manageer
    LevelManager levelManager;


    //buttons
    Button restartButton;
    Button quitButton;

    //button strings
    const string RESTART_BUTTON_STRING = "Restart Button";
    const string QUIT_BUTTON_STRING = "Quit Button";
    void Awake()
    {
        levelManager = GameObject.FindGameObjectWithTag(LevelManager.LEVEL_MANAGER_TAG).GetComponent<LevelManager>();
        restartButton = transform.Find(RESTART_BUTTON_STRING).gameObject.GetComponent<Button>();
        quitButton = transform.Find(QUIT_BUTTON_STRING).gameObject.GetComponent<Button>();
        restartButton.onClick.AddListener(RestartButtonClick);
        quitButton.onClick.AddListener(QuitButtonClick);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    void RestartButtonClick(){
        levelManager.RestartLevel();
    }
    void QuitButtonClick(){
        Application.Quit();
    }
    
}
