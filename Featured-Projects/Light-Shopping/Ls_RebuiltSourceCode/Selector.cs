using System;
using UnityEngine;

public class Selector : MonoBehaviour
{
	public GameObject selected;

	public GameObject fakeShelf;

	public GameObject notif;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.tag == "FUI")
		{
			selected = other.gameObject.transform.parent.gameObject;
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		selected = null;
	}

	public void use()
	{
		if (selected == null)
		{
			return;
		}
		if (selected.name == "cancelButton")
		{
			fakeShelf.SetActive(value: false);
			GameObject.FindWithTag("Player").GetComponent<Player>().shelfing = false;
			GameObject.FindWithTag("Player").transform.GetChild(0).gameObject.GetComponent<AudioSource>().Play();
			return;
		}
		int num = -1;
		for (int i = 0; i < fakeShelf.GetComponent<inheritData>().spawningPositions.Length; i++)
		{
			if (selected.transform.parent == fakeShelf.GetComponent<inheritData>().spawningPositions[i])
			{
				num = i;
				MonoBehaviour.print(num);
				break;
			}
		}
		if (fakeShelf.GetComponent<inheritData>().items[num] != 100 && fakeShelf.GetComponent<inheritData>().items[num] != 101)
		{
			Array.Resize(ref GameObject.FindWithTag("Player").GetComponent<Player>().takenItems, GameObject.FindWithTag("Player").GetComponent<Player>().takenItems.Length + 1);
			UnityEngine.Object.Instantiate(notif, new Vector2(base.gameObject.transform.position.x, base.gameObject.transform.position.y + 0.4f), Quaternion.identity).GetComponent<Notify>().Set(GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>().itemPrices[fakeShelf.GetComponent<inheritData>().items[num]], "PURCHASE", 1000, "PURCHASE", MG: false, SG: true);
			GameObject.FindWithTag("Player").GetComponent<Player>().score += 1000;
			GameObject.FindWithTag("Player").GetComponent<Player>().cartPrice += GameObject.FindWithTag("ItemManaging").GetComponent<ItemsManaging>().itemPrices[fakeShelf.GetComponent<inheritData>().items[num]];
			base.gameObject.GetComponent<AudioSource>().Play();
			GameObject.FindWithTag("Player").GetComponent<Player>().takenItems[GameObject.FindWithTag("Player").GetComponent<Player>().takenItems.Length - 1] = fakeShelf.GetComponent<inheritData>().items[num];
			base.gameObject.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().Play();
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(notif, new Vector2(base.gameObject.transform.position.x, base.gameObject.transform.position.y + 0.4f), Quaternion.identity);
		int num2 = UnityEngine.Random.Range(1, 5);
		int num3 = 0;
		if (num2 == 1)
		{
			num3 = 50;
		}
		if (num2 == 2)
		{
			num3 = 75;
		}
		if (num2 == 3)
		{
			num3 = 100;
		}
		if (num2 == 4)
		{
			num3 = 150;
		}
		gameObject.GetComponent<Notify>().Set(num3, "DISCOUNT", 10, "THIEF", MG: true, SG: false);
		GameObject.FindWithTag("Player").GetComponent<Player>().score -= 10;
		GameObject.FindWithTag("Player").GetComponent<Player>().cartPrice -= num3;
		UnityEngine.Object.Destroy(fakeShelf.GetComponent<inheritData>().spawningPositions[num].GetChild(0).gameObject);
		GameObject.FindWithTag("Player").GetComponent<Player>().currentShelf.items[num] = -1;
	}
}
