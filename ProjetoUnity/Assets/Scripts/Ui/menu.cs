using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public tutorialLetters tutorial;
    [HideInInspector] public bool isPaused = false;
    public GameObject[] botao;
    public GameObject pausado;
    public string lastScene;
    public GameObject[] ativadores;

    public Slider sfxSlider;
    public Slider musicSlider;

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.GetSFXVolume());
            musicSlider.SetValueWithoutNotify(AudioManager.Instance.GetMusicVolume());
        }
    }

    void takeScene() {
                
        lastScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LS", lastScene);
        PlayerPrefs.Save();
    }
    

    public void LoadMenu() {
        takeScene();
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    void analyse() {
        if(tutorial.view || tutorial.move || tutorial.jump) {
            
        }
    }
    public void pausar()
    {
        botao[0].SetActive(false);
        botao[1].SetActive(true);
        botao[2].SetActive(true);
        Time.timeScale = 0;
        ativadores[0].SetActive(false);
        ativadores[1].SetActive(false);
        ativadores[2].SetActive(false);

    }

    
    public void opcoes()
    {
        botao[3].SetActive(true);
    }

    public void closeOpt() {
        botao[3].SetActive(false);
    }

    public void fechar()
    {
        botao[0].SetActive(true);
        botao[1].SetActive(false);
        botao[2].SetActive(false);
        Time.timeScale = 1;
        ativadores[0].SetActive(true);
        ativadores[1].SetActive(true);
        ativadores[2].SetActive(true);

    }



    public void restart() {
        string cenaAtual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(cenaAtual);
        fechar();
        closeOpt();
    }

    public void ChangeSfxVolume(float sliderValue)
    {
        Debug.Log(sliderValue);
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(sliderValue);
        else
            Debug.LogWarning("AudioManager.Instance is NULL! Make sure AudioManager is in the scene.");
    }

    public void ChangeMusicVolume(float sliderValue)
    {
        Debug.Log(sliderValue);
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(sliderValue);
        else
            Debug.LogWarning("AudioManager.Instance is NULL! Make sure AudioManager is in the scene.");
    }
}