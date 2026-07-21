using UnityEngine;

[CreateAssetMenu]
public class Ingredients : ScriptableObject
{

    public string itemName;
    [TextArea ]
    public string itemDescription;
    public Sprite itemIcon;
    public float itemCount;


}
