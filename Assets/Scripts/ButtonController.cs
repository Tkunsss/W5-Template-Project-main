using UnityEngine;

// Assign the GameManager, then call OnButtonClick with 0 (rock), 1 (paper),
// or 2 (scissors) from each Button's On Click event.
public class ButtonController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    public void OnButtonClick(int playerChoice)
    {
        if (gameManager == null)
        {
            Debug.LogError("Assign a GameManager in the Inspector.", this);
            return;
        }

        gameManager.Play(playerChoice);
    }
}
