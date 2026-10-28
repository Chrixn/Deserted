using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkManagerUI : MonoBehaviour
{
    [SerializeField] private Button serverBtn;
    [SerializeField] private Button hostBtn;
    [SerializeField] private Button clientBtn;
    private void Awake()
    {
        // () => { ... } is een lambda (naamloze functie) en tegelijk een delegate.
        // Uitleg staat in Notion: Unity > "Knoppen om te hosten en joinen".
        serverBtn.onClick.AddListener(() =>
        {
        NetworkManager.Singleton.StartServer();
        });
        hostBtn.onClick.AddListener(() =>
        {
        NetworkManager.Singleton.StartHost();
        });
        clientBtn.onClick.AddListener(() =>
        {
        NetworkManager.Singleton.StartClient();
        });
    }
}
