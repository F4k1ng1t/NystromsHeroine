using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleJumpState : IHeroineState
{
    private readonly Heroine _heroine;

    private bool groundCache = false; //were you grounded previously?

    public DoubleJumpState(Heroine heroine)
    {
        _heroine = heroine;
        groundCache = _heroine.isGrounded; //prevents instant landing
    }

    public void Enter()
    {
        _heroine.rb.AddForce(new Vector3(0, 5, 0), ForceMode.Impulse);
        Debug.Log("Enter DoubleJump");
    }
    public void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _heroine.SetHeroineState(new DivingState(_heroine));
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            _heroine.SetHeroineState(new DodgingState(_heroine));
        }
    }
    public void Update()
    {
        if (_heroine.isGrounded && !groundCache)
        {
            _heroine.SetHeroineState(new StandingState(_heroine));
        }

        // update cache for next frame
        groundCache = _heroine.isGrounded;

    }
}