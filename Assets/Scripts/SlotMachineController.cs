using TMPro;
using UnityEngine;
using UnityEngine.UI;
// Main controller for the slot machine.
// Handles credits, RNG results, payouts, sounds, and jackpot effects.
public class SlotMachineController : MonoBehaviour
{
    [Header("Reels")]
    [SerializeField] private ReelController[] reels;
    [SerializeField] private Sprite[] symbols;

    [Header("UI")]
    [SerializeField] private Button spinButton;
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private TMP_Text resultText;
    [Header("Game Settings")]
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int betAmount = 10;
    [SerializeField] private int[] payoutMultipliers = { 20, 10, 8, 15 };

    [Header("Jackpot Effect")]
    [SerializeField] private ParticleSystem jackpotCoins;
    [Header("Audio")]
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
        UpdateCredits();    
        ShowMessage("PULL THE LEVER!");

    }
    public void Spin()
    {
        // Prevent the player from starting another spin early.
        if (isSpinning)
        {
            return;
        }
        // Do not allow a spin if the player cannot pay the bet.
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
        // Deduct the bet before the reels start.
        credits -= betAmount;
        stoppedReelCount = 0;
        reelResults = new int[reels.Length];

        UpdateCredits();
        ShowMessage("SPINNING...");
        spinAudioSource.clip = spinSound;
        spinAudioSource.Play();
        // Start all reels at the same time.
        for (int i = 0; i < reels.Length; i++)
        {
            SpinReel(i);
        }
    }

    private void SpinReel(int reelIndex)
    {
        // RNG chooses the final symbol for this reel.
        int randomSymbolIndex = Random.Range(0, symbols.Length);
        // Store the result for win checking after every reel stops.
        reelResults[reelIndex] = randomSymbolIndex;
        // Each reel spins slightly longer than the previous one.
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
        // Check the result only after all reels stop.
        if (stoppedReelCount == reels.Length)
        {
            FinishSpin();
        }
    }

    private void FinishSpin()
    {
        // Stop the looping reel sound.
        spinAudioSource.Stop();
        int payout = CalculatePayout();

        if (payout > 0)
        {
            effectsAudioSource.PlayOneShot(winSound);
            // Add winnings to player credits.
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
    { // A payout happens only if all reel results match.
        if (!AllReelsMatch())
        {
            return 0;
        }

        int winningSymbolIndex = reelResults[0];
        int multiplier = payoutMultipliers[winningSymbolIndex];

        return betAmount * multiplier;
    }

    private bool AllReelsMatch()
    { // Compare every reel with the first reel.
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
