using UnityEngine;


public class InitCamCtrl : MonoBehaviour
{
    public GameObject CamCtrl;



    void Start()
    {
        GameObject mainCam = GameObject.Find("MainCamCtrl");

        if (mainCam == null)
        {
            GameObject go = Instantiate(CamCtrl);
            go.name       = "MainCamCtrl";
        }

    }


}
