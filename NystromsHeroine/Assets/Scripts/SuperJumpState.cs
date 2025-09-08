using UnityEngine;

public class SuperJumpState : IHeroineState
{
    private readonly Heroine _heroine;

    private bool groundCache = false; //were you grounded previously?

    public SuperJumpState(Heroine heroine)
    {
        _heroine = heroine;
        groundCache = _heroine.isGrounded; //prevents instant landing
    }

    public void Enter()
    {
        _heroine.rb.AddForce(new Vector3(0, 20, 0), ForceMode.Impulse);
        _heroine.transform.localScale = Vector3.one;
        Debug.Log("Enter SuperJump");
    }
    public void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _heroine.SetHeroineState(new DivingState(_heroine));
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            _heroine.SetHeroineState(new DoubleJumpState(_heroine));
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
