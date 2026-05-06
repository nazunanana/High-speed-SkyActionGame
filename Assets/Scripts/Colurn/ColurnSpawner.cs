using UnityEngine;
using System.Collections;

// 柱(障害物)を生成するスクリプト
public class ColurnSpawner : SpawnerBase<ColurnMovement>
{
    protected override float CalculateInterval()
    {
        float minInterval = _config.MinInterval;
        float maxInterval = _config.MaxInterval;

        if (gameData.Speed > 1.0f)
            return Random.Range(minInterval / gameData.Speed / 1.2f, maxInterval / gameData.Speed / 1.2f);
        else if (gameData.Speed < 0.6f)
            return Random.Range(minInterval / 0.6f, maxInterval / 0.6f);
        else
            return Random.Range(minInterval, maxInterval);
    }

    protected override Vector3 CalculateSpawnPosition()
    {
        float tempPosX;
        do
        {
            tempPosX = Random.Range(-_config.InitPosXRange, _config.InitPosXRange);
        } while (tempPosX >= prevPosX - _config.ExceptionRange && tempPosX <= prevPosX + _config.ExceptionRange);

        prevPosX = tempPosX;
        return new Vector3(tempPosX, _config.MinInitPosY, _config.InitPosZ);
    }

    protected override void InitializeMovement(ColurnMovement movement)
    {
        movement.ownerSpawner = this;
        movement.originalPrefab = prefab;
    }
}
