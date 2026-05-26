using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D; //Rigidbody2D 변수
    float axisH = 0.0f; //입력
    public float speed = 3.0f; //이동 속도

    //점프
    public float jumpForce = 9.0f;
    public LayerMask groundLayer;
    bool goJump = false;
    bool onGround = false;

    // Start is called before the first frame update
    void Start()
    {
        this.rigid2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //"좌우 이동"

        //수평 방향의 입력 확인
        this.axisH = Input.GetAxisRaw("Horizontal");
        transform.Translate(axisH * speed * Time.deltaTime, 0, 0);

        //방향조절
        if (this.axisH > 0.0f )
        {
            //오른쪽 이동
            transform.localScale = new Vector2(0.25f, 0.25f);
        }
        if (this.axisH < 0.0f)
        {
            //왼쪽 이동
            transform.localScale = new Vector2 (-0.25f, 0.25f);
        }

        //"점프 구현"

        //캐릭터 점프하기
        if (Input.GetButtonDown("Jump"))
        {
            Jump(); //56
        }
    }
    void FixedUpdate()
    {
        rigid2D.velocity = new Vector2(axisH * speed, rigid2D.velocity.y);

        //착지 판정
        onGround = Physics2D.Linecast(transform.position, transform.position - (transform.up * 0.1f), groundLayer);

        if (onGround && goJump)
        {
            Vector2 jumpPw = new Vector2(0, jumpForce); //점프를 위한 벡터 생성
            this.rigid2D.AddForce(jumpPw,ForceMode2D.Impulse);
            this.goJump = false;

        }
    }

    public void Jump()
    {
        this.goJump = true; //점프 플레그 켜기
    }
}
