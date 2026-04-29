using UnityEngine;

public class TraceInstantiate : MonoBehaviour
{
    void Update()
    {
        // ヒエラルキーからその名前のオブジェクトを探す
        GameObject found = GameObject.Find("InputSystem(Clone)");
        
        if (found != null)
        {
            // 見つかった瞬間に、その時のスタックトレース（呼び出し履歴）を出す
            Debug.Log($"[捜査報告] {found.name} を発見しました！生成ルート：\n" + System.Environment.StackTrace);
            
            // 何度も出ないようにこのスクリプトを自壊させる
            Destroy(this);
        }
    }
}