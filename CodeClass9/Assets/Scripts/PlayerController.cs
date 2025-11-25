using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Variables
    //public static instance for singleton
    public static PlayerController instance;

    public float speed = 4;

    private Vector3 position;

    public InputActionReference movement;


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
        position = movement.action.ReadValue<Vector2>() * speed * Time.deltaTime;
        transform.position += position;
    }
}
