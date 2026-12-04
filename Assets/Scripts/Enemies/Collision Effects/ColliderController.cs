using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderController : MonoBehaviour
{

    [SerializeField] Knockback knockback;
    [SerializeField] BounceOff bounceOff;

    private void Awake()
    {
        if (bounceOff == null) bounceOff = GetComponent<BounceOff>();
        if (knockback == null) knockback = GetComponent<Knockback>();
    }

    private void FixedUpdate()
    {
        bounceOff.Run();
        if (!bounceOff.didPlayerTouchHeadCheck)
            knockback.Run();
    }

}
