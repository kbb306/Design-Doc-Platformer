using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerPlayer : Spawnable {
	public float speed = 4.5f;
	public float jumpForce = 12.0f;
	private Vector3 spawnpoint;
	private BoxCollider2D box;
	private Rigidbody2D body;
	private Animator anim;
	public static List<Fruit> Inv = new List<Fruit>();

	


	void Start() {
		box = GetComponent<BoxCollider2D>();
		body = GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		spawnpoint = transform.position;
	}
	
	void Update() {
		float deltaX = (Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue()) * speed;
		Vector2 movement = new Vector2(deltaX, body.linearVelocity.y);
		body.linearVelocity = movement;
		Vector3 max = box.bounds.max;
		Vector3 min = box.bounds.min;
		Vector2 corner1 = new Vector2(max.x, min.y - .1f);
		Vector2 corner2 = new Vector2(min.x, min.y - .1f);
		Collider2D hit = Physics2D.OverlapArea(corner1, corner2);
		int jumps = 0;
		bool grounded = false;
		if (hit != null) {
			jumps += 1;
} 
	if (jumps >= 2) {
		grounded = true;
	}


		anim.SetFloat("speed",Mathf.Abs(deltaX));

		if (!Mathf.Approximately(deltaX, 0)) {
			transform.localScale = new Vector3(Mathf.Sign(deltaX), 1, 1);
}
		if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame){
	body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
}
	body.gravityScale = (grounded && Mathf.Approximately(deltaX, 0)) ? 0 : 1;

	MovingPlatform platform = null;
	if (hit != null) {
	platform = hit.GetComponent<MovingPlatform>();
	}
	if (platform != null) {
	transform.parent = platform.transform;
	} else {
	transform.parent = null;
	}


	}

	private void OnTriggerEnter(Collider C) {
        if (C.gameObject.tag == "Trap") {
            Spawn(spawnpoint);
        }
    }
    private void OnTriggerExit(Collider C) {
        if (C.gameObject.tag == "Trap") {
        }
	}
}
