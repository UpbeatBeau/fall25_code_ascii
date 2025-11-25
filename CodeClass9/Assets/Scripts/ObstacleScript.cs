using UnityEngine;

public class ObstacleScript : MonoBehaviour
{
    //if this object gets hit
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //check if it hits the player
        if (collision.gameObject.name.Contains("Player"))
        {
            //call the ResetPlayer function in the ASCIILevelLoader script using the GameManager Singleton
            GameManager.instance.GetComponent<ASCIILevelLoader>().ResetPlayer();
        }
    }
}
