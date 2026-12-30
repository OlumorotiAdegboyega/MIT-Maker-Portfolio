using System;
using UnityEngine;
using UnityEngine.UI;

public class ToDoList : MonoBehaviour
{
	public bool[] listChecked;

	public int[] itemsWanted;

	public int[] NumOfEachItem;

	public int maxPrice;

	public GameObject[] ListEntries;

	public int difficulty = 3;

	public GameObject ListSectionPrefab;

	public WinCondition WC;

	private void Start()
	{
		Invoke("LateStart", 0.5f);
	}

	public void MarkList()
	{
		for (int i = 0; i < itemsWanted.Length; i++)
		{
			for (int j = 0; j < WC.itemsGotten.Length; j++)
			{
				if (WC.itemsGotten[j] == itemsWanted[i] && WC.numOfEachItems[j] >= NumOfEachItem[i])
				{
					if (!listChecked[i])
					{
						Debug.Log("Item " + itemsWanted[i] + " collected successfully!");
						gameObject.GetComponent<AudioSource>().Play();
						listChecked[i] = true;
					}
					break;
				}
			}
			if (listChecked[i])
			{
				ListEntries[i].transform.GetChild(3).gameObject.SetActive(value: true);
			}
		}
	}

	private void FixedUpdate()
	{
		MarkList();
	}

	private void LateStart()
	{
		ItemsManaging component = GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>();
		int num = difficulty;
		itemsWanted = new int[num];
		NumOfEachItem = new int[num];
		for (int i = 0; i < num; i++)
		{
			NumOfEachItem[i] = UnityEngine.Random.Range(difficulty - 1, 5 - difficulty + 4);
			itemsWanted[i] = UnityEngine.Random.Range(1, 101);
			Debug.Log("Item: " + itemsWanted[i] + ", Quantity: " + NumOfEachItem[i]);
			for (int j = 0; j < i; j++)
			{
				while (itemsWanted[i] == itemsWanted[j])
				{
					itemsWanted[i] = UnityEngine.Random.Range(0, 100);
				}
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(ListSectionPrefab, base.gameObject.transform);
			Array.Resize(ref ListEntries, ListEntries.Length + 1);
			ListEntries[i] = gameObject;
			Array.Resize(ref listChecked, listChecked.Length + 1);
			gameObject.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = component.shapes[itemsWanted[i] / 10];
			gameObject.transform.GetChild(0).GetChild(0).gameObject.GetComponent<Image>().sprite = component.logos[itemsWanted[i] - itemsWanted[i] / 10 * 10];
			gameObject.transform.GetChild(2).gameObject.GetComponent<Text>().text = NumOfEachItem[i].ToString();
			gameObject.transform.GetChild(1).gameObject.GetComponent<Text>().text = component.ItemNames[itemsWanted[i]];
			gameObject.transform.GetChild(4).gameObject.GetComponent<Text>().text = ((float)component.itemPrices[itemsWanted[i]] / 100f).ToString("00.00");
			maxPrice += component.itemPrices[itemsWanted[i]] * NumOfEachItem[i];
		}
		maxPrice += (int)((float)maxPrice * UnityEngine.Random.Range(0.04f, 0.1f));
	}
}
