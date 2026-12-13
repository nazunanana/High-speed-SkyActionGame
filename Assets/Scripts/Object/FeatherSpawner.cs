using UnityEngine;

// 羽（アイテム）を生成するスクリプト
public class FeatherSpawner : SpawnerBase
{
    protected override float CalculateInterval()
    {
        float minInterval = _config.MinInterval;
        float maxInterval = _config.MaxInterval;

        if (gameData.Speed > 1f)
        {
            minInterval *= 1f + (gameData.Speed - 1f) * 0.5f;
            maxInterval *= 1f + (gameData.Speed - 1f) * 0.5f;
        }

        return Random.Range(minInterval, maxInterval);
    }

    protected override Vector3 CalculateSpawnPosition()
    {
        float tempPosX;
        do
        {
            tempPosX = Random.Range(-_config.InitPosXRange, _config.InitPosXRange);
        } while (tempPosX >= prevPosX - _config.ExceptionRange && tempPosX <= prevPosX + _config.ExceptionRange);

        float tempPosY = Random.Range(_config.MinInitPosY, _config.MaxInitPosY);
        prevPosX = tempPosX;
        return new Vector3(tempPosX, tempPosY, _config.InitPosZ);
    }
}
