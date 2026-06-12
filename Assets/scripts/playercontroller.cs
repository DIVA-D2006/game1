using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine

public class playercontroller : MonoBehaviour
{
    Effector2D obsEffect;
    Button restartButton;
    public GameObject explosionEffect;
    Label scoreText;
    float score = 0f;
    float scoreMultiplier = 10f;
    float elapsedTime = 0f;
    public float thrustForce = 1f;
    public float maxSpeed = 50f;
    Rigidbody2D rb;
    public UIDocument uiDocument;
    public GameObject boosterFlame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("restartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked+=reloadScene;
    }

    // Update is called once per frame
    void Update()
    {



        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        Debug.Log("Score: " + score);
        scoreText.text = "score: " + score;

        if (Mouse.current.leftButton.isPressed)
        {
            //calculate mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;
            //move player in direction of mouse
            transform.up = direction;
            rb.AddForce(direction * thrustForce);
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            boosterFlame.SetActive(true);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            boosterFlame.SetActive(false);
        }

    }

        void OnCollisionEnter2D(Collision2D collision)
        {
        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
        Vector2 contactPoint = collision.GetContact(0).point; 
        GameObject obsEffect = Instantiate(obsEffectPrefab, contactPoint, Quaternion.identity);

 // Destroy the effect after 1 second
   Destroy(obsEffect, 1f);
        }
    void reloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
 


}


