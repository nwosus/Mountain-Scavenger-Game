using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    public float Speed;
    public Text ItemCount;
    public Text Hints;
    public Transform playerCamera; // Assign the camera in the Inspector
    public GameObject continueButton;

    private AudioSource pickupSound;


    private int count;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Fetch RigidBpdy component you attacth from your Game Object 
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
       
        pickupSound = GetComponent<AudioSource>();

        continueButton.SetActive(false);
        
    }

    // Update is called once per frame

    void FixedUpdate()
    {
        Vector3 movement = Vector3.zero;

        // Move relative to the camera's facing direction
        if (Input.GetKey(KeyCode.UpArrow))
        {
            movement += playerCamera.forward;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            movement -= playerCamera.forward;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            movement -= playerCamera.right;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            movement += playerCamera.right;
        }

        // Flatten Y component to avoid flying when camera looks up
        movement.y = 0f;

        rb.linearVelocity = movement.normalized * Speed;

        HintText();
    }


    /* void FixedUpdate()
    {
         if (Input.GetKey(KeyCode.UpArrow))
         {
             //Move RigidBody frowards at constant speed for different arrows
             rb.linearVelocity = transform.forward * Speed;
         }
         if (Input.GetKey(KeyCode.DownArrow))
         {
             rb.linearVelocity = -transform.forward * Speed;

         }
         if (Input.GetKey(KeyCode.RightArrow))
         {
             rb.linearVelocity = transform.right * Speed;

         }
         if (Input.GetKey(KeyCode.LeftArrow))
         {
             rb.linearVelocity = -transform.right * Speed;

         }
    } */

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            count += 1;
            SetCountText();
            pickupSound.Play();

        }

        if (count >= 12)
            continueButton.SetActive(true);
    }
    void SetCountText()
    {
        ItemCount.text = "Items Collected:  " + count.ToString() + " /12 ";
    }
    void HintText()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Hints.text = "HINT: Water Wells are located near the mountain";
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            Hints.text = "HINT: Baby Deer walk with their mother";
        }
        else if (Input.GetKey(KeyCode.UpArrow))
        {
            Hints.text = "HINT: Axe is near wood storage";
        }
        else
        {
            Hints.text = "";
        }
    }
}