using UnityEngine;

public class SoundSFX : MonoBehaviour
{
    [SerializeField]
    private AudioClip _clickNodeAudio;
    [SerializeField]
    private AudioClip _dragNodeAudio;

    [SerializeField] private float _clickNodeVolume = 0.5f;
    [SerializeField] private float _dragNodeVolume = 1.0f;

    private AudioSource _audio;

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
    }

    public void OnNodeClick()
    {
        _audio.PlayOneShot(_clickNodeAudio, _clickNodeVolume);
    }

    public void OnNodeMove()
    {
        _audio.PlayOneShot(_dragNodeAudio, _dragNodeVolume);
    }
}
