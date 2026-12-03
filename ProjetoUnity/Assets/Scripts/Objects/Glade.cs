using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Glade : MonoBehaviour
{
    [SerializeField] float fadeDuration = 3;
    [SerializeField] Image fadeImage;
    bool reset = false;
    bool endgame = false;

    public void EndLevel()
    {
        StartCoroutine(FadeOut());
    }
    public void ResetLevel()
    {
        reset = true;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float timer = 0f;
        
        float startSFXVolume;
        float startMusicVolume;
        AudioManager.Instance.sfx.getVolume(out startSFXVolume);
        AudioManager.Instance.music.getVolume(out startMusicVolume);

        float targetVolume = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            Color color = fadeImage.color;
            color.a = Mathf.Clamp01(timer / fadeDuration);
            fadeImage.color = color;

            AudioManager.Instance.SetMusicVolume(Mathf.Lerp(startMusicVolume, targetVolume, timer/fadeDuration));
            AudioManager.Instance.SetSFXVolume(Mathf.Lerp(startSFXVolume, targetVolume, timer / fadeDuration));

            yield return null;
        }
        AudioManager.Instance.SetMusicVolume(targetVolume);
        AudioManager.Instance.SetSFXVolume(targetVolume);

        AudioManager.Instance.initialMusicVolume = startMusicVolume;
        AudioManager.Instance.initialSfxVolume = startSFXVolume;

        yield return new WaitForSeconds(0.2f);
        
        if(endgame)
        {
            endgame = false;
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex + (reset ? 0 : 1)
            );
        }
        
    }
}
