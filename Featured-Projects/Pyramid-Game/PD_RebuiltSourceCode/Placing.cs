using UnityEngine;

public class Placing : MonoBehaviour
{
	public GameObject placer;

	public GameObject brick;

	public bool canPlace;

	public bool snap;

	public float snapamount;

	public Transform snapAnchor;

	public Camera cam;

	public float EnsureMultiple(float num, float factor)
	{
		if (factor == 0f)
		{
			return num;
		}
		float num2 = num % factor;
		if (num2 == 0f)
		{
			return num;
		}
		return num - num2;
	}

	private void Controls()
	{
	}

	private void follow()
	{
		if (!snap)
		{
			placer.transform.position = new Vector3(cam.ScreenToWorldPoint(Input.mousePosition).x, cam.ScreenToWorldPoint(Input.mousePosition).y, 0f);
		}
		if (snap)
		{
			if (snapAnchor != null)
			{
				placer.transform.position = new Vector3(EnsureMultiple(cam.ScreenToWorldPoint(Input.mousePosition).x + snapAnchor.position.x, snapamount), EnsureMultiple(cam.ScreenToWorldPoint(Input.mousePosition).y + snapAnchor.position.y, snapamount), 0f);
			}
			if (snapAnchor == null)
			{
				placer.transform.position = new Vector3(EnsureMultiple(cam.ScreenToWorldPoint(Input.mousePosition).x, snapamount), EnsureMultiple(cam.ScreenToWorldPoint(Input.mousePosition).y, snapamount), 0f);
			}
		}
		if (placer.transform.position.z >= cam.transform.position.z)
		{
			cam.transform.position = new Vector3(0f, 0f, placer.transform.position.z - 10f);
		}
	}

	private void FixedUpdate()
	{
		gameObject.transform.localScale = brick.transform.localScale;
		follow();
	}

	public void Update()
	{
		if (canPlace)
		{
			Cursor.visible = false;
		}
		else
		{
			Cursor.visible = true;
		}
		if ((bool)GameObject.FindWithTag("Disaster") && Input.GetMouseButtonDown(0) && !GameObject.FindWithTag("Disaster").GetComponent<Disaster>().rdy)
		{
			place();
		}
	}

	private void place()
	{
		if (canPlace)
		{
			Object.Instantiate(brick, transform.position, transform.rotation);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		canPlace = false;
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		canPlace = true;
	}
}
