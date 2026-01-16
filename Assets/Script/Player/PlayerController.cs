using NUnit.Framework;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    private float inputX;
    private float inputZ;
    private Vector3 moveDir;

    [Header("Scripts")]
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerHealth playerHealth;

    public Rigidbody rb { get; private set; }
    public Animator anim { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        PlayerMove();
        PlayerFlip();
    }
    private void FixedUpdate()
    {
        PlayerInput();
    }
    //INPUT
    private void PlayerInput()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        inputZ = Input.GetAxisRaw("Vertical");
    }

    //MOVE && FLIP
    private void PlayerMove()
    {
        moveDir = new Vector3(inputX, 0f, inputZ);
        rb.linearVelocity = new Vector3(inputX * moveSpeed,0f , inputZ * moveSpeed);
    }

    private void PlayerFlip()
    {
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);

            rb.MoveRotation(
                Quaternion.RotateTowards(
                    rb.rotation,
                    targetRotation,
                    360f * Time.fixedDeltaTime
                )
            );
        }
    }
}
