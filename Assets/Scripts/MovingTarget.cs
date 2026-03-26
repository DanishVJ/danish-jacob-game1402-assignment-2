using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    [SerializeField] private Vector3 moveOffset;
    [SerializeField] private float moveSpeed = 2f;
    
    private Vector3 _startPos;
    private Vector3 _endPos;

    void Start()
    {
        _startPos = transform.position;
        // Calculate the destination based on the offset set in Inspector
        _endPos = _startPos + moveOffset;
    }

    void Update()
    {
        // PingPong cycles a value between 0 and 1 over time
        float time = Mathf.PingPong(Time.time * moveSpeed, 1);
        
        // Move the target back and forth between start and end
        transform.position = Vector3.Lerp(_startPos, _endPos, time);
    }
}