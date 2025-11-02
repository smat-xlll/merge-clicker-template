using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Mob", menuName = "Game/Mob")]
public class MobData : ScriptableObject 
{
    [SerializeField] private string id = "";
    [SerializeField] private Sprite sprite;
    [SerializeField] private int earnAmount = 1;
    [SerializeField] private string displayName;
    [SerializeField] private string videoName;
    [SerializeField] private AudioClip videoSound;

    public string Id => id;
    public string VideoName => videoName;
    public AudioClip VideoSound => videoSound;
    public Sprite Sprite => sprite;
    public int EarnAmount => earnAmount;
    public string Name => displayName;
}
