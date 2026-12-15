
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotMachineController : MonoBehaviour
{
    [Header("Reel References")]
    public Image[] reels;

    [Header("Slot Symbols")]
    public Sprite[] symbols;

    [Header("UI References")]
    public Button spinButton;
    public TMP_Text resultText;
    public TMP_Text balanceText;

    [Header("Win Popup")]
    public GameObject winPopup;
    public TMP_Text winMessage;

    [Header("Balance Settings")]
    public int startingBalance = 1000;
    public int spinCost = 50;
    public int smallWinReward = 100;
    public int bigWinReward = 250;
    public int jackpotReward = 500;

    private int balance;
    private bool isSpinning = false;

    void Start()
    {
        balance = startingBalance;
        UpdateBalance();

        if (spinButton != null)
            spinButton.interactable = true;

        if (resultText != null)
            resultText.text = "GOOD LUCK!";

        if (winPopup != null)
            winPopup.SetActive(false);
    }

    public void Spin()
    {
        if (isSpinning)
            return;

        if (reels == null || reels.Length != 3 ||
            symbols == null || symbols.Length < 2)
        {
            Debug.LogError("Assign 3 reels and at least 2 symbols!");
            return;
        }

        if (balance < spinCost)
        {
            if (resultText != null)
                resultText.text = "NOT ENOUGH COINS!";

            return;
        }

        balance -= spinCost;
        UpdateBalance();

        if (winPopup != null)
            winPopup.SetActive(false);

        StartCoroutine(SpinReels());
    }

    IEnumerator SpinReels()
    {
        isSpinning = true;

        if (spinButton != null)
            spinButton.interactable = false;

        if (resultText != null)
            resultText.text = "SPINNING...";

        int[] results = new int[3];

        for (int i = 0; i < 3; i++)
        {
            if (reels[i] == null)
            {
                Debug.LogError("Reel " + i + " is not assigned!");
                isSpinning = false;

                if (spinButton != null)
                    spinButton.interactable = true;

                yield break;
            }

            float duration = 2f + (i * 0.8f);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                int randomIndex = Random.Range(0, symbols.Length);
                reels[i].sprite = symbols[randomIndex];

                elapsed += 0.08f;
                yield return new WaitForSeconds(0.08f);
            }

            results[i] = Random.Range(0, symbols.Length);
            reels[i].sprite = symbols[results[i]];

            yield return new WaitForSeconds(0.2f);
        }

        CheckResult(results);

        isSpinning = false;

        if (spinButton != null)
            spinButton.interactable = true;
    }

    void CheckResult(int[] results)
    {
        bool allMatch =
            results[0] == results[1] &&
            results[1] == results[2];

        bool twoMatch =
            results[0] == results[1] ||
            results[1] == results[2] ||
            results[0] == results[2];

        string message;
        int reward = 0;

        if (allMatch)
        {
            if (symbols[results[0]].name.ToLower().Contains("symbol1"))
            {
                message = "JACKPOT! 777!";
                reward = jackpotReward;
            }
            else
            {
                message = "BIG WIN!";
                reward = bigWinReward;
            }
        }
        else if (twoMatch)
        {
            message = "SMALL WIN!";
            reward = smallWinReward;
        }
        else
        {
            message = "TRY AGAIN!";
        }

        balance += reward;
        UpdateBalance();

        if (resultText != null)
            resultText.text = reward > 0 ? "" : message;

        if (winPopup != null)
            winPopup.SetActive(reward > 0);

        if (winMessage != null && reward > 0)
            winMessage.text = message;

        Debug.Log(message + " Reward: " + reward);
    }

    void UpdateBalance()
    {
        if (balanceText != null)
            balanceText.text = "BALANCE: " + balance;
    }
}
