using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    private VideoPlayer meuVideoPlayer;
    private AudioSource audioSource;
    [SerializeField] private string nextStage;
    void Start()
    {

        meuVideoPlayer = GetComponent<VideoPlayer>();
        if (meuVideoPlayer != null)
        {
            meuVideoPlayer.loopPointReached += MudarDeCena;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
            audioSource.volume = AudioManager.Instance.GetSFXVolume();
        else
            Debug.LogWarning("Missing audio source on cutscene object!");
    }

    void MudarDeCena(VideoPlayer vp)
    {
        // Garante que o nome da cena foi preenchido
        if (!string.IsNullOrEmpty(nextStage))
        {
            SceneManager.LoadScene(nextStage);
        }
        else
        {
            Debug.LogWarning("Por favor, digite o nome da próxima cena no Inspector!");
        }
    }

    void OnDestroy()
    {
        if (meuVideoPlayer != null)
        {
            meuVideoPlayer.loopPointReached -= MudarDeCena;
        }
    }
}
