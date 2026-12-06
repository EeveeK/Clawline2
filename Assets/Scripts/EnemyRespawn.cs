using UnityEngine;

public class EnemyRespawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector3 spawnPosition;
    private SpriteRenderer spriteRenderer;
    private Collider2D enemyCollider;
    void Start()
    {
        spawnPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();
    }

    public void Die()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (enemyCollider != null) enemyCollider.enabled = false;
    }

    public void ResetEnemy()
    {
        transform.position = spawnPosition;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (enemyCollider != null) enemyCollider.enabled = true;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
