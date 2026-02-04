using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamScriptScen2 : MonoBehaviour
{
    [SerializeField] GameObject target;
    [SerializeField] Vector3 offset;



    private void LateUpdate()
    {
        Vector3 campoint = target.transform.position+offset;
        float smooth = 5f;
     Vector3 smoothPos=   Vector3.Lerp(transform.position, campoint, smooth * Time.deltaTime);
        if (target != null)
        {
            Vector3 camMove = new Vector3(smoothPos.x, smoothPos.y, -10f);
            transform.position = camMove;
        }
        else
            transform.position = new Vector3(0,0, -10f);
    }
}
