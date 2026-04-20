using UnityEngine;

public abstract class NPC : MonoBehaviour
{
    protected virtual void Move()
    {
        Debug.Log("I am moving");
    }

    void Interact()
    {
        Debug.Log("I am interacting");
    }

   protected virtual void Damage()
    {
        Debug.Log("Oh oh");
    }

    protected virtual void Damage(float damageValue)
    {
        
    }
    
    protected virtual void Damage(float damageValue, GameObject dropObject)
}