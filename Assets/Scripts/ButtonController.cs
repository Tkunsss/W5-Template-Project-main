using UnityEngine;

// Assign the GameController, then call OnButtonClick with 0 (rock), 1 (paper),
// or 2 (scissors) from each Button's On Click event.
public class ButtonController : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    public void OnButtonClick(int playerChoice)
    {
        if (gameController == null)
        {
            Debug.LogError("Assign a GameController in the Inspector.", this);
            return;
        }

        gameController.Play(playerChoice);
    }

    public void PlayRock()
    {
        OnButtonClick(0);
    }

    public void PlayPaper()
    {
        OnButtonClick(1);
    }

    public void PlayScissors()
    {
        OnButtonClick(2);
    }
}
