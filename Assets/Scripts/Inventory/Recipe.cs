using UnityEngine;

[System.Serializable] // makes it show up in the inspector
public class Ingredient
{
    public ItemSO item; //the item that got added
    public int amount; // the amount
}
[CreateAssetMenu(fileName = "Recipe", menuName = "NewRecipe")]
public class Recipe : ScriptableObject
{
    public Ingredient[] ingredients; // everything you need
    public ItemSO resultItem;        // what you get
    public int resultAmount = 1;     // how many you get
}