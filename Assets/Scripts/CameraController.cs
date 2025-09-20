using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
	[SerializeField] private Transform target;

	private Vector3 initialOffset;

	private void Start()
	{
		initialOffset = transform.position - target.position;
	}

	private void FixedUpdate()
	{
		Vector3 targetPosition = target.position + initialOffset;
		transform.position = new Vector3(targetPosition.x, transform.position.y, transform.position.z);
	}
}
