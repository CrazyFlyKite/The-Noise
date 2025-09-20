using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
	[SerializeField] private float loudnessThreshold = 0.1f;
	[SerializeField] private float jumpForce = 7f;
	[SerializeField] private float loudnessSensitivity = 10f;
	[SerializeField] private AudioLoudnessDetection detector;
	[SerializeField] private float jumpCooldown = 0.2f;
	[SerializeField] private float forwardSpeed = 3f;

	private new Rigidbody2D rigidbody;
	private float lastJumpTime;

	private void Awake()
	{
		rigidbody = GetComponent<Rigidbody2D>();
	}

	private void FixedUpdate()
	{
		rigidbody.velocity = new Vector2(forwardSpeed, rigidbody.velocity.y);
	}

	private void Update()
	{
		if (Time.time - lastJumpTime >= jumpCooldown && detector.GetLoudnessFromMicrophone() * loudnessSensitivity >= loudnessThreshold)
		{
			rigidbody.velocity = new Vector2(rigidbody.velocity.x, jumpForce);
			lastJumpTime = Time.time;
		}
	}

    private void OnTriggerEnter2D(Collider2D other)
    {
		if (other.CompareTag("Enemies"))
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
