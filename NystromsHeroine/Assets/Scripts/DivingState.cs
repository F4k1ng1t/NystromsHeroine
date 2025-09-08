using UnityEngine;

public class DivingState : IHeroineState
{
    private readonly Heroine _heroine;

    private bool groundCache = false; //were you grounded previously?
    public DivingState(Heroine heroine)
    {
        _heroine = heroine;
    }
    public void Enter()
    {
        Debug.Log("Enter Diving");
        _heroine.rb.AddForce(new Vector3(0, -15, 0), ForceMode.Impulse);
    }
    public void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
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
