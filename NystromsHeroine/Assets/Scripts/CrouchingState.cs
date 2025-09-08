using UnityEngine;

public class CrouchingState : IHeroineState
{
    private readonly Heroine _heroine;
    public CrouchingState(Heroine heroine)
    {
        _heroine = heroine;
    }

    public void Enter()
    {
        _heroine.transform.localScale = new Vector3(1, 0.5f, 1);
        _heroine.transform.localPosition = new Vector3(_heroine.transform.localPosition.x, _heroine.transform.localPosition.y - 0.25f, _heroine.transform.localPosition.z);
    }
    public void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _heroine.SetHeroineState(new StandingState(_heroine));
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            _heroine.SetHeroineState(new SuperJumpState(_heroine));
        }
    }
    public void Update()
    {

    }
}
