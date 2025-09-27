using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseControll : MonoBehaviour
{
    public float speedHor = 9f;
    public float speedVer = 9f;

    public float minAngle = -45f;
    public float maxAngle = 45f;

    private float rotationX;
    private float rotationY;

    public GameManager gameManager;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void Update()
    {
        if (!gameManager.gameOver && gameManager.canShoot)
        {


            rotationX -= Input.GetAxis("Mouse Y") * speedVer;
            rotationX = Mathf.Clamp(rotationX, minAngle, maxAngle);

            float delta = Input.GetAxis("Mouse X") * speedHor;
            rotationY = transform.localEulerAngles.y + delta;

            transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
