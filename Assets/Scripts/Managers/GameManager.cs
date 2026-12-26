using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float GameRuntime {  get; private set; }

    void Update()
    {
        GameRuntime += Time.deltaTime;
    }
}
