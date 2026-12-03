using FMODUnity;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/FMOD Events")]
public class FMODEvents : ScriptableObject
{
    [field: Header("Events")]
    [field: Header("Ambience")]
    [field: SerializeField] public EventReference forestDay { get; private set; }

    [field: Header("Character")]
    [field: SerializeField] public EventReference footsteps { get; private set; }
    [field: SerializeField] public EventReference jump { get; private set; }
    [field: SerializeField] public EventReference birdSong { get; private set; }
    [field: SerializeField] public EventReference npcSong { get; private set; }
    [field: SerializeField] public EventReference squeak { get; private set; }
    [field: SerializeField] public EventReference ratScratch { get; private set; }

    [field: Header("Caio")]
    [field: SerializeField] public EventReference fly { get; private set; }
    [field: SerializeField] public EventReference birdDamage { get; private set; }
    [field: SerializeField] public EventReference drinkFlower { get; private set; }
    [field: SerializeField] public EventReference grabHerb { get; private set; }
    [field: SerializeField] public EventReference heartbeat { get; private set; }
    [field: SerializeField] public EventReference glide { get; private set; }
    [field: SerializeField] public EventReference vegetation { get; private set; }
    [field: SerializeField] public EventReference respawn { get; private set; }
    [field: SerializeField] public EventReference putEgg { get; private set; }

    [field: Header("Cat")]
    [field: SerializeField] public EventReference meow { get; private set; }

    [field: Header("Environment")]
    [field: SerializeField] public EventReference otherKauai { get; private set; }
    [field: SerializeField] public EventReference wind { get; private set; }
    [field: SerializeField] public EventReference windMovement { get; private set; }

    [field: Header("Music")]
    [field: SerializeField] public EventReference forestTheme { get; private set; }
    [field: SerializeField] public EventReference level2Theme { get; private set; }
    [field: SerializeField] public EventReference level3Theme { get; private set; }
    [field: SerializeField] public EventReference level5Theme { get; private set; }


    [field: Header("UI")]
    [field: SerializeField] public EventReference gameOver { get; private set; }
    [field: SerializeField] public EventReference missNote { get; private set; }

    [field: Header("Parameters")]
    [field: SerializeField] public string isSmall { get; private set; }
    [field: SerializeField] public string kauaiFrequency { get; private set; }
    [field: SerializeField] public string material { get; private set; }
    [field: SerializeField] public string onChase { get; private set; }
    [field: SerializeField] public string randomAhdsr { get; private set; }
    [field: SerializeField] public string is2d { get; private set; }
    [field: SerializeField] public string damage { get; private set; }
    [field: SerializeField] public string playerNoteIndexParam { get; private set; }
    [field: SerializeField] public string npcNoteIndexParam { get; private set; }
    [field: SerializeField] public string volume { get; private set; }

    [field: Header("VCAs")]
    [field: SerializeField] public string sfxVCA { get; private set; }
    [field: SerializeField] public string musicVCA { get; private set; }
    [field: SerializeField] public string ambienceVCA { get; private set; }

    [field: Header("Snapshots")]
    [field: SerializeField] public string healthSnapshotRef { get; private set; }



    public enum MaterialType{
        grass, // 0
        sand,  // 1
        ashes, // 2
        dirt,  // 3
        wood,  // 4
        straw  // 5
    }
}
