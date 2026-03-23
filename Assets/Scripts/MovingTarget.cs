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

        _endPos = _startPos + moveOffset;
    }

    void Update()
    {
        float time = Mathf.PingPong(Time.time * moveSpeed, 1);
        
        transform.position = Vector3.Lerp(_startPos, _endPos, time);
    }
}