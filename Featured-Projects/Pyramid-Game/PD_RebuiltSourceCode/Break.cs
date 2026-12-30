using UnityEngine;

public class Break : MonoBehaviour
{
	public bool IMPORTANT;

	public GameObject Rmanager;

	public GameObject breakPiece;

	public int breakPieceAmount;

	public Transform[] spawnPos;

	public float health;

	public float minimumVelocityForDamage;

	public float vx;

	public float vy;

	public void Start()
	{
		Rmanager = GameObject.FindWithTag("Manager");
		InvokeRepeating("DelayedVelocityUpdate", 0f, 0.3f);
	}

	private void DelayedVelocityUpdate()
	{
		vx = gameObject.GetComponent<Rigidbody2D>().velocity.x;
		vy = gameObject.GetComponent<Rigidbody2D>().velocity.y;
	}

	private void Crack()
	{
		if ((bool)breakPiece)
		{
			for (int i = 0; i < breakPieceAmount; i++)
			{
				Object.Instantiate(breakPiece, spawnPos[i].transform.position, transform.rotation);
			}
		}
		if (IMPORTANT)
		{
			Rmanager.GetComponent<RoundManager>().GameOverSound();
			Rmanager.GetComponent<RoundManager>().gameOver = true;
		}
		Object.Destroy(gameObject);
	}

	public void OnCollisionEnter2D(Collision2D other)
	{
		if ((bool)other.gameObject.GetComponent<Rigidbody2D>())
		{
			if ((bool)other.gameObject.GetComponent<Break>())
			{
				if (Mathf.Abs(other.gameObject.GetComponent<Break>().vx) > minimumVelocityForDamage)
				{
					Rmanager.GetComponent<RoundManager>().hit();
					health -= 10f;
				}
				if (Mathf.Abs(other.gameObject.GetComponent<Break>().vy) > minimumVelocityForDamage)
				{
					health -= 10f;
				}
			}
			if (Mathf.Abs(vx) > minimumVelocityForDamage)
			{
				health -= 10f;
			}
			if (Mathf.Abs(vy) > minimumVelocityForDamage)
			{
				health -= 10f;
			}
		}
		if (health <= 0f)
		{
			Crack();
		}
	}
}
