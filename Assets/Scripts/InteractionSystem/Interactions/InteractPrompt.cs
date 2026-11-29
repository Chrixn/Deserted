using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    // Drag the text object here (the child that shows "Press E to interact")
    public GameObject promptText;

    public void SetVisible(bool visible)
    {
        promptText.SetActive(visible);
    }
}