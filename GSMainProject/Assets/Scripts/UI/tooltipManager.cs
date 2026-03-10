using TMPro;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class tooltipManager : MonoBehaviour
{
    public static tooltipManager Instance;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statsText;
    public GameObject visualPanel;
    [SerializeField] private Vector3 offset;

    void Awake() => Instance = this;

    public static void Show(lootItem item, Vector3 slotPosition)
    {
        if (Instance == null) return;
        Instance.visualPanel.SetActive(true);

        Vector3 offset = new Vector3(200, -20, 0);
        Instance.transform.position = slotPosition + offset;

        Instance.nameText.text = item.itemName;
        StringBuilder sb = new StringBuilder();
        
        // Damage
        sb.AppendLine($"Damage: {item.totalDamage:F1}");

        // anything else we would want to add to the tooltip would go here, appended to sb
        //
        //  attack speed
        //  special passive
        //  etc

        Instance.statsText.text = sb.ToString();
        Instance.EnsureVisible();
    }


    //Makes sure the tooltip stay on screen and stuff
    private void EnsureVisible()
    {
        RectTransform rect = visualPanel.GetComponent<RectTransform>();
        Vector3 pos = transform.position;

        float halfWidth = (rect.rect.width * transform.lossyScale.x) / 2;
        float halfHeight = (rect.rect.height * transform.lossyScale.y) / 2;

        // Clamp pos for x and y
        float minX = halfWidth;
        float maxX = Screen.width - halfWidth;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        float minY = halfHeight;
        float maxY = Screen.height - halfHeight;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        // Apply the clamped position
        transform.position = pos;
    }

    public static void Hide() => Instance.visualPanel.SetActive(false);
}