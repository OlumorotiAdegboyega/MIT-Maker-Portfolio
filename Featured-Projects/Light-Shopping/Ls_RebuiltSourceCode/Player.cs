using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
	public float speed;

	public Rigidbody2D rb;

	public Shelfing currentShelf;

	public bool shelfing;

	public GameObject selectMouse;

	public Sprite clickSprite;

	public Sprite clickSpriteUp;

	public int[] takenItems;

	public int cartPrice;

	public int score;

	private GameObject UIs;

	public GameObject notif;

	public bool cd;

	private void Start()
	{
		InvokeRepeating("RDYcd", 0.8f, 0.8f);
		UIs = GameObject.FindWithTag("FUI");
	}

	public void deact()
	{
		gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			SceneManager.LoadScene(1);
		}
		if (!shelfing)
		{
			UIs.SetActive(value: true);
		}
		else
		{
			UIs.SetActive(value: false);
		}
		Cursor.visible = false;
		if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.Space)) && shelfing)
		{
			selectMouse.GetComponent<SpriteRenderer>().sprite = clickSprite;
			selectMouse.GetComponent<Selector>().use();
		}
		if ((Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.Space)) && shelfing)
		{
			selectMouse.GetComponent<SpriteRenderer>().sprite = clickSpriteUp;
		}
		if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && (bool)currentShelf && !shelfing)
		{
			currentShelf.Examine();
			base.gameObject.transform.GetChild(0).gameObject.GetComponent<AudioSource>().Play();
			shelfing = true;
		}
		if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) && shelfing)
		{
			selectMouse.GetComponent<Rigidbody2D>().AddForce(transform.up * speed * 3f * Time.deltaTime);
		}
		if (rb.velocity.x >= 9f || rb.velocity.x <= -9f)
		{
			if (cd)
			{
				base.gameObject.transform.GetChild(2).gameObject.GetComponent<AudioSource>().Play();
				rb.velocity = new Vector2((rb.velocity.x + (0f - rb.velocity.x) * 0.6f) / 1.5f, rb.velocity.y);
				rb.AddForce(transform.up * 3f, ForceMode2D.Impulse);
				cd = false;
				GameObject gameObject = ((!base.gameObject.GetComponent<SpriteRenderer>().flipX) ? Object.Instantiate(notif, new Vector2(transform.position.x + 4.5f, transform.position.y - 0.4f), Quaternion.identity) : Object.Instantiate(notif, new Vector2(transform.position.x - 4.5f, transform.position.y - 0.4f), Quaternion.identity));
				gameObject.GetComponent<Notify>().Set(150, "DAMAGES", 200, "VANDAL", MG: false, SG: true);
				score += 200;
				cartPrice += 150;
			}
		}
		else if ((rb.velocity.x >= 7f || rb.velocity.x <= -7f) && cd)
		{
			cd = false;
			GameObject gameObject2 = ((!base.gameObject.GetComponent<SpriteRenderer>().flipX) ? Object.Instantiate(notif, new Vector2(transform.position.x + 3f, transform.position.y - 0.4f), Quaternion.identity) : Object.Instantiate(notif, new Vector2(transform.position.x - 3f, transform.position.y - 0.4f), Quaternion.identity));
			gameObject2.GetComponent<Notify>().Set(0, "DAMAGES", 50, "SPEEDSTER", MG: false, SG: true);
			score += 50;
		}
		if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
		{
			if (!shelfing)
			{
				rb.AddForce(transform.right * speed * Time.deltaTime);
				GetComponent<SpriteRenderer>().flipX = false;
			}
			else
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(transform.right * speed * 1.5f * Time.deltaTime);
			}
		}
		Sound();
		if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
		{
			if (!shelfing)
			{
				rb.AddForce(-transform.right * speed * Time.deltaTime);
				GetComponent<SpriteRenderer>().flipX = true;
			}
			else
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(-transform.right * speed * 1.5f * Time.deltaTime);
			}
		}
		UIs.transform.GetChild(5).GetChild(0).GetComponent<Text>()
			.text = score.ToString("00000");
		if (shelfing)
		{
			if (selectMouse.transform.localPosition.x >= 1f)
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(-transform.right * speed * 0.9f * Time.deltaTime, ForceMode2D.Impulse);
				PunishA(-0.6f, 0.2f);
			}
			if (selectMouse.transform.localPosition.x <= -1f)
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(transform.right * speed * 0.9f * Time.deltaTime, ForceMode2D.Impulse);
				PunishA(0.6f, 0.2f);
			}
			if (selectMouse.transform.localPosition.y >= 1f)
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(-transform.up * speed * 0.9f * Time.deltaTime, ForceMode2D.Impulse);
				PunishA(0.2f, -0.6f);
			}
			if (selectMouse.transform.localPosition.y <= -1f)
			{
				selectMouse.GetComponent<Rigidbody2D>().AddForce(transform.up * speed * 0.9f * Time.deltaTime, ForceMode2D.Impulse);
				PunishA(0.2f, 0.6f);
			}
		}
	}

	private void Sound()
	{
		if (gameObject.GetComponent<Rigidbody2D>().velocity.x != 0f && !gameObject.transform.GetChild(1).gameObject.GetComponent<AudioSource>().isPlaying)
		{
			gameObject.transform.GetChild(1).gameObject.GetComponent<AudioSource>().Play();
		}
		if (gameObject.GetComponent<Rigidbody2D>().velocity.x >= -1.5f && gameObject.GetComponent<Rigidbody2D>().velocity.x <= 1.5f)
		{
			gameObject.transform.GetChild(1).gameObject.GetComponent<AudioSource>().Stop();
		}
	}

	private void RDYcd()
	{
		cd = true;
	}

	private void PunishA(float xOff, float yOff)
	{
		if (cd)
		{
			cartPrice += 20;
			GameObject gameObject = Object.Instantiate(notif, new Vector2(selectMouse.transform.position.x + xOff, selectMouse.transform.position.y + yOff), Quaternion.identity);
			selectMouse.transform.GetChild(0).gameObject.GetComponent<AudioSource>().Play();
			gameObject.GetComponent<Notify>().Set(20, "DAMAGES", 50, "WANDERING", MG: false, SG: false);
			score -= 50;
			cd = false;
		}
	}
}
