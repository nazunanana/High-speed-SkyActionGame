using UnityEngine;
using UnityEngine.UI;

public class WallController : MonoBehaviour
{
    [SerializeField] private GameObject right_wall;
    [SerializeField] private GameObject left_wall;


    internal void Initialize()
    {
        right_wall.SetActive(true);
        left_wall.SetActive(true);
    }

    internal void Stop()
    {
        right_wall.SetActive(false);
        left_wall.SetActive(false);
    }
}
