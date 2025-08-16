using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float actionForce = 100;
    [SerializeField] float velClamp = 10;

    bool actionPressed;

    Rigidbody2D rb;
    PlayerControls inputActions;
    ParticleSystem jetpackParticle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new PlayerControls();
        jetpackParticle = GetComponentInChildren<ParticleSystem>();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Action.performed += ActionPerfomed;
        inputActions.Player.Action.canceled += ActionCanceled;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void FixedUpdate()
    {
        Action();
        ClampVelocity();
    }

    void ParticleActivator(bool T, ParticleSystem ps)
    {
        if (T && !ps.isEmitting) ps.Play();
        else ps.Stop();
    }

    private void Action()
    {
        if (actionPressed && inputActions.Player.enabled)
        {
            rb.AddForce(Vector2.up * actionForce);
        }
    }

    private void ClampVelocity()
    {
        float vy = rb.velocity.y > velClamp ? velClamp: rb.velocity.y;
        float vx = rb.velocity.x;
        rb.velocity = new Vector2 (vx, vy);
    }

    public void ActionPerfomed(InputAction.CallbackContext context)
    {
        actionPressed = true;
        ParticleActivator(actionPressed, jetpackParticle);
    }

    private void ActionCanceled(InputAction.CallbackContext context)
    {
        actionPressed = false;
        ParticleActivator(actionPressed, jetpackParticle);
    }
}
