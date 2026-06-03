using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{

    public static Tooltip Instance;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI itemHP;
    [SerializeField] TextMeshProUGUI itemMP;
    [SerializeField] TextMeshProUGUI itemStr;
    [SerializeField] TextMeshProUGUI itemAgi;
    [SerializeField] TextMeshProUGUI itemVit;
    [SerializeField] TextMeshProUGUI itemEng;
    RectTransform rec;

    public RectTransform Rec { get => rec; set => rec = value; }

    // Start is called before the first frame update

    private void Awake()
    {
        Rec = GetComponent<RectTransform>();
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);

        HideTooltip();
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);

    }


    public void ShowDetailItem(string detail)
    {
        Vector3 offset = new Vector3(0, 300f, 0);
        transform.position = Input.mousePosition + offset;

        List<TextMeshProUGUI> txtUI = new List<TextMeshProUGUI>
        {
            itemName,
            itemHP,
            itemMP,
            itemStr,
            itemAgi,
            itemVit,
            itemEng,
        };
        string[] _detail = detail.Split(',');
        for (int i = 0; i < _detail.Length; i++)
        {
            txtUI[i].text = _detail[i];
        }
        gameObject.SetActive(true);
    }

}
