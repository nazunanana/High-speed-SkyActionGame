using UnityEngine;

// ゲーム初期化　InputHandler生成
public class GameInitializer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Object.FindAnyObjectByType<InputHandler>() != null)
        {
            return;
        }

        // Resourcesフォルダからプレハブを読み込む
        // 引数の文字列はプレハブの名前と一致させる
        GameObject prefab = Resources.Load<GameObject>("InputSystem");

        if (prefab != null)
        {
            GameObject instance = Object.Instantiate(prefab);
            
            // シーンを跨いでも破棄されないように設定
            Object.DontDestroyOnLoad(instance);
                    }
        else
        {
            Debug.LogError("プレハブが見つかりません");
        }
    }
}
