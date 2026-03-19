using UnityEngine;
using UnityEngine.UI;

public class LifeIndexFloat_HP : MonoBehaviour
{

    public Transform target;
    public Slider sliderHP;
    public Vector3 offset;
    public Camera camera;

    private void Awake()
    {
        // sliderFloat = GetComponentInChildren<Slider>();
    }
    // Update is called once per frame
    void Update()
    {
        transform.rotation = camera.transform.rotation;
        transform.position = target.position + offset;
    }



    public void UpdateHealBar(float currentValue, float maxValue)
    {
        sliderHP.value = currentValue;
        sliderHP.maxValue = maxValue;
    }

}
