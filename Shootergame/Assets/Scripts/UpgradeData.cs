using UnityEngine;

public enum Rarity { Common, Rare, Epic }

public class UpgradeData
{
    public string title;        // "DAMAGE"
    public string value;        // "+5"
    public string description;  // "Dagdag sa damage ng bala"
    public Sprite icon;
    public Rarity rarity;
    public System.Action apply; // ang mangyayari kapag pinili
}