using UnityEngine;

public class TargetCollision : MonoBehaviour
{
    public int points = 10;  
    private Renderer targetRenderer;
    public Color hitColor = Color.red; 
    void Start()
    {
        targetRenderer = GetComponent<Renderer>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball")) 
        {
            
            if (targetRenderer != null)
            {
                targetRenderer.material.color = hitColor; 
            }

            
            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.IncreaseScore(points); 
            }
        }
    }
}
