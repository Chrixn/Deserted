using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkManagerUI : MonoBehaviour
{
    [SerializeField] private Button hostBtn;
    [SerializeField] private Button clientBtn;
    private void Awake()
    {
        // () => { ... } is een lambda (naamloze functie) en tegelijk een delegate.
        hostBtn.onClick.AddListener(() => NetworkManager.Singleton.StartHost());
        clientBtn.onClick.AddListener(() =>NetworkManager.Singleton.StartClient());
    }
}
