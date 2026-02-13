using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private Rigidbody _rb;

    private Vector3 _direction;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _direction.x = Input.GetAxis("Horizontal");
        _direction.z = Input.GetAxis("Vertical");

        if (_direction.magnitude > 0.01f)
        {
            _direction.x = _direction.normalized.x;
            _direction.z = _direction.normalized.z;
        }

    }

    private void FixedUpdate()
    {
        _rb.velocity = _direction *_speed;
    }
}
