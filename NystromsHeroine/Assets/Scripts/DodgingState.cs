using UnityEngine;

public class DodgingState : IHeroineState
{
    private readonly Heroine _heroine;

    private bool groundCache = false; //were you grounded previously?
    public DodgingState(Heroine heroine)
    {
        _heroine = heroine;
    }

    public void Enter()
    {
        Debug.Log("Enter Dodging");
        _heroine.transform.localScale = new Vector3(0.5f, 1, 0.5f);
        _heroine.transform.localPosition = new Vector3(_heroine.transform.localPosition.x, _heroine.transform.localPosition.y - 0.25f, _heroine.transform.localPosition.z);
    }
    public void HandleInput()
    {
        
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
