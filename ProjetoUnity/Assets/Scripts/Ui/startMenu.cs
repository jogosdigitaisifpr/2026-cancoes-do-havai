using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class startMenu : MonoBehaviour
{
    public GameObject opcoes;
    public GameObject credits;
    public GameObject[] but;
    public GameObject[] started;
    public changeColor[] coresBotoes;
    bool jogoIniciado;

    public Slider sfxSlider;
    public Slider musicSlider;

    void Start()
    {
        jogoIniciado = PlayerPrefs.GetInt("Started", 0) == 1;

        if (jogoIniciado)
        {
            foreach (GameObject objeto in but)
                objeto.SetActive(false);

            foreach (GameObject objeto in started)
                objeto.SetActive(true);
        }

        if (AudioManager.Instance != null)
        {
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.GetSFXVolume());
            musicSlider.SetValueWithoutNotify(AudioManager.Instance.GetMusicVolume());
        }
    }

    public void play()
    {
        PlayerPrefs.DeleteKey("LS");
        PlayerPrefs.SetInt("Started", 1);
        PlayerPrefs.Save();

        jogoIniciado = true;
        GameManager.startTime = DateTime.Now;

        SceneManager.LoadScene("Cutscene Fase opening");
    }

    public void Continue()
    {
        string lastScene = PlayerPrefs.GetString("LS", "Cutscene Fase opening");
        SceneManager.LoadScene(lastScene);
    }

    public void Credits()
    {
        credits.SetActive(true);
    }

    public void configs()
    {
        opcoes.SetActive(true);
        but[0].SetActive(false);
        but[1].SetActive(false);
        but[2].SetActive(false);
    }

    public void close()
    {
        if (jogoIniciado)
        {
            foreach (GameObject objeto in but)
                objeto.SetActive(false);

            foreach (GameObject objeto in started)
                objeto.SetActive(true);
        }
        else
        {
            foreach (GameObject objeto in but)
                objeto.SetActive(true);
        }

        foreach (changeColor botao in coresBotoes)
        {
            if (botao != null)
                botao.RestaurarCor();
        }

        opcoes.SetActive(false);
    }

    public void leave()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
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

    public void EasyMode(bool state)
    {
        GameManager.easyMode = !GameManager.easyMode;
        print(GameManager.easyMode);
    }

    public void SpeedrunMode(bool state)
    {
        GameManager.speedrunMode = !GameManager.speedrunMode;
    }
}
