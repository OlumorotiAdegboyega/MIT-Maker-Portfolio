using UnityEngine;

public class inheritData : MonoBehaviour
{
	public GameObject SpawnPosParent;

	public GameObject item;

	public ItemsManaging im;

	public Transform[] spawningPositions;

	public int[] items;

	private void Start()
	{
		Invoke("deactivate", 0.15f);
		spawningPositions = new Transform[24];
		im = GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>();
		for (int i = 0; i < 24; i++)
		{
			spawningPositions[i] = SpawnPosParent.transform.GetChild(i);
		}
	}

	private void deactivate()
	{
		gameObject.SetActive(value: false);
	}

	public void Display()
	{
		for (int i = 0; i < spawningPositions.Length; i++)
		{
			if (spawningPositions[i].childCount > 0)
			{
				Object.Destroy(spawningPositions[i].GetChild(0).gameObject);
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
