using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SingManager : MonoBehaviour
{
    [Header("Versus Settngs")]
    [SerializeField] bool versusOnly = false;
    [SerializeField] SingManager otherManager;
    [Header("Events")]
    [SerializeField] UnityEvent OnSongSucess;
    [SerializeField] UnityEvent OnSongFail;
    [SerializeField] UnityEvent OnStartSong;
    [SerializeField] UnityEvent OnEndSong;
    [SerializeField] UnityEvent OnNoteFail;

    
    [Header("Sing Values")]
    [SerializeField] float[] spawnXs;
    [SerializeField] float spawnY = .1f;
    [SerializeField] float distanceBetweenNotes = .20f;
    [SerializeField] float spawnInterval = .3f;
    [SerializeField] float startProgress = 30;
    [SerializeField] float sucessPoints = 3;
    [SerializeField] float missPoints = 15;
    [SerializeField] float sucessMagin = .4f;
    [SerializeField] float hitLineDistanceToBorder = 85;
    [SerializeField] float parentScaleVersus = .7f;
    [SerializeField] Sprite[] noteSprites;
    [SerializeField] Vector2[] hitDirection;
    [SerializeField] InputActionReference[] singActions;

    [Header("Objects")]
    [SerializeField] GameObject musicNote;
    [SerializeField] RectTransform noteParent;
    [SerializeField] RectTransform[] singIcons;
    [SerializeField] GameObject singSystemObject;
    [SerializeField] Slider progressSlider;
    [SerializeField] RectTransform canvas;
    [SerializeField] RectTransform limit;
    [SerializeField] RectTransform hitLine;
    [SerializeField] DeviceAdapter deviceAdapter;
    [Header("Input")]
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] int GameMapId = 0;
    [SerializeField] int UIMapId = 1;


    public MonoBehaviour caller;
    public List<RectTransform> spawnPool;
    bool setUp = false;

    public float progress  { get; private set; } = 30;
    public Song song;
    float beatSeconds;
    int noteIndex = 0;
    int playerNoteNumParam = 0;
    int npcNoteNumParam = 0;
    int misses = 0;
    SingIcon[] singIconScripts;

    EventInstance birdSongSFX;
    EventInstance npcSongSFX;
    EventInstance missNoteSFX;


    void Start()
    {
        spawnPool = new List<RectTransform>();
    }

    public void RegisterCaller(MonoBehaviour script)
    {
        caller = script;
    }


    public void StartSong(Song nextSong)
    {
        OnStartSong.Invoke();
        playerNoteNumParam = 0;
        npcNoteNumParam = 0;

        song = nextSong;
        progress = startProgress;
        progressSlider.value = progress/100;
        beatSeconds = GameManager.easyMode ? 60/(float)(song.bpm*0.66f) : 60/(float)song.bpm;
        noteIndex = 0;
        misses = 0;
        singSystemObject.SetActive(true);
        
        if(!setUp)
        {
            SetUpPositions();
            setUp = true;
        }

        singSystemObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                song.versus ? (canvas.rect.width/4 * (versusOnly ? 1 : -1)) : 0, 
                0);
        singSystemObject.transform.localScale = Vector3.one * (song.versus ? parentScaleVersus : 1) * (deviceAdapter.isMobile ? .8f : 1);

        inputActions.actionMaps[GameMapId].Disable();
        inputActions.actionMaps[UIMapId].Enable();

        Invoke("PlayNote", 5);
        if(song.versus && !versusOnly)
            otherManager.StartSong(song);
    }

    void SetUpPositions()
    {
        float parallelAxis = limit.rect.width;
        float movementAxis = limit.rect.height;

        Vector2 parentPosition = /*deviceAdapter.isMobile ?*/ new Vector2(0, -movementAxis/2 + hitLineDistanceToBorder) 
                                                        /*: new Vector2(-parallelAxis/2 + hitLineDistanceToBorder, 0)*/;
        noteParent.anchoredPosition = parentPosition;
        /*if(!deviceAdapter.isMobile)
        {
            noteParent.eulerAngles = new Vector3(0, 0, -90);
        }*/

        float iconParallel = /*deviceAdapter.isMobile ?*/ parallelAxis /*: movementAxis*/;
        for(int i = 0; i < 4; i++)
        {
            singIcons[i].anchoredPosition = new Vector2((-iconParallel/2) + (spawnXs[i] * iconParallel), 0);
            singIcons[i].eulerAngles = Vector3.zero;
        }
        hitLine.sizeDelta = new Vector2(/*deviceAdapter.isMobile ?*/ parallelAxis /*: movementAxis*/, 10);

        if(versusOnly)
        {
            singIconScripts = new SingIcon[4];
            for(int i = 0; i < singIcons.Length; i++)
            {
                singIconScripts[i] = singIcons[i].GetComponent<SingIcon>();
            }
        }
    }

    void PlayNote()
    {
        if(playerNoteNumParam+1 >= song.noteSequence.Count ) playerNoteNumParam = 0;
        if(npcNoteNumParam+1 >= song.noteSequence.Count ) npcNoteNumParam = 0;

        Note note = song.noteSequence[noteIndex];

        RectTransform noteTransform;
        if(spawnPool.Count == 0)
        {
            noteTransform = Instantiate(musicNote, noteParent).GetComponent<RectTransform>();
        }
        else
        {
            noteTransform = spawnPool[spawnPool.Count-1];
            noteTransform.gameObject.SetActive(true);
            spawnPool.RemoveAt(spawnPool.Count-1);
        }
        SetupNote(noteTransform, (int)note.direction);

        if(noteIndex+1 == song.noteSequence.Count)
        {
            //conta pra ver quanto tempo demora pra atravessar a tela
            Invoke("EndSong", 1 + (1 - spawnY) * beatSeconds / distanceBetweenNotes * (deviceAdapter.isMobile ? 1 : 2));
            return; 
        }
        noteIndex++;

        if(song.noteSequence[noteIndex].beatInterval == 0)
        {
            PlayNote();
            return;
        }

        Invoke("PlayNote", beatSeconds * song.noteSequence[noteIndex].beatInterval);
    }


    void SetupNote(RectTransform note, int index)
    {
        //inverter para adaptar pra mobile
        float parallelAxis = limit.rect.width;
        float movementAxis = limit.rect.height;

        /*if(!deviceAdapter.isMobile)
        {
            movementAxis += parallelAxis;
            parallelAxis = movementAxis - parallelAxis;
            movementAxis -= parallelAxis;
        }*/

        Vector2 position = new Vector2((-parallelAxis/2) + (spawnXs[index] * parallelAxis), 
                                        movementAxis - spawnY * movementAxis * limit.transform.localScale.x);
        
        note.anchoredPosition = position;

        MusicNote noteScript = note.gameObject.GetComponent<MusicNote>();
        noteScript.direction = hitDirection[index];
        if(!versusOnly)
            noteScript.singAction = singActions[index];
        noteScript.singManager = this;
        /*if(!deviceAdapter.isMobile)
        {
            noteScript.transform.eulerAngles = Vector3.zero;
        }*/

        noteScript.image.sprite = noteSprites[index];
        noteScript.autoPlay = versusOnly;
        if(versusOnly)
        {
            bool miss = Random.Range(0, 1f) <= ((song.mistakeFromOponent - misses)/(float)(song.noteSequence.Count - noteIndex));
            if(miss)
                misses++;
            noteScript.miss = miss;
        }

        //ternario para adaptar pra mobile
        //print(-movementAxis/2 + "  " + noteParent.anchoredPosition.y);
        noteScript.targetPosition = new Vector2(position.x, -(spawnY * movementAxis * limit.localScale.x));
        //calculei essa equacao pra distancia ser constante independente do bpm, na pratica aumenta a velocidade
        noteScript.timeToCrossScreen = (1 - spawnY) * beatSeconds / distanceBetweenNotes * (deviceAdapter.isMobile ? 1 : 2);

        noteScript.isMobile = deviceAdapter.isMobile;

        noteScript.enabled = true;
    }

    void EndSong()
    {
        OnEndSong.Invoke();
        print("Song Over");
        if(!song.versus)
        {
            if(progress > 40)
            {
                OnSongSucess.Invoke();
                caller.Invoke("OnSucess", 0);
            }
            else
            {
                OnSongFail.Invoke();
                caller.Invoke("OnFail", 0);
            }
        }
        else if(!versusOnly)
        {
            if(progress > otherManager.progress)
            {
                OnSongSucess.Invoke();
                caller.Invoke("OnSucess", 0);
            }
            else
            {
                OnSongFail.Invoke();
                caller.Invoke("OnFail", 0);
            }
        }
        inputActions.actionMaps[GameMapId].Enable();
        inputActions.actionMaps[UIMapId].Disable();
        singSystemObject.SetActive(false);
    }

    public void RecieveResult(RectTransform note, bool sucess)
    {
        progress = Mathf.Clamp(progress + (sucess? sucessPoints : -missPoints), 0, 100); 
        progressSlider.value = progress/100;
        note.GetComponent<MusicNote>().enabled = false;
        spawnPool.Add(note);
        if(!sucess)
            OnNoteFail.Invoke();
        if (!versusOnly)
        {
            if (sucess)
            {
                birdSongSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.birdSong);
                birdSongSFX.setParameterByName(AudioManager.Instance.Events.playerNoteIndexParam, playerNoteNumParam);
                birdSongSFX.start();
                birdSongSFX.release();
            }
            else
            {
                missNoteSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.missNote);
                missNoteSFX.start();
                missNoteSFX.release();
            }
            playerNoteNumParam++; 
        }
        else
        {
            if (sucess)
            {
                npcSongSFX = RuntimeManager.CreateInstance(AudioManager.Instance.Events.npcSong);
                npcSongSFX.setParameterByName(AudioManager.Instance.Events.npcNoteIndexParam, npcNoteNumParam);
                npcSongSFX.start();
                npcSongSFX.release();                
            }
            npcNoteNumParam++; 
        }

        
    }
    public void RecieveResult(RectTransform note, bool sucess, Vector2 direction)
    {
        RecieveResult(note, sucess);
        if(!sucess)
            return;
        if(versusOnly)
        {
            for(int i = 0; i < hitDirection.Length; i++)
            {
                if(direction == hitDirection[i])
                {
                    singIconScripts[i].SimulateSing();
                }
            }
        }
    }
}
