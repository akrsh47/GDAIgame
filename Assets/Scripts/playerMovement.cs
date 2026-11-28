using JetBrains.Annotations;
using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class playerMovement : MonoBehaviour
{

    Rigidbody2D rb;
    SpriteRenderer sp;
    public float playerSpeed = 5f;
    
    public Vector2 direction;

    [SerializeField] private Animator animator;

    private static readonly int isRunXHash = Animator.StringToHash("isRunX");
    private static readonly int isRunXYHash = Animator.StringToHash("isRunXY");


    [SerializeField]private InputAction moveAction;

   

    Vector3 scale;

    // control settings


    [SerializeField] private GameObject loseMenu;



    [SerializeField]private TextMeshProUGUI scoreText;

    public static bool isLost=false;


    private void OnEnable()
    {
        moveAction.Enable();
    }









    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        sp = gameObject.GetComponent<SpriteRenderer>();


    }

    private void Start()
    {
        scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);

    

    }

    void Update()
    {



        //animation function
        HandleAnimation();

        direction = moveAction.ReadValue<Vector2>();

        if(direction.x < 0)
        {
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else if (direction.x > 0)
        {
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        

      
       


    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * playerSpeed;
    }



    void HandleAnimation()
    {
        // running animations
        if (direction.x > 0 || direction.x < 0 || direction.y < 0)
        {
            animator.SetBool(isRunXHash, true);

        }
        else
        {
            animator.SetBool(isRunXHash, false);

        }
        if ((direction.y > 0) && (direction.x > 0 || direction.x < 0))
        {
            animator.SetBool(isRunXYHash, true);
        }
        else if (direction.y >0)
        {
            animator.SetBool(isRunXYHash, true);

        }
        else
        {
            animator.SetBool(isRunXYHash, false);
        }

        

       

        

    }





    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            
            isLost = true;
            Destroy(gameObject);

        }
    }


   








}

