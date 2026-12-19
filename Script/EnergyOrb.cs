using UnityEngine;

public class EnergyOrb : MonoBehaviour
{
    [SerializeField] private float EnergyPoint = 100f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerEnergy energy = collision.GetComponent<PlayerEnergy>();
            if (energy != null)
            {
                energy.AddEnergy(EnergyPoint);
            }
            AudioManager.Instance.PlayEnergySound();
            Destroy(gameObject);
        }
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
