using UnityEngine;
using UnityEngine.EventSystems;


public class CreditControl : MonoBehaviour
{
    public Transform credit;


    public void callOutCredit()
    {
        Transform theTip  = Instantiate(credit);
        theTip.SetParent(GameObject.FindGameObjectWithTag("MainCanvas").transform, false);
        theTip.position   = EventSystem.current.currentSelectedGameObject.transform.position;
        theTip.localScale = Vector3.zero;

    }


}
