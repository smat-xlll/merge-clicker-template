using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class Call : Page
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private float speedStep = 0.25f;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private AudioSource audioSource;

    private float minSpeed = 0.25f, maxSpeed = 3.0f;
    private AudioClip videoSound;
    private MobControl mobControl;


    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }
    public void Init(MobControl mobControl)
    {
        this.mobControl = mobControl;
    }


    public override void Close()
    {
        base.Close();
        OnEndButtonClicked();
    }
    public override void Open()
    {
        base.Open();
        OnPlayButtonClicked();
    }

    public void OnPlayButtonClicked()
    {
        MobData maxOpenedMob = mobControl.MaxOpenedMob;

        if (maxOpenedMob == null)
        {
            LogError("Selected character == null");
            return;
        }
        SetMobData(maxOpenedMob);
        videoPlayer.Play();
        PlaySound(videoSound);
    }
    public void OnEndButtonClicked()
    {
        StopSound(videoSound);
    }
    public void SpeedUpVideo()
    {
        float speed = Mathf.Clamp(videoPlayer.playbackSpeed + speedStep, minSpeed, maxSpeed);
        videoPlayer.playbackSpeed = speed;
        ChangeSoundSpeed(speed);

        speedText.text = videoPlayer.playbackSpeed.ToString() + "x";
    }
    public void SlowDownVideo()
    {
        float speed = Mathf.Clamp(videoPlayer.playbackSpeed - speedStep, minSpeed, maxSpeed);
        videoPlayer.playbackSpeed = speed;
        speedText.text = videoPlayer.playbackSpeed.ToString() + "x";
        ChangeSoundSpeed(speed);
    }



    private void SetMobData(MobData mobData)
    {
        if (mobData == null) LogWarning("Selected character == null");
        string path = Path.Combine(Application.streamingAssetsPath, mobData.VideoName);
        videoSound = mobData.VideoSound;
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = path;
    }
    private void PlaySound(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }
    private void StopSound(AudioClip clip)
    {
        audioSource.Stop();
    }
    private void ChangeSoundSpeed(float speed)
    {
        audioSource.pitch = speed;
    }



    private void LogWarning(object message) => Debug.LogWarning("[Call] " + message);
    private void LogError(object message) => Debug.LogError("[Call] " + message);
}
