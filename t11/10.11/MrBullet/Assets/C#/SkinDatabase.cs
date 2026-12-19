using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SkinParts
{
    public string suitId; // Trùng khớp 100% với suitId trong SuitSelectorUI
    public Sprite head;
    public Sprite torso;
    public Sprite upperArmL;
    public Sprite lowerArmL;
    public Sprite upperArmR;
    public Sprite lowerArmR;
    public Sprite upperLegL;
    public Sprite lowerLegL;
    public Sprite upperLegR;
    public Sprite lowerLegR;
}

[CreateAssetMenu(fileName = "SkinDatabase", menuName = "Game/Skin Database")]
public class SkinDatabase : ScriptableObject
{
    public List<SkinParts> skins = new List<SkinParts>();

    public SkinParts FindById(string suitId)
    {
        if (string.IsNullOrEmpty(suitId)) return null;

        for (int i = 0; i < skins.Count; i++)
        {
            if (skins[i] != null && skins[i].suitId == suitId)
            {
                return skins[i];
            }
        }
        return null;
    }
}