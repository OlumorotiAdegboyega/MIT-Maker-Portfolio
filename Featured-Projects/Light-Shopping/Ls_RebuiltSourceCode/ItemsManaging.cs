using System;
using UnityEngine;

public class ItemsManaging : MonoBehaviour
{
	public Sprite[] shapes;

	public Sprite[] logos;

	public int[] ItemTypes;

	public int[] itemPrices;

	public string[] ItemNames;

	private void Start()
	{
		string[] array = new string[42]
		{
			"Ulder", "Adied", "Polphing", "Ingerty", "Yocked", "Musinino", "Nino", "Jan", "Jess", "Esaline",
			"One-Of-A-Unkind", "One-In-Two", "Soline", "Losared", "Xingy", "Shuck", "Vided", "Ubered", "Infred", "Quaded",
			"Hyped", "Iding", "Moved", "Cleaning", "Fathered", "Exotic", "Crystal", "Chicken", "Cow", "Octopus",
			"Monkey", "Cheesed", "Cringed", "Powdered", "Extracted", "Flounded", "Grounded", "Concentrated", "Diluted", "Breaded",
			"Rhino", "Philidelphian"
		};
		string[] array2 = new string[50]
		{
			"Milk", "Cereal", "Eggs", "Powder", "Zinc", "Ingots", "Filth", "Extract", "Grain", "Bread",
			"Potato", "Pastry", "Yogurt", "Root", "Seeds", "Fish", "Poutine", "Sauce", "Spice", "Cookies",
			"Popcorn", "Spray", "Cleaner", "Chocolate", "Coffee", "Oil", "Fruit", "Vegetable", "Conditioner", "Pills",
			"Medicine", "Foil", "Wipes", "Pallete", "Pack", "Chips", "Meat", "Extract", "Cheese", "Horn",
			"Outgrowth", "Tumor", "Philidelphia", "Flower", "Gasoline", "Methane", "Bags", "Pot", "Butter", "Bits"
		};
		string[] array3 = new string[array.Length * array2.Length];
		int num = 0;
		string[] array4 = array;
		foreach (string text in array4)
		{
			string[] array5 = array2;
			foreach (string text2 in array5)
			{
				array3[num] = text + " " + text2;
				num++;
			}
		}
		ItemNames = RandomizeAndShortenArray(array3, array3, 100);
		shapes = RandomizeAndShortenArraySprite(shapes, shapes, 10);
		logos = RandomizeAndShortenArraySprite(logos, logos, 10);
		ItemTypes = new int[shapes.Length * logos.Length];
		itemPrices = new int[shapes.Length * logos.Length];
		itemTypes();
	}

	private string[] RandomizeAndShortenArray(string[] array, string[] array1, int newSize)
	{
		System.Random random = new System.Random();
		for (int num = array1.Length - 1; num > 0; num--)
		{
			int num2 = random.Next(num + 1);
			string text = array1[num];
			array1[num] = array1[num2];
			array1[num2] = text;
		}
		for (int num3 = array.Length - 1; num3 > 0; num3--)
		{
			int num4 = random.Next(num3 + 1);
			string text2 = array[num3];
			array[num3] = array[num4];
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				array[num4] = text2;
			}
			else
			{
				array[num4] = array1[num3];
			}
		}
		string[] array2 = new string[newSize];
		Array.Copy(array, array2, newSize);
		return array2;
	}

	private Sprite[] RandomizeAndShortenArraySprite(Sprite[] array, Sprite[] array1, int newSize)
	{
		System.Random random = new System.Random();
		for (int num = array1.Length - 1; num > 0; num--)
		{
			int num2 = random.Next(num + 1);
			Sprite sprite = array1[num];
			array1[num] = array1[num2];
			array1[num2] = sprite;
		}
		Sprite[] array2 = new Sprite[newSize];
		Array.Copy(array, array2, newSize);
		return array2;
	}

	private void itemTypes()
	{
		for (int i = 0; i < shapes.Length; i++)
		{
			for (int j = 0; j < logos.Length; j++)
			{
				ItemTypes[i * logos.Length + j] = i * 10 + j;
				itemPrices[i * logos.Length + j] = UnityEngine.Random.Range(10, 100) * 10 + ItemNames[i * logos.Length + j].Length * 10;
			}
		}
	}
}
