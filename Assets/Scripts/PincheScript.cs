using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PincheScript : MonoBehaviour
{

    public float rotationSpeed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            rotationSpeed = 3;
        }

        if(Input.GetKeyUp(KeyCode.Space))
        {
            rotationSpeed = 0;
        }

        transform.Rotate(0,rotationSpeed,0);
    }
}
