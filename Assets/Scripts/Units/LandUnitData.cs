using UnityEngine;

[CreateAssetMenu(fileName = "LandUnitData", menuName = "Scriptable Objects/LandUnitData")]
public class LandUnitData : ScriptableObject
{
    public string unitName;
    public LandUnitType landUnitType;
    public int strength;
    public int movePointMax;
    public int visualRange;
    public Sprite unitIcon;
    public bool armed;
    public bool hasMusket;
    public bool hasHorse;
<<<<<<< HEAD
    public int price;
=======
>>>>>>> parent of 9e7bc3e (update  new edition)
}
