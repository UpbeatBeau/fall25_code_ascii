using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Variables
    //public static instance for singleton
    public static PlayerController instance;

    //Awake happens first
    private void Awake()
    {
        //if instance hasnt been set
        if(instance == null)
        {
            //add this to dont destroy so we can load new scenes
            DontDestroyOnLoad(gameObject);
            //set instance to this
            instance = this;
        }
        //if instance has been set
        else
        {
            //destroy the newest object
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
