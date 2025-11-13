using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wlynn_prefabgenerator : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject lamp;
    public GameObject loopPoint;

    bool bSpawn = false;
    bool sSpawn = false;
    Vector3 position;
    void Start()
    {
        position = loopPoint.transform.position;
        for (int i = 0; i <= 10; i++)
        {
            
            Instantiate(lamp, position, loopPoint.transform.rotation);

            position.x += 1;
        }
    }

    // Update is called once per frame
    void Update()
    {

        
        if (Input.GetKeyDown(KeyCode.B) && bSpawn == false)
        {

            Debug.Log("Spawned lamp at lamps origin positon");
            Instantiate(lamp);
            bSpawn = true;
        }

        if (Input.GetKeyDown(KeyCode.Space) && sSpawn == false)
        {

            Debug.Log("Spawned lamp at lamps origin positon");
            Instantiate(lamp, transform.position, transform.rotation);
            sSpawn = true;
        }

        


    }
}
