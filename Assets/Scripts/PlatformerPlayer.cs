using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerPlayer : Spawnable {
	public float speed = 4.5f;
	public float jumpForce = 12.0f;
	public int maxJumps = 2;
	private int jumpsUsed = 0;
	public float wallJumpForceX = 8f;
	public float wallJumpForceY = 12f;
	public float wallJumpDuration = 0.2f;

	private float wallJumpTimer = 0f;
	private bool touchingLeftWall;
	private bool touchingRightWall;

	private Vector3 spawnpoint;
	private BoxCollider2D box;
	private Rigidbody2D body;
	private Animator anim;
	[SerializeField] private LayerMask groundLayer;
	
	


	void Start() {
		box = GetComponent<BoxCollider2D>();
		body = GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		spawnpoint = transform.position;
	}
	
	void Update() {
		float deltaX = (Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue()) * speed;
		wallJumpTimer -= Time.deltaTime;

		if (wallJumpTimer <= 0f) {
			Vector2 movement = new Vector2(
				deltaX, body.linearVelocity.y
			);

			body.linearVelocity = movement;
}
		Vector3 max = box.bounds.max;
		Vector3 min = box.bounds.min;
		Vector2 corner1 = new Vector2(max.x, min.y - .1f);
		Vector2 corner2 = new Vector2(min.x, min.y - .1f);
		Bounds bounds = box.bounds;

		Vector2 feet = new Vector2(
			bounds.center.x,
			bounds.min.y - 0.08f
		);

		Vector2 feetSize = new Vector2(
			bounds.size.x * 0.8f,
			0.1f
		);

		Collider2D hit = Physics2D.OverlapBox(
			feet, feetSize, 0f, groundLayer
		);

		bool grounded = hit != null;
		Vector2 wallSize = new Vector2(
		0.1f,
		bounds.size.y * 0.8f
	);

	Vector2 leftWall = new Vector2(
		bounds.min.x - 0.05f,
		bounds.center.y
	);

	Vector2 rightWall = new Vector2(
		bounds.max.x + 0.05f,
		bounds.center.y
	);

	touchingLeftWall = Physics2D.OverlapBox(
		leftWall, wallSize, 0f, groundLayer
	) != null;

touchingRightWall = Physics2D.OverlapBox(
    rightWall, wallSize, 0f, groundLayer
) != null;
		anim.SetFloat("speed",Mathf.Abs(deltaX));

		if ( wallJumpTimer <= 0f && !Mathf.Approximately(deltaX, 0)) {
			GetComponent<SpriteRenderer>().flipX = deltaX < 0;
		}

		if (grounded && body.linearVelocity.y <= 0f) {
    		jumpsUsed = 0;
		}

		if (Keyboard.current.spaceKey.wasPressedThisFrame) {
			if (grounded && jumpsUsed == 0) {
				body.AddForce(Vector2.up * jumpForce,
							ForceMode2D.Impulse);

				jumpsUsed = 1;
				grounded = false;
				anim.SetTrigger("jump");
			}

			else if (!grounded &&
			wallJumpTimer <= 0f &&
			(touchingLeftWall || touchingRightWall)) {

			float direction = touchingLeftWall ? 1f : -1f;

			body.linearVelocity = Vector2.zero;

			body.AddForce(
				new Vector2(
					direction * wallJumpForceX,
					wallJumpForceY
				),
				ForceMode2D.Impulse
			);

			wallJumpTimer = wallJumpDuration;
			jumpsUsed = 1;

			GetComponent<SpriteRenderer>().flipX = direction < 0;

			anim.SetTrigger("walljump");
}

			else if (jumpsUsed == 1 && jumpsUsed < maxJumps) {
				body.linearVelocity = new Vector2(
					body.linearVelocity.x, 0f
				);

				body.AddForce(Vector2.up * jumpForce,
							ForceMode2D.Impulse);

				jumpsUsed = 2;
				grounded = false;
				anim.SetTrigger("doublejump");
			}
		}

		anim.SetBool("grounded", grounded);
		anim.SetFloat("verticalSpeed", body.linearVelocity.y);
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

	private void OnTriggerEnter2D(Collider2D C) {
        if (C.gameObject.tag == "Trap") {
            Spawn(spawnpoint);
        }
    }
    private void OnTriggerExit2D(Collider2D C) {
        if (C.gameObject.tag == "Trap") {
        }
	}

	public override void Spawn(Vector3 point) {
		body.linearVelocity = Vector2.zero;
		body.angularVelocity = 0f;

		jumpsUsed = 0;
    	anim.ResetTrigger("jump");
    	anim.ResetTrigger("doublejump");
		wallJumpTimer = 0f;
		anim.ResetTrigger("walljump");

		// Death animation here
		base.Spawn(point);
	}
}
