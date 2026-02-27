using UnityEngine;

public class PlayerContactDebug : MonoBehaviour
{
    void Start()
    {
        Debug.Log("PlayerContactDebug is running on: " + gameObject.name);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"[COLLISION ENTER] Player hit {collision.gameObject.name} | Tag: {collision.gameObject.tag} | Layer: {LayerMask.LayerToName(collision.gameObject.layer)}");
    }

    void OnCollisionStay2D(Collision2D collision)
    {

    }

    void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log($"[COLLISION EXIT] Player left {collision.gameObject.name}");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[TRIGGER ENTER] Player entered trigger {other.gameObject.name} | Tag: {other.gameObject.tag} | Layer: {LayerMask.LayerToName(other.gameObject.layer)}");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"[TRIGGER EXIT] Player exited trigger {other.gameObject.name}");
    }
}