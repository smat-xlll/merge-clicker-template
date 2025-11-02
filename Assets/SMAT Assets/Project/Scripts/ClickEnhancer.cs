using System.Collections;
using UnityEngine;
using UnityEngine.UI;




public class ClickEnhancer : MonoBehaviour
{
    [Header("Logic Settings")]
    [SerializeField] private int amountFor2x = 13;
    [SerializeField] private int amountFor3x = 26;
    [SerializeField] private int amountFor4x = 52;
    [SerializeField] private int maxClicks = 65;
    [SerializeField] private float subtractClicksInterval = 1;

    [Header("Visual Settings")]
    [Tooltip("Fill speed")] [SerializeField] private float fillTimeStep = 0.1f;

    [Header("Other")]
    [SerializeField] private Image fillImage;

    private EarnControl earnControl;
    private float currentMultiplier = 0.0f;
    private int currentClicks = 0;
    private Coroutine visualEnhanceRoutine;
    private Coroutine decayRoutine;

    
    public void Init(EarnControl earnControl)
    {
        this.earnControl = earnControl;
        fillImage.fillAmount = 0;
        earnControl.onClickEarn += OnClick;
    }
    private void OnDestroy()
    {
        earnControl.onClickEarn -= OnClick;
        earnControl.SubtractMultiplier(currentMultiplier);
    }


    private void OnClick()
    {
        if (currentClicks >= maxClicks) return;
        
        currentClicks++;

        if (decayRoutine != null) StopCoroutine(decayRoutine);
        decayRoutine = StartCoroutine(DecayRoutine());

        if (visualEnhanceRoutine != null)
            StopCoroutine(visualEnhanceRoutine);

        RefreshFillAmount();

        visualEnhanceRoutine = StartCoroutine(VisualEnhanceRoutine());

        if (currentClicks >= amountFor4x) SetMultiplier(4);
        else if (currentClicks >= amountFor3x) SetMultiplier(2);
        else if (currentClicks >= amountFor2x) SetMultiplier(1);
        else SetMultiplier(0);
    }
    private void SetMultiplier(float amount)
    {
        earnControl.SubtractMultiplier(currentMultiplier);

        earnControl.AddMultiplier(amount);
        currentMultiplier = amount;
    }
    private IEnumerator VisualEnhanceRoutine()
    {
        while (fillImage.fillAmount > 0)
        {
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, (float)currentClicks / maxClicks, fillTimeStep);
            yield return new WaitForSeconds(fillTimeStep);
        }

        visualEnhanceRoutine = null;
    }
    private IEnumerator DecayRoutine()
    {
        while (currentClicks > 0)
        {
            yield return new WaitForSeconds(subtractClicksInterval);
            currentClicks--;
        }

        decayRoutine = null;
    }
    private void RefreshFillAmount()
    {
        fillImage.fillAmount = (float)currentClicks / maxClicks;
    }
}

