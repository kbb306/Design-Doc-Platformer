using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour {
	public Transform target;
	public float smoothTime = 0.2f;
	[Tooltip("Horizontal distance from the player: positive moves right, negative moves left")]
	[SerializeField] private float horizontalOffset = 0f;
	[Tooltip("Vertical distance from the player: positive moves up, negative moves down")]
	[SerializeField] private float verticalOffset = 0f;

	private Vector3 velocity = Vector3.zero;

	// Use this for initialization
	void Start() {
		
	}
	
	// Update is called once per frame
	void LateUpdate() {
		Vector3 targetPosition = new Vector3(target.position.x + horizontalOffset, target.position.y + verticalOffset, transform.position.z);
		transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
	}
}
