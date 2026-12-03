using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollower : MonoBehaviour
{
    InputAction move;
    public GameObject aim;
    private Vector2 dir;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float offset = 2;
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] Animator animator;
    [SerializeField] Camera cam;
    [SerializeField] float zoomSpeed;
    [SerializeField] float zoom;
    [SerializeField] float timeUntilZoom;
    private float defaultCamSize;
    private float t, j;
    public bool olhando = false;
    
    float offsetMultipliyer = 1;

    void Start()
    {
        move = inputActions.FindAction("Move");

        move.performed += OnMove;
        move.canceled += OnMove;

        defaultCamSize = cam.orthographicSize;
    }

    void OnDestroy()
    {
        move.performed -= OnMove;
        move.canceled -= OnMove;
    }

    void FixedUpdate()
    {
        dir = aim.transform.position + Vector3.up * offset * offsetMultipliyer  - transform.position;
        transform.position += new Vector3(dir.x, dir.y, 0) * Time.deltaTime * speed;

        t = (playerRb.linearVelocity.magnitude < .1f && (Vector2.Distance(aim.transform.position + Vector3.up * offset, transform.position) < .2f))? t+= Time.deltaTime:t=0;
        j += t > timeUntilZoom?  (zoomSpeed/10 * Time.deltaTime) : (zoomSpeed * -Time.deltaTime);
        j = j > 1 ? j=1 : j<0 ? 0: j;

        cam.orthographicSize = Mathf.SmoothStep(defaultCamSize, zoom, j);
    }

    void OnMove(InputAction.CallbackContext value)
    {
        float verticalInput = value.ReadValue<Vector2>().y;

        if (verticalInput > 0.8)
        {
            offsetMultipliyer = 3;
            animator.SetFloat("LookValue", 1);
        }
        else if (verticalInput < -0.8)
        {
            offsetMultipliyer = -1;
            animator.SetFloat("LookValue", -1);
        }
        else
        {
            offsetMultipliyer = 1;
            animator.SetFloat("LookValue", 0);
        }

        olhando = verticalInput > 0.8 || verticalInput < -0.8;
    }
}
