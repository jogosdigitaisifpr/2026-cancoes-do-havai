using UnityEngine;
using FMODUnity;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private FMODEvents fmodEvents;
    public FMODEvents Events => fmodEvents;

    // VCAs (para alteração de volume)
    public FMOD.Studio.VCA sfx;

    public FMOD.Studio.VCA music;

    // Snapshots
    private FMOD.Studio.EventInstance healthSnapshotInstance;

    public float initialSfxVolume = 1;
    public float initialMusicVolume = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Mais de um AudioManager na cena"); // No geral ele vai sempre dar esse aviso, pois na cena haverá um AudioManager de backup para caso você comece direto em uma cena que não seja a primeira fase
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfx = RuntimeManager.GetVCA(Events.sfxVCA);
        music = RuntimeManager.GetVCA(Events.musicVCA);
    }

    void Start()
    {
        InitializeSnapshot();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetMusicVolume(initialMusicVolume);
        SetSFXVolume(initialSfxVolume);
        InitializeSnapshot();

        switch (scene.name)
        {
            case "FirstLevel":
                RuntimeManager.StudioSystem.setParameterByName(fmodEvents.kauaiFrequency, 0.6f);
                break;

            case "SecondLevel":
                RuntimeManager.StudioSystem.setParameterByName(fmodEvents.kauaiFrequency, 0.4f);
                break;

            case "ThirdLevel":
                RuntimeManager.StudioSystem.setParameterByName(fmodEvents.kauaiFrequency, 0.2f);
                break;

            case "ForthLevel":
                RuntimeManager.StudioSystem.setParameterByName(fmodEvents.kauaiFrequency, 0.05f);
                break;
        }
    }

    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public void SetSFXVolume(float volume)
    {
        initialSfxVolume = volume;
        sfx.setVolume(volume);
    }

    public void SetMusicVolume(float volume)
    {
        initialMusicVolume = volume;
        music.setVolume(volume);
    }


    public float GetSFXVolume()
    {
        sfx.getVolume(out float volume);
        return volume;
    }

    public float GetMusicVolume()
    {
        music.getVolume(out float volume);
        return volume;
    }

    private void InitializeSnapshot()
    {
        if (!healthSnapshotInstance.isValid())
        {
            healthSnapshotInstance = RuntimeManager.CreateInstance(fmodEvents.healthSnapshotRef);
            healthSnapshotInstance.start();
        }
        else
        {
            healthSnapshotInstance.start(); 
        }
    }

    private void OnDestroy()
    {
        if (healthSnapshotInstance.isValid())
        {
            healthSnapshotInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            healthSnapshotInstance.release();
        }
    }
}
