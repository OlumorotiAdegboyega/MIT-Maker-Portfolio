using UnityEngine;

public class Disaster : MonoBehaviour
{
	public string disasterName;

	public RoundManager RManager;

	public float DestroyTime = 5f;

	public float OpenTime;

	public bool rdy;

	[Header("Wave Settings")]
	public Vector2 speed;

	public float damage;

	[Header("Flood Settings")]
	public float maximumWeight;

	public float floatingForce;

	public Vector2 riseSpeed;

	[Header("Hail Settings)")]
	public GameObject hailObject;

	public float spawnTimeDifference;

	public int amountPerSpawn;

	public float differenceFromPoint;

	public float differenceFromHeight;

	private void Start()
	{
		RManager = GameObject.FindWithTag("Manager").GetComponent<RoundManager>();
		Invoke("rdyUp", OpenTime);
	}

	public void TimedDestroy()
	{
		Object.Destroy(gameObject);
	}

	public void rdyUp()
	{
		rdy = true;
		Invoke("TimedDestroy", DestroyTime);
		if (disasterName == "hail")
		{
			InvokeRepeating("hail", 0f, spawnTimeDifference);
		}
	}

	private void Update()
	{
		if (rdy)
		{
			if (disasterName == "wave")
			{
				gameObject.transform.position = new Vector3(gameObject.transform.position.x + speed.x / 20f / 8f, gameObject.transform.position.y + speed.y / 20f / 8f, 0f);
			}
			if (disasterName == "flood")
			{
				gameObject.transform.position = new Vector3(gameObject.transform.position.x + riseSpeed.x / 20f / 8f, gameObject.transform.position.y + riseSpeed.y / 20f / 8f, 0f);
			}
		}
	}

	private void OnDestroy()
	{
		RManager.interRound = true;
	}

	private void wave(GameObject target)
	{
		if (rdy && disasterName == "wave" && (bool)target.gameObject.GetComponent<Rigidbody2D>())
		{
			Vector2 vector = new Vector2(target.gameObject.transform.position.x - gameObject.transform.position.x, target.gameObject.transform.position.y - (gameObject.transform.position.y - Random.Range(-3f, 3f)));
			target.gameObject.GetComponent<Rigidbody2D>().AddForce(vector.normalized * (damage * (40f * Random.Range(0.7f, 1.3f))));
		}
	}

	private void hail()
	{
		if (rdy && disasterName == "hail")
		{
			for (int i = 0; i < amountPerSpawn; i++)
			{
				Object.Instantiate(position: new Vector2(Random.Range(gameObject.transform.position.x + differenceFromPoint, gameObject.transform.position.x - differenceFromPoint), Random.Range(gameObject.transform.position.y + differenceFromHeight, gameObject.transform.position.y - differenceFromHeight)), original: hailObject, rotation: Quaternion.identity, parent: gameObject.transform);
			}
		}
	}

	private void flood(GameObject target)
	{
		if (rdy && disasterName == "flood" && target.gameObject.GetComponent<Rigidbody2D>().mass <= maximumWeight)
		{
			Debug.Log("AYO");
			target.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
			target.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * (floatingForce * 70f));
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (rdy)
		{
			wave(other.gameObject);
			flood(other.gameObject);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (rdy)
		{
			wave(other.gameObject);
			flood(other.gameObject);
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (rdy)
		{
			flood(other.gameObject);
		}
	}
}
