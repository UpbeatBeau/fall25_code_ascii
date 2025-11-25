using UnityEngine;

public class GoalScript : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Increase the Scene Property in the ASCIILevelLoader script
        //referenced through the GameManager Singleton
        GameManager.instance.GetComponent<ASCIILevelLoader>().CurrentLevel++;
       
    }
}
