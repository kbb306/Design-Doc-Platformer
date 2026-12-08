using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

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
	[SerializeField] private Vector3 normalScale = Vector3.one;
	[SerializeField] private float spawnDuration = 2.5833333f;
	[SerializeField] private float despawnDuration = 2.5833333f;

	[SerializeField] private int fallDeathDistance = 3;
	private float fallDeathY = float.NegativeInfinity;

	private int lives = 3;
	private bool respawning = false;
	private ResizeInator resize;
		
	


	void Awake() {
		box = GetComponent<BoxCollider2D>();
		body = GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		spawnpoint = transform.position;
		resize = GetComponent<ResizeInator>();
		CalculateFallBoundary();
		//Spawn(spawnpoint);
	}
	
	void Update() {

		if (respawning || GameManager.Instance.levelComplete) {
        return;
    	}

		 if (transform.position.y < fallDeathY)
    {
        Die();
        return;
    }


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

		if (!grounded && jumpsUsed > 1 && body.linearVelocity.y < 0f)
		{
			body.gravityScale = 1.5f;
		}
		else
		{
			body.gravityScale = 1.0f;
		}

		if (Keyboard.current.spaceKey.wasPressedThisFrame) {
			if (grounded && jumpsUsed == 0) {
				body.AddForce(Vector2.up * jumpForce,
							ForceMode2D.Impulse);

				jumpsUsed = 1;
				grounded = false;
				anim.SetTrigger("jump");
				AudioManager.Instance.PlayJump();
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
			AudioManager.Instance.PlayJump();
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
				AudioManager.Instance.PlayJump();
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

	private void CalculateFallBoundary()
{
    fallDeathY = float.PositiveInfinity;

    foreach (Tilemap tilemap in
        FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
    {
        if (tilemap.gameObject.scene != gameObject.scene)
            continue;

        if ((groundLayer.value &
            (1 << tilemap.gameObject.layer)) == 0)
            continue;

        if (tilemap.GetComponent<TilemapCollider2D>() == null)
            continue;

        foreach (Vector3Int cell in
            tilemap.cellBounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(cell))
                continue;

            Vector3Int deathCell =
                cell + Vector3Int.down * fallDeathDistance;

            float deathY = tilemap.CellToWorld(deathCell).y;

            fallDeathY = Mathf.Min(fallDeathY, deathY);
        }
    }

    if (float.IsPositiveInfinity(fallDeathY))
    {
        fallDeathY = float.NegativeInfinity;
        Debug.LogWarning("No ground tiles found!");
    }
}

	public void Die() {
    if (respawning || GameManager.Instance.levelComplete) {
        return;
    }

	

    respawning = true;

    transform.parent = null;

    body.linearVelocity = Vector2.zero;
    body.angularVelocity = 0f;
    body.simulated = false;

    anim.ResetTrigger("jump");
    anim.ResetTrigger("doublejump");
    anim.ResetTrigger("walljump");
    anim.ResetTrigger("spawn");

    anim.SetTrigger("despawn");
	AudioManager.Instance.PlayDeath();

    resize.AnimateScale(
        Vector3.zero, despawnDuration
    );

	lives -= 1;
	UIManager.Instance.UpdateLives(lives);
}

	private void OnTriggerEnter2D(Collider2D C) {
        if (C.gameObject.tag == "Trap") {
            Die();
        }
		if (C.gameObject.tag == "Respawn")
		{
			spawnpoint = transform.position;
			C.gameObject.GetComponent<Animator>().SetTrigger("touch");
		}
    }
    private void OnTriggerExit2D(Collider2D C) {
        if (C.gameObject.tag == "Trap") {
        }
	}

	public override void Spawn(Vector3 point) {
    respawning = true;

    transform.parent = null;

    body.linearVelocity = Vector2.zero;
    body.angularVelocity = 0f;
    body.simulated = false;

    jumpsUsed = 0;
    wallJumpTimer = 0f;
    touchingLeftWall = false;
    touchingRightWall = false;

    anim.ResetTrigger("jump");
    anim.ResetTrigger("doublejump");
    anim.ResetTrigger("walljump");
    anim.ResetTrigger("despawn");

    anim.SetFloat("speed", 0f);
    anim.SetFloat("verticalSpeed", 0f);
    anim.SetBool("grounded", false);

    transform.localScale = Vector3.zero;

    base.Spawn(point);

    anim.SetTrigger("spawn");
	AudioManager.Instance.PlayRespawn();

    resize.AnimateScale(
        normalScale, spawnDuration
    );
}

public void FinishSpawn() {
    transform.localScale = normalScale;

    body.simulated = true;
    respawning = false;
}

public void FinishDespawn()
{
    if (lives <= 0)
    {
        GameManager.Instance.GameOver();
        return;
    }

    Spawn(spawnpoint);
}


}
