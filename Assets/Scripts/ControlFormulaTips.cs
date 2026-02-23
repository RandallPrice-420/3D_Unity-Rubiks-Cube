using UnityEngine;
using UnityEngine.EventSystems;


public class ControlFormulaTips : MonoBehaviour
{
    public Transform tip;
    public Transform tipMidL;
    public Transform tipMidR;
    public Transform tipCross;
    public Transform tipFishL;
    public Transform tipFishR;
    public Transform tipCorner;
    public Transform tipTriL;
    public Transform tipTriR;
    public Transform tipQuad;
    public Transform CustomAlgoBble;



    Animator CustomAlgoBbleAnim;



    void Start()
    {
        CustomAlgoBbleAnim = CustomAlgoBble.GetComponent<Animator>();

    }


    public void ToggleCustomFormula()
    {
        CustomAlgoBbleAnim.SetBool("isOpen", !CustomAlgoBbleAnim.GetBool("isOpen"));

    }


    public void CallOutFormulaTips()
    {
        Transform tmpTip = EventSystem.current.currentSelectedGameObject.name switch
        {
            "TipMidL"   => tipMidL,
            "TipMidR"   => tipMidR,
            "TipCross"  => tipCross,
            "TipFishL"  => tipFishL,
            "TipFishR"  => tipFishR,
            "TipCorner" => tipCorner,
            "TipTriL"   => tipTriL,
            "TipTriR"   => tipTriR,
            "TipQuad"   => tipQuad,
            _           => tip,
        };

        Transform theTip  = Instantiate(tmpTip);
        theTip.SetParent(GameObject.FindGameObjectWithTag("MainCanvas").transform, false);
        theTip.position   = EventSystem.current.currentSelectedGameObject.transform.position;
        theTip.localScale = Vector3.zero;

    }


}
