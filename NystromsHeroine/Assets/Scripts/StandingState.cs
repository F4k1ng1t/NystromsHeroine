using Unity.VisualScripting;
using UnityEngine;

public class StandingState : IHeroineState
{
    private readonly Heroine _heroine;

    public StandingState(Heroine heroine)
    {
        _heroine = heroine;
    }

    public void Enter()
    {
        Debug.Log("Enter Standing");
        _heroine.transform.localScale = Vector3.one;
       
    }

    public void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _heroine.SetHeroineState(new JumpingState(_heroine));
        }

        else if (Input.GetKeyDown(KeyCode.C))
        {
            _heroine.SetHeroineState(new CrouchingState(_heroine));
        }

       
    }

    public void Update()
    {

    }
}