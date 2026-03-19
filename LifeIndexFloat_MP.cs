using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LifeIndexFloat_MP : MonoBehaviour
{

    public Transform target;
    public Slider sliderMP;
    public Vector3 offset;
    public Camera camera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = camera.transform.rotation;
        transform.position = target.position + offset;
    }

    public void UpdateManaBar(float currentValue, float maxValue)
    {
        sliderMP.value = currentValue;
        sliderMP.maxValue = maxValue;
    }
}
