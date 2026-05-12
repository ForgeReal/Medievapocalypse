using TMPro;
using UnityEngine;

public class BalanceManager : MonoBehaviour
{
    public static BalanceManager Instance { get; private set; }

    [field: SerializeField] public int CurrentBalance { get; set; }
    [SerializeField] private TextMeshProUGUI balanceInfo;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateBalanceText();
    }

    public void AddBalance(int amount)
    {
        if (amount == 0)
            return;

        CurrentBalance += amount;

        if (Instance != null)
            Instance.UpdateBalanceText();
    }

    public void MinusBalance(int amount)
    {
        if (amount == 0)
            return;

        CurrentBalance = Mathf.Max(0, CurrentBalance - amount);

        if (Instance != null)
            Instance.UpdateBalanceText();
    }

    public void SetBalance(int amount)
    {
        CurrentBalance = amount;

        if (Instance != null)
            Instance.UpdateBalanceText();
    }

    private void UpdateBalanceText()
    {
        if (balanceInfo == null)
            return;

        balanceInfo.text = CurrentBalance.ToString();
    }
}
