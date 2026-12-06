using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private EnemyRespawn[] enemies;
    void Start()
    {
        
    }

    public void ResetGame()
    {
        foreach (EnemyRespawn item in enemies)
        {
            item.ResetEnemy();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
