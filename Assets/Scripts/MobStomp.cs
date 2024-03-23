using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobStomp : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "MobHitbox")
        {
            Destroy(collision.gameObject); 
        }
    }
}
