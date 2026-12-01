// Code inspired by: https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Vector2.MoveTowards.html
// By: Samy Katibi

/* Instructions:
 * Put this script inside an object (a.k.a. Transform).
 * Create 2 or more other transforms to serve as waypoints to travel between.
 * Put all transforms inside the array thing that shows up inside the Unity Inspector, under the script header.
 * Customize the stats if you wish.
 * Then run the script.
 * NOTE: This script does NOT yet check for collision.
 */

// TODO: collision = gameover.
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class Patrol : MonoBehaviour
{
    [Header("Waypoints")]
    // Array that holds all the waypoints to travel to (in descending order).
    public Transform[] waypoints;

    [Header("Stats")]
    // Float that is used to calculate the speed at which the officer will travel.
    public float speed = 15.0f;

    // Integer describing how far away the sprite must approach the waypoint before it has been considered as reached.
    public float tolerance = 3.0f;

    // This is a boolean that controls whether patrol behavior should happen. Controlled by GameManagerScript. Read only.
    public bool active = true;

    // This variable is used to detect if the player is touching the sightline. Please do not modify it except to point to the sight object.
    public Transform sight;

    // This variable stores information about if the player collided with the sight object. Read only.
    public bool coll_state;

    // This variable shall control the state of the officer. Please do not modify from Inspector.
    /*
        * 0 = Calm state, the officer is patrolling. 
        * 1 = Alert state, the officer is chasing.
     */
    public int state = 0;

    // Integer describing which waypoint in the array that the officer will try to move towards.
    private int dest = 0;
    private int direction = 1; 

    // Variable that should be set to the player Transform.
    private Transform player;

    // Variable used to wait for a certain amount of time.
    private float timer;

    // Variable that controls how long the player must be inside the offier's sight before the officer switches states.
    public float attentionSpan = 0.5F;

    private GameManagerScript gm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").transform;
        sight = transform.Find("Sight");
        gm = GameObject.FindFirstObjectByType<GameManagerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        active = gm.active;
        if (!active)
        {
            return;
        }
        
        // Function to record the time the player entered the sight cone.
        if(coll_state && timer == 0 && state == 0)
        {
            timer = Time.time;
            //Debug.Log("Player spotted.");
        }
        // Function to record the time the player exited the sight cone.
        if(!coll_state && timer == 0 && state == 1)
        {
            timer = Time.time;
            //Debug.Log("Player lost.");
        }
        
        // Function to wait for a certain amount of time until after the player is seen to pursue them or ignore them.
        if(timer != 0 && (Time.time - timer > attentionSpan))
        {
            timer = 0;
            if(state == 0 && coll_state)
            {
                state = 1;
                //Debug.Log("Toggling to attack mode");
            }
            else
            {
                state = 0;
                //Debug.Log("Toggling to patrol mode");
            }
        }

        // If the number of waypoints is empty.
        if(waypoints.Length == 0)
        {
            // I have no where to go.
            // Delete this if part IF the officer should be stationary instead of patrolling.
            Debug.Log("I don't know where to go!");
            Debug.Log(transform.name);
            return;
        }
        
        float step = speed * Time.deltaTime;

        if (state == 0)
        {
            // Take a step towards the destination.
            transform.position = Vector2.MoveTowards(transform.position, waypoints[dest].position, step);
            if (sight != null)
                sight.rotation = Quaternion.FromToRotation(Vector3.up, waypoints[dest].position - transform.position);
        }

        // If we are close to the destination, set a new destination.
        if(state == 0 && Vector2.Distance(transform.position, waypoints[dest].position) < tolerance)
        {
            

            if(dest == waypoints.Length -1) // If we have reached the end of the waypoints or the begging it reverses
            {
                direction = -1;

            }else if (dest == 0)
            {
                direction = 1;
            }
            dest += direction;// mov to next waypoint
        }

        // Pursuit time.
        if(state == 1)
        {
            if (sight != null)
                sight.rotation = Quaternion.FromToRotation(Vector3.up, player.position - transform.position);
            transform.position = Vector2.MoveTowards(transform.position, player.position, step);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.name == "Player" && gm.active)
        {
            gm.death = true;
        }
    }
}
