using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;
public class ReelController : MonoBehaviour

{
    [SerializeField] private Image[] symbolImages;

    [SerializeField] private float rowSpacing = 70f;
    [SerializeField] private float spinDuration = 1f;
    [SerializeField] private float fastSpeed = 0.05f;
    [SerializeField] private float slowSpeed = 0.18f;
    private Coroutine spinCoroutine;

    public void SpinTo(
        Sprite[] availableSymbols,
        Sprite finalSymbol,
        float extraSpinTime,
        Action onStopped)
    {
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
        }
        spinCoroutine = StartCoroutine(  Spin(availableSymbols, finalSymbol, extraSpinTime, onStopped));
    }

    private IEnumerator Spin(
        Sprite[] availableSymbols,
        Sprite finalSymbol,
        float extraSpinTime,
        Action onStopped)
    {
        float totalTime = spinDuration + extraSpinTime;
        float currentTime = 0f;

        while (currentTime < totalTime)
        {
            float progress = currentTime / totalTime;
            float moveTime = Mathf.Lerp(
                fastSpeed,
                slowSpeed,
                progress);

            yield return MoveDownOneRow(availableSymbols, moveTime);

            currentTime += moveTime;
        }
        Image finalSymbolImage = GetHighestSymbol();
        finalSymbolImage.sprite = finalSymbol;
        yield return MoveDownOneRow(availableSymbols, slowSpeed);
        yield return MoveDownOneRow(availableSymbols, slowSpeed);

        spinCoroutine = null;
        onStopped?.Invoke();
    }
    private Image GetHighestSymbol()
    {
        Image highestSymbol = symbolImages[0];

        foreach (Image symbolImage in symbolImages)
        {
            if (symbolImage.rectTransform.anchoredPosition.y >
                highestSymbol.rectTransform.anchoredPosition.y)
            {
                highestSymbol = symbolImage;
            }
        }

        return highestSymbol;
    }
    private IEnumerator MoveDownOneRow(
        Sprite[] availableSymbols,
        float moveTime)
    {
        Vector2[] startPositions = new Vector2[symbolImages.Length];

        for (int i = 0; i < symbolImages.Length; i++)
        {
            startPositions[i] =
                symbolImages[i].rectTransform.anchoredPosition;
        }

        float currentTime = 0f;

        while (currentTime < moveTime)
        {
            currentTime += Time.deltaTime;

            float progress = Mathf.Clamp01(currentTime / moveTime);
            float distance = rowSpacing * progress;

            for (int i = 0; i < symbolImages.Length; i++)
            {
                symbolImages[i].rectTransform.anchoredPosition =
                    startPositions[i] + Vector2.down * distance;
            }

            yield return null;
        }

        Image lowestSymbol = GetLowestSymbol();

        lowestSymbol.rectTransform.anchoredPosition = new Vector2(
            lowestSymbol.rectTransform.anchoredPosition.x,
            rowSpacing * 2);

        lowestSymbol.sprite = GetRandomSymbol(availableSymbols);
    }

    private Image GetLowestSymbol()
    {
        Image lowestSymbol = symbolImages[0];

        foreach (Image symbolImage in symbolImages)
        {
            if (symbolImage.rectTransform.anchoredPosition.y <
                lowestSymbol.rectTransform.anchoredPosition.y)
            {
                lowestSymbol = symbolImage;
            }
        }

        return lowestSymbol;
    }

   

    private Sprite GetRandomSymbol(Sprite[] availableSymbols)
    {
        int randomIndex = UnityEngine.Random.Range(
            0,
            availableSymbols.Length);

        return availableSymbols[randomIndex];
    }

}
