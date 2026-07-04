using UnityEngine;

public class Heart : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 dragOffset;
    Rigidbody2D rb;
    private Camera mainCamera;
    public bool isFadindAnObject = false;
    [SerializeField] private GameObject GameManagerObject;
    GameManager gameManager;

    [SerializeField] private float returnSpeed = 5f;

    private bool isDragging = false;
    public bool didCollideWithGoodObject = false;
    public bool IsCollidingWithAnyObject = false;
    public bool AGoodObjectWasDestroyed = false;

    void Start()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;

        rb = GetComponent<Rigidbody2D>();
        gameManager = GameManagerObject.GetComponent<GameManager>();
    }

    void OnMouseDown()
    {
        if(didCollideWithGoodObject)
        {
            return;
        }
            isDragging = true;

            Vector3 mouseWorldPos = GetMouseWorldPosition();
            dragOffset = transform.position - mouseWorldPos;
    }

    void OnMouseDrag()
    {
        if(IsCollidingWithAnyObject)
        {
            return;
        }
        Vector2 mouseWorldPos = GetMouseWorldPosition();
        rb.MovePosition(mouseWorldPos + (Vector2)dragOffset);
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
{
    if (IsCollidingWithAnyObject)
    {
        MoveTowardsCenter();
        return;
    }

    if (!isDragging)
    {
        MoveTowardsCenter();
    }
}

    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(mainCamera.transform.position.z);
        return mainCamera.ScreenToWorldPoint(mousePos);
    }

    public void MoveTowardsCenter()
    {
        rb.MovePosition(Vector2.MoveTowards(
            transform.position,
            startPosition,
            returnSpeed * Time.deltaTime
        ));
    }
    /// <summary>
    /// Sent when another object enters a trigger collider attached to this
    /// object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        IsCollidingWithAnyObject = true;
        isDragging = false; // Stop dragging when colliding with an object
        if (other.CompareTag("Good"))
        {
            didCollideWithGoodObject = true;
            StartCoroutine(FadeAndDestroy(other.gameObject, 1f)); // 1 second fade
            float newGameTime = gameManager.timer.gameTime + (1f/3f); // Increase timer by 1 second
            gameManager.timer.SetNewGameTimer(newGameTime);
        }
        else if (other.CompareTag("Bad"))
        {
            gameManager.timer.SetNewGameTimer(--(gameManager.timer.gameTime));
        }
    }
    // private void OnTriggerStay2D() {
    //     IsCollidingWithAnyObject = true;
    // }

    private void OnTriggerExit2D()
    {
        IsCollidingWithAnyObject = false;
    }
    private System.Collections.IEnumerator FadeAndDestroy(GameObject obj, float duration)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        isFadindAnObject = true;

        if (sr == null)
            yield break;

        float elapsed = 0f;
        Color startColor = sr.color;
        obj.GetComponent<Collider2D>().enabled = false; // Disable collider to prevent multiple triggers

        while (elapsed < duration)
        {
            if (sr == null)
                yield break;
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }
        IsCollidingWithAnyObject = false;
        didCollideWithGoodObject = false;
        isFadindAnObject = false;

        if (obj != null)
        {
            gameManager.NotifyObjectDestroyed(obj);
            Destroy(obj);
            AGoodObjectWasDestroyed = true;
        }
            
    }

}
