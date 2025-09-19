using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SwipeMoveY : MonoBehaviour
{
    private Vector2 startTouchPos;
    private Vector2 endTouchPos;
    private float moveDistanceY = 0f;
    private bool isSwiping = false;
    //private bool isChangingScene = false;

    [SerializeField] private float moveDuration = 0.3f; // アニメーション時間
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 pos = transform.position;
        if(pos.y >= 205)
        {
            Invoke("ChangeScene", 2.0f);
        }
        if(Input.GetMouseButtonDown(0))
        {
            isSwiping = true;
            startTouchPos = Input.mousePosition;
        }
        
        if(Input.GetMouseButtonUp(0) && isSwiping)
        {
            isSwiping = false;
            endTouchPos = Input.mousePosition;
            moveDistanceY = (endTouchPos.y - startTouchPos.y)/8;
            if(moveDistanceY >= 0)
            {
                transform.DOMoveY(transform.position.y + moveDistanceY, moveDuration)
                         .SetEase(Ease.OutCubic);
            }
        }
    }
    private void ChangeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("DragonScene");
    }
}
