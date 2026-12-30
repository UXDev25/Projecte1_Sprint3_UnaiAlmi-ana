using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "SkinData", menuName = "Scriptable Objects/SkinData")]
public class SkinData : ScriptableObject
{
    public Character Character {get; set;}
    public GameObject skinButtonPrefab { get; set; }
    public GameObject skinPrefab;
    public string skinName;
    public Sprite skinImage;
}
