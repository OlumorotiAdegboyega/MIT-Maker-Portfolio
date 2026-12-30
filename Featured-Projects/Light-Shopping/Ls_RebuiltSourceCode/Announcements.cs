using UnityEngine;

public class Announcements : MonoBehaviour
{
	public bool StartPlay;

	public int buildUp;

	public AudioSource AS;

	public AudioClip introClip;

	public AudioClip[] callOuts;

	private void Play()
	{
		buildUp = Random.Range(0, 10);
		transform.position = new Vector2(Random.Range(-70f, 70f), transform.position.y);
		AS.clip = introClip;
		AS.Play();
		Invoke("PlayClip", 2.5f);
	}

	private void PlayClip()
	{
		AS.clip = callOuts[Random.Range(0, callOuts.Length)];
		AS.Play();
	}

	private void Start()
	{
		buildUp = Random.Range(0, 10);
		transform.position = new Vector2(Random.Range(-40f, 40f), transform.position.y);
		InvokeRepeating("Try", 2f, 3f);
	}

	private void Try()
	{
		int num = Random.Range(0, 40);
		if (num == 27)
		{
			StartPlay = true;
		}
		if (num <= 15)
		{
			buildUp += Random.Range(1, 4);
		}
	}

	private void FixedUpdate()
	{
		if (buildUp >= 30)
		{
			StartPlay = true;
		}
		if (AS.isPlaying)
		{
			gameObject.GetComponent<Animator>().SetBool("Playing", value: true);
		}
		if (!AS.isPlaying)
		{
			gameObject.GetComponent<Animator>().SetBool("Playing", value: false);
		}
		if (StartPlay)
		{
			StartPlay = false;
			Play();
		}
	}
}
