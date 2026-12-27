using System.Collections;
using UnityEngine;
using Unity.Netcode;

public class PlayerHealth : MonoBehaviour
{
    public Healthbar healthBar;
    private int _maxHealth = 100;
    private int _currentHealth;
    [SerializeField] private float invulnerabilityDuration = 1f;
    private bool isInvulnerable = false;
    void Start()
    {
        //game starts with full health
        _currentHealth = _maxHealth;
        //make sure the health slider is from the person playing
        NetworkObject networkObject = GetComponent<NetworkObject>();
        if (networkObject.IsOwner)
        {
            healthBar = FindAnyObjectByType<Healthbar>();
            healthBar.SetSliderMax(_maxHealth);
        }
    }
    public void TakeDamage(int damageAmount)
    {
        //dont get damage whenanother player is being hit
        if (!GetComponent<NetworkObject>().IsOwner) return;
        //if invulnerable -> return nothing
        if (isInvulnerable) return;
        _currentHealth -= damageAmount;
        //updating healthbar
        healthBar.SetSlider(_currentHealth);
        Debug.Log("You took damage - current health: " + _currentHealth);
        StartCoroutine(BecomeInvulnerable());
        if (_currentHealth <= 0)
        {
            Die();
        }
    }
    private IEnumerator BecomeInvulnerable()
    {
        //a "cooldown" that waits for a specefic amount of time before you can get damaged again
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;
    }
    public void Die()
    {
        Debug.Log("You died ");
    }
}