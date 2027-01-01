using UnityEngine;

public class PlayerView : MonoBehaviour
{
    public GameObject Player;
    private Vector3 offset;
    public float lookspeed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - Player.transform.position;
    }

    void Update()
    {
        // Match rotation first
        transform.rotation = Player.transform.rotation;

        float lookDirection = 0f;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKey(KeyCode.RightArrow)) lookDirection = 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) lookDirection = -1f;

            // Turn around 180°
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                Player.transform.Rotate(0f, 180f, 0f);
            }
        }

        if (lookDirection != 0f)
        {
            Player.transform.Rotate(0f, lookDirection * lookspeed * Time.deltaTime, 0f);
        }

        // Keep camera in correct position relative to the player
        transform.position = Player.transform.position + Player.transform.rotation * offset;
    }
}







/* void Start()
{
    offset = transform.position - Player.transform.position;
}

// Update is called once per frame
void Update()
{
    // Keep camera following the player
    transform.position = Player.transform.position + offset;

    float lookDirection = 0f;

    // Handle left/right rotation with Shift + Arrow keys
    if (Input.GetKey(KeyCode.LeftShift))
    {
        if (Input.GetKey(KeyCode.RightArrow)) lookDirection = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) lookDirection = -1f;

        // Simulate full 180° turnaround with Down Arrow
        if (Input.GetKey(KeyCode.DownArrow))
        {
            Player.transform.Rotate(0f, 180f, 0f);
        }
    }

    // Apply left/right turning smoothly
    if (lookDirection != 0f)
    {
        Player.transform.Rotate(0f, lookDirection * lookspeed * Time.deltaTime, 0f);
    }

    // Optional: Recalculate offset if player rotation affects the camera angle
    offset = Quaternion.Euler(0f, lookDirection * lookspeed * Time.deltaTime, 0f) * offset;
}
} */


