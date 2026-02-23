using UnityEngine;


public class ControlBadAlgoTip : MonoBehaviour
{
    public Transform BadAlgoTip;



    Animator BadAlgoTipAnim;
    float    clock;



    void Start()
    {
        BadAlgoTipAnim = BadAlgoTip.GetComponent<Animator>();
        clock          = 0f;

    }


    void Update()
    {
        if (clock > 0)
        {
            clock -= Time.deltaTime;
        }
        else if (BadAlgoTipAnim.GetBool("isOpen"))
        {
            BadAlgoTipAnim.SetBool("isOpen", false);
        }

    }

    public void SetTimer(float f)
    {
        BadAlgoTipAnim.SetBool("isOpen", true);
        clock = f;

    }


}
