using UnityEngine;

[CreateAssetMenu(fileName = "AudioArrayObject", menuName = "Audio/AudioArrayObject")]
public class AudioArrayObject : ScriptableObject
{
    public AudioClip[] audioClips;

    public void PlayRandomAudioClip(Transform transform, float volume = 1f)
    {
        if (audioClips.Length == 0)
        {
            Debug.LogWarning("AudioArrayObject: No audio clips available.");
            return;
        }
        int randomIndex = Random.Range(0, audioClips.Length);
        AudioClip selectedClip = audioClips[randomIndex];
        SoundFXManager.Instance.PlaySoundFXClip(selectedClip, transform, volume);
    }
}
