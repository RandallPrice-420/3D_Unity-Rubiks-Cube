using UnityEngine;


public class TipsMover : MonoBehaviour
{
    public float speed;



    int     mode;
    Vector3 target_position;
    Vector3 destroy_position;



    void Start()
    {
        mode             = 1; // 1: opening; 0: stay; -1: closing
        target_position  = new Vector3(960f,  540f, 0f);
        destroy_position = new Vector3(480f, -540f, 0f);

    }


    void Update()
    {
        if (mode == -1)
        {
            transform.position = Vector3.Lerp(transform.position, destroy_position, 4f * speed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, target_position, 4f * speed * Time.deltaTime);
        }

        if (mode == 1)
        {
            transform.localScale += new Vector3(Time.deltaTime * speed, Time.deltaTime * speed, Time.deltaTime * speed);

            if (transform.localScale.x >= 1f)
            {
                transform.localScale = new Vector3(1f, 1f, 1f);
                mode = 0;
            }
        }
        else if (mode == -1)
        {
            transform.localScale -= new Vector3(Time.deltaTime * speed, Time.deltaTime * speed, Time.deltaTime * speed);

            if (transform.localScale.x <= 0f)
            {
                transform.localScale = Vector3.zero;
                Destroy(transform.gameObject);
            }
        }
    }


    public void Close()
    {
        mode = -1;

    }


}
