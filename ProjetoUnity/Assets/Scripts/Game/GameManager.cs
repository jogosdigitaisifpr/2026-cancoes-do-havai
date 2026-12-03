using System;
using FMODUnity;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    InputAction pause;

    [Header("Level")]
    public bool startEasy;
    public int currentLevel;
    public int currentObjective;
    public int objectiveCounter;
    public bool disableCounter;
    [SerializeField] Objectives.levelObjectives startObjective;
    [SerializeField] int objectiveRequirement;
    [SerializeField] int requirementIndex;
    [Header("Display")]
    [SerializeField] TMP_Text displayObjective;
    [SerializeField] TMP_Text displayCounter;
    [SerializeField] TMP_Text displayMaxCounter;
    [SerializeField] GameObject pauseObj;
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] Color completedColor;
    [SerializeField] UnityEvent OnObjectiveCompleted;
    [SerializeField] DeviceAdapter DevAdapt;
    [SerializeField] Menu menu;

    public bool paused;
    private InputActionMap playerMap;
    private InputActionMap UIMap;
    public static bool easyMode = false;
    public static bool speedrunMode;
    public static DateTime startTime = DateTime.MinValue;
    public static string finalTimerText;
    
    private GameManager() { }
    private static GameManager _instance;

    public static GameManager GetInstance()
    {
        if (_instance == null)
        {
            print("Nenhum GameManager econtrado!");
        }
        return _instance;
    }

    void Awake()
    {
        pause = inputActions.FindAction("Pause");

        pause.performed += Pause;
        _instance = this;
        //menu = GameObject.FindGameObjectWithTag("menu").GetComponent<Menu>();
        if(startEasy)
            easyMode = true;
    }

    void OnDestroy()
    {
        pause.performed -= Pause;
    }

    void Start()
    {

        currentObjective = (int)startObjective;
        displayMaxCounter.text = objectiveRequirement.ToString();
        playerMap = inputActions.FindActionMap("Player");
        UIMap = inputActions.FindActionMap("UI");
        playerMap.Enable();
        UIMap.Disable();
        if(disableCounter)
        {
            displayCounter.gameObject.SetActive(false);
        }

        UpdateDisplay();
    }

    public void IncreaseObjectiveCounter()
    {
        if (((currentLevel == 1) && (currentObjective == (int)Objectives.levelObjectives.drinkFlowers))||((currentLevel == 4) && (currentObjective == (int)Objectives.levelObjectives.getHerbs)))
        {
            objectiveCounter++;
            if (objectiveCounter >= objectiveRequirement)
            {
                // deixa pra ChangeChaseState e "cutscene" do gato
                ChangeChaseState(true);
                OnObjectiveCompleted.Invoke();
                displayCounter.color = completedColor;
                displayMaxCounter.color = completedColor;
                advanceObjective();
            }
        }
    }
    public void advanceObjective()
    {
        currentObjective++;
        //print(Objectives.levelDescriptions[currentLevel].Length + " " + ((int)currentObjective - currentLevel * 100) + 1);
        if(Objectives.levelDescriptions[currentLevel].Length == (int)currentObjective - currentLevel * 100 + 1)
        {
            OnObjectiveCompleted.Invoke();
        }
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        displayObjective.text = Objectives.levelDescriptions[currentLevel][(int)currentObjective - currentLevel * 100];
        if(!disableCounter)
            displayCounter.text = objectiveCounter.ToString();
    }

    void Pause(InputAction.CallbackContext value)
    {
        paused = !paused;
        if (paused)
        {
            menu.pausar();
            //playerMap.Disable();
            //UIMap.Enable();
            return;
        } else {
            menu.fechar();
        }
        //inputActions.FindActionMap("Player").Enable();
        //inputActions.FindActionMap("UI").Disable();
    }

    public void ChangeChaseState(bool state)
    {
        Debug.Log("Chase Sequence");
        int chaseVal = state ? 1 : 0;
        RuntimeManager.StudioSystem.setParameterByName(AudioManager.Instance.Events.onChase, chaseVal);
    }
}
