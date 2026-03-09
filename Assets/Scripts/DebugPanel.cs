using Sirenix.OdinInspector;
using UnityEngine;

public class DebugPanel : MonoBehaviour
{
    [ShowInInspector, ReadOnly]
    public int CurrentCoins => CoinManager.Instance.Coins;

    [Button("添加50金币")]
    private void AddCoins()
    {
        CoinManager.Instance.AddCoins(50);
    }
}
