using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;
public class ReelController : MonoBehaviour

{
    [SerializeField] private Image symbolImage;

    [SerializeField] private float spinDuration = 1f;
    [SerializeField] private float fastSymbolInterval = 0.04f;
    [SerializeField] private float slowSymbolInterval = 0.16f;

    private Coroutine activeSpin;

    public void SpinTo( Sprite[] availableSymbols,Sprite finalSymbol, float extraSpinTime,Action onStopped)
    {
        if (activeSpin != null)
        {
            StopCoroutine(activeSpin);
        }

        activeSpin = StartCoroutine(
            SpinRoutine(availableSymbols, finalSymbol, extraSpinTime, onStopped));
    }

    private IEnumerator SpinRoutine( Sprite[] availableSymbols, Sprite finalSymbol, float extraSpinTime,Action onStopped)
    {
        float duration = spinDuration + extraSpinTime;
        float elapsedTime = 0f;
        float symbolTimer = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            symbolTimer += Time.deltaTime;

            float progress = elapsedTime / duration;
            float symbolInterval = Mathf.Lerp(
                fastSymbolInterval,
                slowSymbolInterval,
                progress * progress);

            if (symbolTimer >= symbolInterval)
            {
                symbolTimer = 0f;

                int randomIndex = UnityEngine.Random.Range(
                    0,
                    availableSymbols.Length);

                symbolImage.sprite = availableSymbols[randomIndex];
            }

            yield return null;
        }

        symbolImage.sprite = finalSymbol;
        activeSpin = null;
        onStopped?.Invoke();
    }

}
