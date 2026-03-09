public class CoinManager
{
    public static CoinManager Instance => _instance ??= new CoinManager();
    private static CoinManager _instance;

    public int Coins { get; private set; }

    public void AddCoins(int amount)
    {
        Coins += amount;
    }
}
