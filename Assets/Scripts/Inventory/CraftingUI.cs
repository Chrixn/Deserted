using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    // the player's inventory, used to craft
    public Inventory inventory;
    // all recipes that get a button in the menu
    public Recipe[] recipes;
    // the button prefab that is copied once per recipe
    public GameObject recipeButtonPrefab;
    // the object the buttons are placed under 
    public Transform buttonParent;

    void Start()
    {
        // make one button for every recipe
        foreach (Recipe recipe in recipes)
        {
            // copy the prefab and place the copy under the panel
            GameObject buttonObject = Instantiate(recipeButtonPrefab, buttonParent);
            // build the label: first the result name, then every ingredient
            string label = recipe.resultItem.itemName + ": ";
            for (int i = 0; i < recipe.ingredients.Length; i++)
            {
                Ingredient ingredient = recipe.ingredients[i];
                // add "amount name", for example "2 Stone"
                label += ingredient.amount + " " + ingredient.item.itemName;
                // put a plus between the ingredients, but not after the last one
                if (i < recipe.ingredients.Length - 1)
                {
                    label += " + ";
                }
            }
            // show the finished text on the button
            buttonObject.GetComponentInChildren<TextMeshProUGUI>().text = label;
            Button button = buttonObject.GetComponent<Button>();
            // when this button is clicked, try to craft its own recipe
            button.onClick.AddListener(() => { inventory.TryCraft(recipe); });
        }
    }
}