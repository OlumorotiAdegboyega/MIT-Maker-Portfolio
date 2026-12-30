using UnityEngine;
using UnityEngine.UI;

public class translator : MonoBehaviour
{
	public GameObject humanText;

	public GameObject humanText2;

	public string ourNotes;

	public void addNewText(string textOfInterest)
	{
		Debug.Log(textOfInterest);
		humanText.GetComponent<Text>().text = humanText.GetComponent<Text>().text + " " + textOfInterest + " ";
	}

	public void Update()
	{
		if (gameObject.activeSelf)
		{
			humanText2.GetComponent<Text>().text = "ALIEN WARNINGS: " + humanText.GetComponent<Text>().text;
		}
	}
}
