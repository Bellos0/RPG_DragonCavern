using UnityEngine;

public class MapMove : MonoBehaviour
{

 //   [SerializeField] private PlayerScript playerScript;
    Rigidbody2D rb;



    private void Awake()
    {
        // playerScript = GetComponent<PlayerScript>();
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // rb.velocity = (-1)*playerScript.PlayerVelocity();
    }
    private void FixedUpdate()
    {
        Vector2 playerVel = PlayerScript.Instance.PlayerVelocity();
        rb.velocity = -playerVel*5;
       // Debug.Log("map move");
    }

}
