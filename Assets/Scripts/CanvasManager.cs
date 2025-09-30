using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class CanvasManager : MonoBehaviour
{

    //Panels
    public GameObject creditsPannel;
    public GameObject settingsPannel;
    public GameObject menuPannel;
    public GameObject howToPlayPannel;


    //Buttons
    public Button playBtn;
    public Button settingBtn;
    public Button creditsBtn;
    public Button howToPlayBtn;
    public Button quitBtn;
    public Button returnFromCredBtn;
    public Button returnFromSettBtn;
    public Button returnFromHTPBtn;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playBtn.onClick.AddListener(() => SceneManager.LoadScene("Game")); // Each Button Function per canvas
        settingBtn.onClick.AddListener(SettingsFlip);
        creditsBtn.onClick.AddListener(CreditsFlip);
        returnFromCredBtn.onClick.AddListener(BackToMain);
        returnFromSettBtn.onClick.AddListener(BackToMain);
        quitBtn.onClick.AddListener(QuitGame);
        howToPlayBtn.onClick.AddListener(ControlsFLip);
        returnFromHTPBtn.onClick.AddListener(BackToMain);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SettingsFlip() // to activate Settings Canvas
    {
        menuPannel.SetActive(false);
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(true);
        howToPlayPannel.SetActive(false);
    }
    private void CreditsFlip() // Activate Credits Canvas
    {
        creditsPannel.SetActive(true);
        settingsPannel.SetActive(false);
        howToPlayPannel.SetActive(false);
        menuPannel.SetActive(false);
    }
    private void BackToMain() // Go back to main menu from either panel 
    {
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(false);
        howToPlayPannel.SetActive(false);
        menuPannel.SetActive(true);
    }
    private void ControlsFLip() // Activate How to play 
    {
        creditsPannel.SetActive(false);
        settingsPannel.SetActive(false);
        menuPannel.SetActive(false);
        howToPlayPannel.SetActive(true);
    }
    private void QuitGame() // Quit Game
    {
        Application.Quit();
        #if UNITY_EDITOR
        EditorApplication.isPlaying = false;
        #endif
    }
}
