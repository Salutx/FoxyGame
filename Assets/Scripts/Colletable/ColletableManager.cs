using UnityEngine;

public class Colletable : MonoBehaviour
{
    public int amount = 10;
    public string colletableType = "coin";

    public int bobbingVelocity = 1;
    public float bobbingAmount = 0.1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobbingVelocity) * bobbingAmount;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddPoints(amount);
            AudioManager.instance.PlaySFX("collect");
            Destroy(gameObject);
        }
    }
}