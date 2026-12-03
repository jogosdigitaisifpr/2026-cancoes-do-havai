using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    left,
    up,
    down,
    right
}
[System.Serializable]
public struct Note
{   
    public Note(float _beatInterval, Direction _direction)
    {
        beatInterval = _beatInterval;
        direction = _direction;
    }
    public float beatInterval;
    public Direction direction;
}

[CreateAssetMenu(fileName = "Song", menuName = "Scriptable Objects/Song")]
public class Song : ScriptableObject
{
    public int bpm;
    public bool versus;
    public int mistakeFromOponent;
    public List<Note> noteSequence;
}