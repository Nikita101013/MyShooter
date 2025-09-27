using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aim : MonoBehaviour
{
    private Animator animator;
    public Camera mainCamera;
    public Camera aimCamera;
    public GameObject aimImage;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            animator.SetBool("AimPose", true);
            mainCamera.enabled = false;
            aimCamera.enabled = true;
            aimImage.SetActive(false);
        }
        if (Input.GetMouseButtonUp(1))
        {
            animator.SetBool("AimPose", false);
            mainCamera.enabled = true;
            aimCamera.enabled = false;
            aimImage.SetActive(true);
        }
    }
}
