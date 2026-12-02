using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;
    public TMP_Text resultText;

    public Image playerChoice;
    public Image computerChoice;

    public Sprite rock;
    public Sprite paper;
    public Sprite scissors;
    public Sprite question;

    private int playerScore = 0;
    private int computerScore = 0;

    private void Start()
    {
        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
        playerChoice.sprite = question;
        computerChoice.sprite = question;
        computerChoice.rectTransform.localScale = new Vector3(-1, 1, 1);
    }

    public void Play(int player)
    {
        if (player < 0 || player > 2)
        {
            Debug.LogError("Player choice must be 0 (rock), 1 (paper), or 2 (scissors).", this);
            return;
        }

        int computer = Random.Range(0, 3);

        playerChoice.sprite = GetSprite(player);
        computerChoice.sprite = GetSprite(computer);

        if (player == computer)
        {
            resultText.text = "DRAW!";
            computerScore++;
            playerScore++;
        }
        else if ((player == 0 && computer == 2) ||
                 (player == 1 && computer == 0) ||
                 (player == 2 && computer == 1))
        {
            resultText.text = "YOU WIN!";
            playerScore++;
        }
        else
        {
            resultText.text = "YOU LOSE!";
            computerScore++;
        }

        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
    }

    private Sprite GetSprite(int choice)
    {
        if (choice == 0) return rock;
        if (choice == 1) return paper;
        return scissors;
    }
}
