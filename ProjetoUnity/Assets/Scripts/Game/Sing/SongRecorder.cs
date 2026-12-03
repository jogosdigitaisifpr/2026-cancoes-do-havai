using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SongRecorder : MonoBehaviour
{
    [SerializeField] Song song;
    [SerializeField] Vector2[] directionVectors;
    [SerializeField] InputActionAsset inputActions;
    InputAction singAction;
    InputAction submitAction;
    int currentNote = 0;
    int beats = 0;
    List<Direction> directionsPressed;

    void Start()
    {
        directionsPressed = new List<Direction>();
        singAction = inputActions.FindAction("Sing");

        singAction.performed += OnSing;

        submitAction = inputActions.FindAction("Submit");

        submitAction.performed += OnSubmit;
    }
    
    void OnDetroy()
    {
        singAction.performed -= OnSing;
        submitAction.performed -= OnSubmit;
    }

    void RegisterNotes()
    {
        beats++;
        if(directionsPressed.Count == 0)
        {
            print("Beat = " + beats);
            return;
        }
        foreach(Direction direction in directionsPressed)
        {
            song.noteSequence.Add(new Note(beats, direction));
            print("Note registered: " + song.noteSequence[currentNote]);
            beats = 0;
        }
        directionsPressed = new List<Direction>();
    }

    void OnSing(InputAction.CallbackContext value)
    {
        for(int i = 0; i < 4; i++)
        {
            if(directionVectors[i] == value.ReadValue<Vector2>())
            {
                directionsPressed.Add((Direction)i);
                print(((Direction)i).ToString());
                break;
            }
        }
    }

    void OnSubmit(InputAction.CallbackContext value)
    {
        RegisterNotes();
    }
}
