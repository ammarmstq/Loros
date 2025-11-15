using UnityEngine;

[CreateAssetMenu(fileName = "EnemySO", menuName = "Scriptable Objects/EnemySO")]
public class EnemySO : ScriptableObject
{
    public string enemyID;
    public Sprite enemySprite;
    public string enemyName;
    public string attackID1;
    public string attackID2;
    public string attackID3;
    public string attackID4;
}
