using UnityEngine;

// Single place allowed to change or save the player's credits
public class Wallet
{
    private const string BalanceKey = "Slot_Balance";

    public int Balance { get; private set; }

    public Wallet(int startBalance)
    {
        Balance = PlayerPrefs.GetInt(BalanceKey, startBalance);
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || Balance < amount)
            return false;

        Balance -= amount;
        Save();
        return true;
    }

    public void AddWin(int amount)
    {
        if (amount <= 0) return;

        Balance += amount;
        Save();
    }

    public void Rescue(int amount)
    {
        if (amount <= 0) return;

        Balance += amount;
        Save();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(BalanceKey, Balance);
        PlayerPrefs.Save();
    }
}
