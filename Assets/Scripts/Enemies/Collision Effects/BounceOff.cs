using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BounceOff : MonoBehaviour
{

    public GameObject headCheck;
    public LayerMask whatIsPlayer;
    public float overlapCapsuleX = 0.8f;
    public float overlapCapsuleY = 0.25f;
    public bool didPlayerTouchHeadCheck = false;

    public AudioSource bounceAudio;
    private Rigidbody2D playerRb;
    [Range(0, 80.0f)] [SerializeField] private float bounceStrength = 40.0f;

    void Awake()
    {
        if (headCheck == null)
        {
            Transform head = transform.Find("HeadCheck");
            if (head != null) headCheck = head.gameObject;
        }

        if (whatIsPlayer.value == 0)
        {
            whatIsPlayer = LayerMask.GetMask("Player");
        }
    }

    // Start is called before the first frame update
    // Ganti void Start() di BounceOff.cs
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerRb = playerObj.GetComponent<Rigidbody2D>();
        }
        else
        {
            Debug.LogError("BounceOff: Objek dengan Tag 'Player' tidak ditemukan!");
        }

        if (bounceAudio == null)
            bounceAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    public void Run()
    {
        didPlayerTouchHeadCheck = DidPlayerJumpOntoHead();

        if (didPlayerTouchHeadCheck)
        {
            BounceUp();
            KillSelf();
        }
    }

    private bool DidPlayerJumpOntoHead()
    {
        //SpriteRenderer enemySprite = gameObject.GetComponent<SpriteRenderer>();
        Vector2 overlapCapsule = new Vector2(
            overlapCapsuleX,
            overlapCapsuleY);

        return Physics2D.OverlapCapsule(
            headCheck.transform.position,       // Point
            overlapCapsule,                     // Capsule Size
            CapsuleDirection2D.Horizontal,      // Direction of capsule
            0.0f,                               // Angle
            whatIsPlayer);                      // Layer mask

    }

    private void BounceUp()
    {
        if (playerRb != null)
        {
            playerRb.velocity = Vector2.zero;
            playerRb.AddForce(Vector2.up * bounceStrength, ForceMode2D.Impulse);
        }

        if (bounceAudio != null && bounceAudio.clip != null)
        {
            bounceAudio.Play();
        }
    }

    private void KillSelf()
    {
        InGameUIController.AddScore(100); // Tambah Score loncat musuh
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
        Destroy(this.gameObject, 1.0f);
    }

    private void DisableKnockBack()
    {
        Knockback script = GetComponent<Knockback>();
        script.enabled = false;
    }

}
