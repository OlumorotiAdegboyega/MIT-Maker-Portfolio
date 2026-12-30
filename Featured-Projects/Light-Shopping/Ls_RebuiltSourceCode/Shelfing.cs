using UnityEngine;

public class Shelfing : MonoBehaviour
{
	public GameObject SpawnPosParent;

	public GameObject item;

	public ItemsManaging im;

	public Transform[] spawningPositions;

	public int[] items;

	public bool StartSort;

	[Header("PART 2 CODE")]
	public bool Observed;

	public GameObject Notifier;

	public GameObject selectUI;

	private void OnTriggerEnter2D(Collider2D other)
	{
		GameObject.FindWithTag("Player").GetComponent<Player>().currentShelf = gameObject.GetComponent<Shelfing>();
		Notifier.SetActive(value: true);
		Observed = true;
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		GameObject.FindWithTag("Player").GetComponent<Player>().currentShelf = null;
		Notifier.SetActive(value: false);
		Observed = false;
	}

	public void Examine()
	{
		selectUI.SetActive(value: true);
		GameObject gameObject = selectUI.gameObject;
		gameObject.GetComponent<inheritData>().items = items;
		gameObject.GetComponent<inheritData>().Display();
	}

	private void Start()
	{
		spawningPositions = new Transform[24];
		im = GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>();
		for (int i = 0; i < 24; i++)
		{
			spawningPositions[i] = SpawnPosParent.transform.GetChild(i);
		}
		selectUI = GameObject.Find("fakeShelf");
	}

	private void FixedUpdate()
	{
		if (StartSort)
		{
			StartSort = false;
			items = new int[24];
			for (int i = 0; i < items.Length; i++)
			{
				items[i] = -1;
			}
			Sort();
		}
	}

	private void Sort()
	{
		int num = 0;
		int num2 = Random.Range(0, 24);
		for (int i = 0; i < items.Length; i++)
		{
			if (num == num2)
			{
				break;
			}
			if (Random.Range(0, 2) == 0)
			{
				items[i] = Random.Range(0, im.ItemTypes.Length + 2);
				num++;
			}
			if (i == items.Length - 1 && num != num2)
			{
				i = 0;
			}
		}
		for (int j = 0; j < items.Length; j++)
		{
			if (items[j] != -1)
			{
				GameObject gameObject = Object.Instantiate(item, spawningPositions[j]);
				if (items[j] != 100 && items[j] != 101)
				{
					gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = im.logos[items[j] - items[j] / 10 * 10];
					gameObject.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = im.shapes[items[j] / 10];
				}
				else
				{
					gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = base.gameObject.GetComponent<PowerUps>().options[items[j] - 100];
					Object.Destroy(gameObject.transform.GetChild(1).gameObject);
				}
			}
		}
	}
}
