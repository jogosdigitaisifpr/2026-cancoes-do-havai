using UnityEngine;
using UnityEditor;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

[CustomEditor(typeof(Song))]
public class SongImporterEditor : Editor
{
    public Object midiFileAsset;

    public override void OnInspectorGUI()
    {
        // Draw the default Inspector fields (so you can still see bpm, noteSequence, etc.)
        DrawDefaultInspector();

        EditorGUILayout.Space(15);
        EditorGUILayout.LabelField("MIDI Auto-Importer", EditorStyles.boldLabel);

        // Slot to drop your .mid asset
        midiFileAsset = EditorGUILayout.ObjectField("MIDI File (.mid)", midiFileAsset, typeof(Object), false);

        if (GUILayout.Button("Import MIDI into Song Asset"))
        {
            if (midiFileAsset == null)
            {
                Debug.LogError("Please assign a .mid file first!");
                return;
            }

            Song song = (Song)target;
            string midiPath = AssetDatabase.GetAssetPath(midiFileAsset);

            var midiFile = MidiFile.Read(midiPath);
            
            TempoMap tempoMap = midiFile.GetTempoMap();
            song.bpm = Mathf.RoundToInt((float)tempoMap.GetTempoAtTime((MidiTimeSpan)0).BeatsPerMinute);

            // 3. Clear existing recorded sequence
            song.noteSequence.Clear();

            // 4. Calculate beat intervals and convert MIDI pitch to Direction
            double msPerBeat = 60.0 / song.bpm * 1000.0;
            float previousNoteBeatTime = 0f;

            foreach (var midiNote in midiFile.GetNotes())
            {
                // Calculate note start time in beats from song start
                double noteTimeInMs = midiNote.TimeAs<MetricTimeSpan>(tempoMap).TotalMilliseconds;
                float currentNoteBeatTime = (float)(noteTimeInMs / msPerBeat);

                // Calculate beat interval (beats elapsed since previous note)
                int beatsDelta = Mathf.RoundToInt(currentNoteBeatTime - previousNoteBeatTime);
                previousNoteBeatTime = currentNoteBeatTime;

                // Map MIDI pitches (0-127) modulo 4 to Direction enum (0, 1, 2, 3)
                Direction dir = (Direction)(midiNote.NoteNumber % 4);

                // Create the note using your exact constructor: new Note(beats, direction)
                song.noteSequence.Add(new Note(beatsDelta, dir));
            }

            // Save changes to ScriptableObject
            EditorUtility.SetDirty(song);
            AssetDatabase.SaveAssets();

            Debug.Log($"Successfully imported {song.noteSequence.Count} notes! Set song.bpm to {song.bpm}.");
        }
    }
}