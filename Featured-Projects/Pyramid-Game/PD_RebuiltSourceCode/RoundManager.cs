using UnityEngine;
using UnityEngine.UI;

public class RoundManager : MonoBehaviour
{
	public int Round;

	public bool interRound;

	public bool gameOver;

	public GameObject[] chosenDisaster;

	public AudioSource music;

	public AudioSource HitAs;

	public AudioSource WinAs;

	public AudioSource GameOverAs;

	public Transform[] disasterSpawnPos;

	public string[] disasterTypes;

	public GameObject[] chosenDisasterUI;

	public GameObject carcus;

	public float menuEndTime;

	public Placing placer;

	public GameObject JournalUI;

	public GameObject GameOverUI;

	public GameObject selectionUI;

	public GameObject finalRoundText;

	public GameObject selectionButtons;

	public GameObject pauseUI;

	public GameObject publicNotes;

	private int choseInt;

	private bool intAssigned;

	public Text roundCount;

	private void Start()
	{
		intAssigned = false;
		gameOver = false;
		interRound = true;
	}

	public void hit()
	{
		if (!HitAs.isPlaying && !gameOver)
		{
			HitAs.Play();
		}
	}

	public void win()
	{
		if (!WinAs.isPlaying && !gameOver)
		{
			WinAs.Play();
		}
	}

	public void GameOverSound()
	{
		if (!GameOverAs.isPlaying)
		{
			GameOverAs.Play();
		}
	}

	private void Update()
	{
		if (!intAssigned)
		{
			intAssigned = true;
			choseInt = Random.Range(0, disasterTypes.Length);
		}
		if (GameObject.FindGameObjectsWithTag("Disaster").Length >= 2)
		{
			Object.Destroy(GameObject.FindGameObjectsWithTag("Disaster")[0]);
		}
		if (gameOver)
		{
			music.Stop();
			GameOverUI.SetActive(value: true);
			publicNotes.gameObject.SetActive(value: false);
			finalRoundText.GetComponent<Text>().text = Round.ToString();
			selectionUI.SetActive(value: false);
			JournalUI.SetActive(value: false);
			placer.canPlace = false;
			pauseUI.SetActive(value: false);
			return;
		}
		if (!music.isPlaying && !gameOver)
		{
			music.Play();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			pause();
		}
		if (selectionButtons.activeSelf)
		{
			placer.canPlace = false;
		}
		if (!selectionButtons.activeSelf)
		{
			placer.canPlace = true;
		}
		if (GameObject.FindWithTag("Disaster") == null && interRound)
		{
			if (GameObject.FindGameObjectsWithTag("CDUI").Length == 0)
			{
				chosenDisasterUI[choseInt].SetActive(value: true);
			}
			if (GameObject.FindGameObjectsWithTag("CDUI").Length > 1)
			{
				for (int i = 0; i < GameObject.FindGameObjectsWithTag("CDUI").Length; i++)
				{
					GameObject.FindGameObjectsWithTag("CDUI")[i].SetActive(value: false);
				}
			}
			JournalUI.SetActive(value: true);
			Invoke("endMenu", menuEndTime);
			placer.canPlace = false;
			selectionUI.SetActive(value: false);
			if ((bool)GameObject.FindWithTag("Disaster"))
			{
				Object.Destroy(GameObject.FindWithTag("Disaster"));
			}
			if (Input.GetKeyDown(KeyCode.Return) && !GameObject.FindWithTag("Disaster"))
			{
				win();
				Round++;
				roundCount.text = Round.ToString();
				Object.Instantiate(chosenDisaster[choseInt], disasterSpawnPos[choseInt].position, Quaternion.identity, disasterSpawnPos[choseInt]).GetComponent<Disaster>().disasterName = disasterTypes[choseInt];
				carcus.transform.position = new Vector3(0f, -2f, 0f);
				placer.canPlace = true;
				interRound = false;
				chosenDisasterUI[choseInt].SetActive(value: false);
				selectionUI.SetActive(value: true);
				JournalUI.SetActive(value: false);
			}
		}
		else if (!GameObject.FindWithTag("Disaster") && GameObject.FindGameObjectsWithTag("Disaster").Length < 2)
		{
			Object.Instantiate(chosenDisaster[choseInt], disasterSpawnPos[choseInt].position, Quaternion.identity, disasterSpawnPos[choseInt]).GetComponent<Disaster>().disasterName = disasterTypes[choseInt];
		}
	}

	private void endMenu()
	{
		CancelInvoke();
		if (!GameObject.FindWithTag("Disaster"))
		{
			Round++;
			roundCount.text = Round.ToString();
			Object.Instantiate(chosenDisaster[choseInt], disasterSpawnPos[choseInt].position, Quaternion.identity, disasterSpawnPos[choseInt]).GetComponent<Disaster>().disasterName = disasterTypes[choseInt];
			carcus.transform.position = new Vector3(0f, -2f, 0f);
			placer.canPlace = true;
			interRound = false;
			chosenDisasterUI[choseInt].SetActive(value: false);
			selectionUI.SetActive(value: true);
			JournalUI.SetActive(value: false);
		}
		intAssigned = false;
	}

	private void pause()
	{
		if (pauseUI.activeSelf)
		{
			pauseUI.SetActive(value: false);
		}
		else
		{
			pauseUI.SetActive(value: true);
		}
	}
}
