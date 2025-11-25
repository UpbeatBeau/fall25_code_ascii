using UnityEngine;
using System.IO;

public class ASCIILevelLoader : MonoBehaviour
{
    //Variables

    //offset valued fo the level position
    public float xOffset;
    public float yOffset;

    //string to hold the file name
    public string fileName;
    //int to hold the level number
    private int currentLevel = 0;

    //add a variable for the player
    private GameObject currentPlayer;

    //var for the starting position
    private Vector2 startPos;

    //Property wrapping currentLevel into a new loaded level;
    public int CurrentLevel
    {
        get { return currentLevel; }
        set
        {
            currentLevel = value;
            LoadLevel();
            ResetPlayer();
        }
    }


    //Prefabs needed for the level loader
    public GameObject player;
    public GameObject wall;
    public GameObject obstacle;
    public GameObject goal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadLevel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //make an empty game object that holds the level
    public GameObject levelhold;

    public void LoadLevel()
    {
        //destroy old level object
        Destroy(levelhold);
        //create a new level object
        levelhold = new GameObject("Level");

        //build a level path to the currentLevel
        string current_file_path = Application.dataPath + "/Levels/" + fileName.Replace("Num", currentLevel + "");

        //pull the file contents into a string array
        //take each line and make it a different item in the array
        string[] fileLines = File.ReadAllLines(current_file_path);

        //make each line a seperate item in the array
        for (int y = 0; y < fileLines.Length; y++)
        {
            //get the line of text
            string lineText = fileLines[y];

            //separate the line into characters or letters
            char[] characters = lineText.ToCharArray();
            
            //loop through each char
            for(int x = 0; x < characters.Length; x++)
            {
                //get the current character
                char c = characters[x];

                //varibale for a new object
                GameObject newObj;



                //switch statement a bunch of if statements in a row
                switch (c)
                {
                    //if the letter is p in the text
                    case 'p':
                        //make a player gameobject
                        newObj = Instantiate<GameObject>(player);
                        //check if its the current player or make it the current player
                        if (currentPlayer == null)
                            currentPlayer = newObj;

                        //save the position as the starting position but use offsets
                        startPos = new Vector2(x + xOffset, -y + yOffset);
                        break;

                    //if the letter is w
                    case 'w':
                        //make a wall
                        newObj = Instantiate<GameObject>(wall);
                        break;
                    //if the letter is !
                    case '!':
                        // make an obstacle
                        newObj = Instantiate<GameObject>(obstacle);
                        break;
                    // if the letter is *
                    case '*':
                        //make the goal
                        newObj = Instantiate<GameObject>(goal);
                        break;
                        //if the letters are anything else
                    default:
                        //set the object to nothing
                        newObj = null; 
                        break;

                }

                //check if the new object is null or the player and if it is neither than make it a child of the level game object
                if (newObj != null)
                {
                    //check if it is the player
                    if (!newObj.name.Contains("Player"))
                    {
                        //make the level object the parent of the new object
                        newObj.transform.parent = levelhold.transform;
                    }

                    //set the position based on the position in the file
                    // add offsets
                    newObj.transform.position = new Vector3(x + xOffset, -y + yOffset, 0);
                }



            }

        }
    }

    public void ResetPlayer()
    {
        //return the player to the starting position
        currentPlayer.transform.position = startPos;
    }



}
