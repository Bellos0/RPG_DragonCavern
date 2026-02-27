using UnityEngine;
using UnityEngine.UI;

public class HealBarFloat_Player : MonoBehaviour
{
    [SerializeField] public Transform target;
    public Slider sliderFloat;
    [SerializeField] public Vector3 offset;
    [SerializeField] public PlayerScript playerScript;

    private void Awake()
    {
       sliderFloat = GetComponentInChildren<Slider>();
    }
// Update is called once per frame
    void Update()
    {
        sliderFloat.value = playerScript.GetCurrentPlayerHP();
        sliderFloat.maxValue = playerScript.GetMaxPlayerHP();
        // 2 cau lenh benh duoi de chuyen thanh mau se treo tren dau player trong qua trinh choi game
        // chu y khi cung camera.main.WorldToScreenPoint thi phai doi tag cua camera thanh "MainCamera" thi moi chay duoc, neu khong se bi loi null reference exception do khong the tim thay tag "MainCamera" 
        Vector3 SliderPos = Camera.main.WorldToScreenPoint(target.position + offset);
        sliderFloat.transform.position = SliderPos;
    }
}
