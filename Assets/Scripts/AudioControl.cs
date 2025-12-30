using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioControl : MonoBehaviour
{
    private bool isMuted;
    private const string Muted = "Muted";
    private AudioSource ThisSource;
    void Start()
    {
        isMuted = PlayerPrefs.GetInt(Muted, 0) == 1;
        ThisSource = GetComponent<AudioSource>();
        ApplyChanges();
    }

    public void ChangeMuted()
    {
        isMuted = !isMuted;

        PlayerPrefs.SetInt(Muted, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyChanges();

    }

    private void ApplyChanges()
    {
        ThisSource.mute = isMuted;
    }
}
