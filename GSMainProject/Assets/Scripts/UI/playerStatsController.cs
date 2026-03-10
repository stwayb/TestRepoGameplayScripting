using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;
using UnityEngine.EventSystems;
public class playerStatsController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI maxHealth;
    [SerializeField] private TextMeshProUGUI attackDamage;

    void Start()
    {
      UpdateStats();  
    }

    private void OnEnable() {
        mainManager.OnEquipmentUpdated += UpdateStats; //when add to inventory is updated, this script is invoked
    }

    private void OnDisable() {
        mainManager.OnEquipmentUpdated -= UpdateStats;
    }

    public void UpdateStats(){
       maxHealth.text = "Max HP: " + mainManager.Instance.maxHealth.ToString();
       attackDamage.text = "Atk: " + mainManager.Instance.atkDmg.ToString();
    }
}