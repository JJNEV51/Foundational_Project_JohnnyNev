using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
public float  moveSpeed = 5.0f;
public float jumpHeight = 2.0f;
public float gravity = -9.81f;
private CharacterController controller;
private Vector3 velocity;
private bool isGrounded;
void Start()
{
 controller = GetComponent<CharacterController>();
   
}
void Update()
{
    float moveX = Input.GetAxis("Horizontal");
    float moveZ = Input.GetAxis("Vertical");
    Vector3 move = transform.right * moveX + transform.forward * moveZ;
    controller.Move(move * moveSpeed * Time.deltaTime);

}
}
