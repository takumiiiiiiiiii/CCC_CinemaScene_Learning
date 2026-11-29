using UnityEngine;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Player : MonoBehaviour
{
    public float forwardSpeed = 2.0f;//前進速度
    public float rotationSpeed = 100.0f;//回転速度
    private Animator anim;
    private bool runFlg;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        if (v > 0.1 || v < -0.1 || h > 0.1 || h < -0.1)
        {
            runFlg = true;
        }
        else
        {
            runFlg = false;
        }
        anim.SetBool("Run", runFlg);//アニメーターコントローラーのrunに値を代入
        transform.position += transform.forward * forwardSpeed * v * Time.deltaTime;//プレイヤーを移動
        transform.Rotate(0, rotationSpeed * h * Time.deltaTime, 0);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("Jump");
            rb.AddForce(transform.up * 250, ForceMode.Force);
        }
    }
    private void OnTriggerEnter(Collider other)
    {

    }
}
