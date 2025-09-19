using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonController : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D rb;
    private Vector2 startTouchPos;
    private Vector2 endTouchPos;
    private float laneWidth = 3f; // レーンの幅

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(speed, 0);
    }

    // Update is called once per frame
    void Update()
    {
         // タッチ開始
        if (Input.GetMouseButtonDown(0))
        {
            startTouchPos = Input.mousePosition;
        }

        // タッチ終了
        if (Input.GetMouseButtonUp(0))
        {
            endTouchPos = Input.mousePosition;
            DetectSwipe();
        }
    }

    void DetectSwipe()
    {
        Vector2 swipe = endTouchPos - startTouchPos;

        if (swipe.y > 70f && Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x) && transform.position.y < laneWidth)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y + laneWidth);
        }
        if (swipe.y < -70f && Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x) && transform.position.y > -laneWidth)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y - laneWidth);
        }
    }
}
