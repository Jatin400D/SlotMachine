using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineController : MonoBehaviour
{
    [SerializeField] private ReelController[] reels;
    [SerializeField] private Sprite[] symbols;


    [SerializeField] private Button spinButton;
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int betAmount = 10;
    [SerializeField] private int[] payoutMultipliers = { 20, 10, 8, 15 };

    [SerializeField] private ParticleSystem jackpotCoins;
    [SerializeField] private AudioSource spinAudioSource;
    [SerializeField] private AudioSource effectsAudioSource;
    [SerializeField] private AudioClip leverSound;
    [SerializeField] private AudioClip spinSound;
    [SerializeField] private AudioClip reelStopSound;
    [SerializeField] private AudioClip winSound;

    private int credits;
   private int stoppedReelCount;
   private int[] reelResults;
   private bool isSpinning;

    private void Start()
    {
        credits = startingCredits;
        ShowMessage("PULL THE LEVER!");

    }
    public void Spin()
    {
        if (isSpinning)
        {
            return;
        }

        if (credits < betAmount)
        {
            ShowMessage("NOT ENOUGH CREDITS");
            return;
        }
        StartSpin();

    }

    private void StartSpin()
    {
        effectsAudioSource.PlayOneShot(leverSound);
        isSpinning = true;
        spinButton.interactable = false;

        credits -= betAmount;
        stoppedReelCount = 0;
        reelResults = new int[reels.Length];

        UpdateCredits();
        ShowMessage("SPINNING...");
        spinAudioSource.clip = spinSound;
        spinAudioSource.Play();
        for (int i = 0; i < reels.Length; i++)
        {
            SpinReel(i);
        }
    }

    private void SpinReel(int reelIndex)
    {
        int randomSymbolIndex = Random.Range(0, symbols.Length);

        reelResults[reelIndex] = randomSymbolIndex;

        float extraSpinTime = reelIndex * 0.35f;

        reels[reelIndex].SpinTo(
            symbols,
            symbols[randomSymbolIndex],
            extraSpinTime,
            OnReelStopped);
    }
    private void OnReelStopped()
    {
        effectsAudioSource.PlayOneShot(reelStopSound);

        stoppedReelCount++;

        if (stoppedReelCount == reels.Length)
        {
            FinishSpin();
        }
    }

    private void FinishSpin()
    {
        spinAudioSource.Stop();
        int payout = CalculatePayout();

        if (payout > 0)
        {
            effectsAudioSource.PlayOneShot(winSound);

            credits += payout;
            jackpotCoins.Play();

            ShowMessage($"YOU WIN {payout} CREDITS!");
        }
        else
        {
            ShowMessage("TRY AGAIN!");
        }

        UpdateCredits();

        spinButton.interactable = true;
        isSpinning = false;
    }
    private int CalculatePayout()
    {
        if (!AllReelsMatch())
        {
            return 0;
        }

        int winningSymbolIndex = reelResults[0];
        int multiplier = payoutMultipliers[winningSymbolIndex];

        return betAmount * multiplier;
    }

    private bool AllReelsMatch()
    {
        for (int i = 1; i < reelResults.Length; i++)
        {
            if (reelResults[i] != reelResults[0])
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateCredits()
    {
        creditsText.text = $"CREDITS: {credits:N0}";
    }

    private void ShowMessage(string message)
    {
        resultText.text = message;
    }
}
