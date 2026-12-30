using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Transform currentCheckpoint;
    private Health playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
    }

    public void Respawn1()
    {
        if (currentCheckpoint == null)
        {
            return; 
        }

        playerHealth.Respawn();
        transform.position = currentCheckpoint.position;
             
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "checkpoint")
        {
            currentCheckpoint = collision.transform;
            collision.GetComponent<Collider2D>().enabled = false;
        }

    }

}
