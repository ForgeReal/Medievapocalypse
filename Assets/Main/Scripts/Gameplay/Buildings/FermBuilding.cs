using UnityEngine;
using DG.Tweening;

public class FermBuilding : InteractBuildings
{
    [SerializeField] private int resourcesPerTime;
    [SerializeField] private GameObject coinPrefab; // Префаб 3D монетки
    [SerializeField] private Transform coinSpawnPoint; // Точка спавна монетки
    [SerializeField] private Transform coinFinalPoint; // Точка цели монетки
    [SerializeField] private float coinFlyDuration = 0.5f; // Длительность анимации
    [SerializeField] private float coinScale = 2000f; // Размер монетки

    private float timer = 0;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= cooldown)
        {
            BehaviorBuild();
            timer = 0;
        }
    }

    protected override void BehaviorBuild()
    {
        SpawnCoinVisual();
        BalanceManager.Instance.AddBalance(resourcesPerTime);
    }

    private void SpawnCoinVisual()
    {
        GameObject coin = Instantiate(coinPrefab, coinSpawnPoint.position, Quaternion.identity);

        coin.transform.localScale = Vector3.zero;

        Sequence coinSequence = DOTween.Sequence();

        coinSequence.Append(coin.transform.DOScale(coinScale * 1.2f, 0.2f).SetEase(Ease.OutBack))
                   .Append(coin.transform.DOScale(coinScale, 0.1f).SetEase(Ease.InOutQuad));

        coinSequence.Join(coin.transform.DORotate(new Vector3(0, 360, 0), coinFlyDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear));

        Transform targetTransform = coinFinalPoint; 
                                                                                                          
        coinSequence.Join(coin.transform.DOJump(
            targetTransform.position,
            jumpPower: 1.5f,
            numJumps: 1,
            duration: coinFlyDuration
        ).SetEase(Ease.InOutQuad));

        coinSequence.OnComplete(() => Destroy(coin));
    }
}