using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PausableSong : MonoBehaviour
{
    EventInstance levle2ThemeMX;
    EventInstance levle3ThemeMX;
    EventInstance levle5ThemeMX;
    float volumeParam;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        levle2ThemeMX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        levle3ThemeMX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        levle5ThemeMX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.onChase, 0);
        RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.damage, 0);
        switch (scene.name)
        {
            case "SecondLevel":
                levle2ThemeMX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.level2Theme);
                levle2ThemeMX.start();
                break;
            case "ThirdLevel":
                levle3ThemeMX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.level3Theme);
                levle3ThemeMX.start();
                break;
            case "FifthLevel":
                levle5ThemeMX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.level5Theme);
                levle5ThemeMX.start();
                break;
        }
    }

    public void PauseSong()
    {
        StartCoroutine(LerpThroughVolume(1f, 2f, true));
    }

    public void ResumeSong()
    {
        StartCoroutine(LerpThroughVolume(0f, 2f, false));
    }

    IEnumerator LerpThroughVolume(float targetVal, float duration, bool isPausing)
    {
        if (!isPausing) levle2ThemeMX.setPaused(isPausing);
        if (!isPausing) levle3ThemeMX.setPaused(isPausing);
        if (!isPausing) levle5ThemeMX.setPaused(isPausing);


        float startVal = volumeParam;
        float timeElapsed = 0;
        
        while (timeElapsed < duration)
        {
            float t = timeElapsed/duration;
            volumeParam = Mathf.Lerp(startVal, targetVal, t);
            levle2ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);
            levle3ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);
            levle5ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        volumeParam = targetVal;
        levle2ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);
        levle3ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);
        levle5ThemeMX.setParameterByName(AudioManager.Instance.Events.volume, volumeParam);

        levle2ThemeMX.setPaused(isPausing);
        levle3ThemeMX.setPaused(isPausing);
        levle5ThemeMX.setPaused(isPausing);
    }
}
