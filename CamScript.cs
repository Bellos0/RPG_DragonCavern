using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamScript : MonoBehaviour
{
   [SerializeField] Transform target;
    [SerializeField] Vector3 offset ;
    float smoothSpeed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        Vector3 CamPoint = target.position + offset;
        Vector3 smoothPos = Vector3.Lerp(transform.position, CamPoint, smoothSpeed * Time.deltaTime);
       Vector3 _smoothPos = new Vector3(smoothPos.x, smoothPos.y, -10f);
        if (target != null)
            transform.position = _smoothPos;
        else
            transform.position = target.position;
    }
}
