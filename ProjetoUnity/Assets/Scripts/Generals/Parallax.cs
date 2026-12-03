using UnityEngine;
using UnityEngine.Tilemaps;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float parallaxEffect;
    [SerializeField] private bool followCamera;
    private Vector2 length;

    private Vector3 startposition;
    void Start()
    {
        startposition = transform.position;
        if(GetComponentInChildren<SpriteRenderer>())
            length = GetComponentInChildren<SpriteRenderer>().bounds.size;
        if(GetComponent<TilemapRenderer>())
            length = GetComponent<TilemapRenderer>().bounds.size;
    }

    void FixedUpdate()
    {
        Vector3 relative_pos = cam.position * parallaxEffect;
        Vector3 dist = cam.position - relative_pos;
        if (followCamera)
        {
            if (dist.x > startposition.x + length.x)
            {
                startposition.x += length.x;
            }
            if (dist.x < startposition.x - length.x)
            {
                startposition.x -= length.x;
            }
        }
            relative_pos.z = startposition.z;
        
            transform.position = startposition + relative_pos;
    }
}