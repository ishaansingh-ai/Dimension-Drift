using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("Hit: " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("OBSTACLE DETECTED");

            GameManager.Instance.GameOver();
        }
    }
}