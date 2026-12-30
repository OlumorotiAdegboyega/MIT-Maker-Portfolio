using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinCondition : MonoBehaviour
{
	public int timer;

	public bool test;

	public Player P;

	public ToDoList TDL;

	public ItemsManaging IM;

	public GameObject WinUI;

	public int[] itemsGotten;

	public int[] numOfEachItems;

	public bool observed;

	public Sprite[] grades;

	private void Start()
	{
		P = GameObject.FindWithTag("Player").GetComponent<Player>();
		IM = GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>();
		TDL = GameObject.FindWithTag("FUI").transform.GetChild(0).gameObject.GetComponent<ToDoList>();
		InvokeRepeating("Time", 1f, 1f);
	}

	private void Time()
	{
		GameObject.FindWithTag("Finish").GetComponent<Text>().text = timer.ToString("000.00") + " Seconds";
		GameObject.FindWithTag("Respawn").GetComponent<Text>().text = "CART:  " + ((float)P.cartPrice / 100f).ToString("00.00") + "$";
		timer++;
	}

	public void CountItems(int[] inputArray1, int[] inputArray2)
	{
		HashSet<int> hashSet = new HashSet<int>(inputArray2);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int num in inputArray1)
		{
			if (hashSet.Contains(num))
			{
				if (dictionary.ContainsKey(num))
				{
					dictionary[num]++;
				}
				else
				{
					dictionary[num] = 1;
				}
			}
		}
		itemsGotten = new int[dictionary.Count];
		numOfEachItems = new int[dictionary.Count];
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			itemsGotten[num2] = item.Key;
			numOfEachItems[num2] = item.Value;
			num2++;
		}
	}

	private void Update()
	{
		if (test)
		{
			CountItems(P.takenItems, TDL.itemsWanted);
		}
		if (observed && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)))
		{
			for (int i = 0; i < TDL.listChecked.Length; i++)
			{
				if (!TDL.listChecked[i])
				{
					gameObject.GetComponent<AudioSource>().Play();
					break;
				}
				if (i == TDL.listChecked.Length - 1)
				{
					Win();
				}
			}
		}
		if ((bool)GameObject.FindWithTag("MP"))
		{
			GameObject.FindWithTag("MP").GetComponent<Text>().text = ((float)TDL.maxPrice / 100f).ToString("00.00");
		}
	}

	private void Win()
	{
		gameObject.transform.GetChild(1).gameObject.GetComponent<AudioSource>().Play();
		MonoBehaviour.print("WINNER");
		WinUI.SetActive(value: true);
		WinUI.transform.GetChild(1).GetChild(0).gameObject.GetComponent<Text>().text = timer.ToString("000");
		MonoBehaviour.print((((float)TDL.maxPrice - (float)P.cartPrice) / 100f).ToString("00.00"));
		WinUI.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Text>().text = (((float)TDL.maxPrice - (float)P.cartPrice) / 100f).ToString("00.00");
		int num = (int)((double)P.score - (double)timer * 12.5 + (double)((float)P.score * ((float)(TDL.maxPrice - P.cartPrice) / 15f) / 100f));
		WinUI.transform.GetChild(3).GetChild(0).gameObject.GetComponent<Text>().text = num.ToString("0 0 0 0 0");
		if (((float)TDL.maxPrice - (float)P.cartPrice) / 100f > 0f)
		{
			WinUI.transform.GetChild(2).GetChild(1).gameObject.SetActive(value: true);
		}
		else
		{
			WinUI.transform.GetChild(2).GetChild(2).gameObject.SetActive(value: true);
		}
		if (num >= 0 || num <= 0)
		{
			WinUI.transform.GetChild(4).gameObject.GetComponent<Image>().sprite = grades[4];
		}
		if (num >= 5000)
		{
			WinUI.transform.GetChild(4).gameObject.GetComponent<Image>().sprite = grades[3];
		}
		if (num >= 8000)
		{
			WinUI.transform.GetChild(4).gameObject.GetComponent<Image>().sprite = grades[2];
		}
		if (num >= 12000)
		{
			WinUI.transform.GetChild(4).gameObject.GetComponent<Image>().sprite = grades[1];
		}
		if (num >= 17000)
		{
			WinUI.transform.GetChild(4).gameObject.GetComponent<Image>().sprite = grades[0];
		}
		P.deact();
		UnityEngine.Time.timeScale = 0.0001f;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		transform.GetChild(0).gameObject.SetActive(value: true);
		observed = true;
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		transform.GetChild(0).gameObject.SetActive(value: false);
		observed = false;
	}
}
