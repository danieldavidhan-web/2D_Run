using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackLoop : MonoBehaviour
{
    private float width;

    private void Awake()
    {
        BoxCollider2D backColl = GetComponent<BoxCollider2D>();
        width = backColl.size.x;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= -width * 1.5f)
        {
            ReGround();
        }
    }

    private void ReGround()
    {
        Vector2 offset = new Vector2(width * 3f, 0);
        transform.position = (Vector2)transform.position + offset;
    }
}
