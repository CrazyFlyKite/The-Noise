using UnityEngine;

[DisallowMultipleComponent]
public class AudioLoudnessDetection : MonoBehaviour
{
    [SerializeField] private int sampleWindow = 64;
    private AudioClip microphoneClip;

    private void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            string microphoneName = Microphone.devices[0];
            MicrophoneToAudioClip(microphoneName);
        }
        else
            Debug.LogError("No microphone available.");
    }

    private void MicrophoneToAudioClip(string microphoneName)
    {
        microphoneClip = Microphone.Start(microphoneName, true, 20, AudioSettings.outputSampleRate);
    }

    public float GetLoudnessFromMicrophone()
    {
        return GetLoudnessFromAudioClip(Microphone.GetPosition(Microphone.devices[0]), microphoneClip);
    }

    public float GetLoudnessFromAudioClip(int clipPosition, AudioClip clip)
    {
        int startPosition = clipPosition - sampleWindow;

        if (startPosition < 0)
            return 0f;

        float[] waveData = new float[sampleWindow];
        clip.GetData(waveData, startPosition);

        float totalLoudness = 0f;

        for (int i = 0; i < sampleWindow; i++)
            totalLoudness += Mathf.Abs(waveData[i]);

        return totalLoudness / sampleWindow;
    }
}

/*
 * Don't need to change anything here!
 * Any changes can make lots of errors.
*/
