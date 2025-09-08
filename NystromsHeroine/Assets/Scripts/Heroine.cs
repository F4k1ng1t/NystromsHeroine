using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHeroineState
{
    void Enter();
    void HandleInput();
    void Update();
}

public class Heroine : MonoBehaviour
{
    private IHeroineState _state;
    public Rigidbody rb;
    public bool isGrounded = true;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "ground")
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name == "ground")
        {
            isGrounded = false;
        }
    }


    private void Awake()
    {
        rb = this.GetComponent<Rigidbody>();
        _state = new StandingState(this);
        _state.Enter();
    }

    public void SetHeroineState(IHeroineState newState)
    {
        _state = newState;
        _state.Enter();
    }

    private void Update()
    {
        _state.HandleInput();
        _state.Update();
    }
}