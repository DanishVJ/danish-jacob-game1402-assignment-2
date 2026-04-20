using UnityEngine;

public class NonInteractableNPC : NPC
{
    void Start()
    {
        Move();
    }
    
    void Update()
    {
        
    }

    protected override void Move()
    {
        base.Move();
        Debug.Log("I am a non-interactable move");
    }
}
