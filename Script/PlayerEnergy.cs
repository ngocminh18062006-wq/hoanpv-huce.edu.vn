using UnityEngine;
using UnityEngine.UI;
public class PlayerEnergy : MonoBehaviour
{
    [SerializeField] private float MaxEnergy = 100f;
    private float currentEnergy;
    [SerializeField] private Image Energybar;
    public void AddEnergy(float value)
    {
        currentEnergy += value;
        currentEnergy = Mathf.Min(currentEnergy, MaxEnergy);
        Energybar.fillAmount = currentEnergy / MaxEnergy;
        if (currentEnergy >= MaxEnergy)
        {
            levelUp();
        }
    }
    private void levelUp()
    {
        currentEnergy = 0;
        Energybar.fillAmount = 0;
        Player player = FindAnyObjectByType<Player>();

        player.AddMaxHp(20);
        player.AddMoveSpeed(1);
    }
    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
