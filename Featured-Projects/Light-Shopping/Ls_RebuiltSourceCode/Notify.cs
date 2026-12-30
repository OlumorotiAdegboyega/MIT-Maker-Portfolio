using UnityEngine;
using UnityEngine.UI;

public class Notify : MonoBehaviour
{
	public Text MoneyAmount;

	public Text MoneyReason;

	public Text scoreAmount;

	public Text scoreReason;

	public bool MoneyGood;

	public bool scoreGood;

	private void Start()
	{
		gameObject.transform.GetChild(0).GetComponent<Canvas>().worldCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
		Invoke("Del", 4.5f);
	}

	private void Del()
	{
		Object.Destroy(gameObject);
	}

	public void Set(int MA, string MR, int SA, string SR, bool MG, bool SG)
	{
		string text = "-";
		Color color = Color.red;
		if (MG)
		{
			text = "+";
			color = Color.green;
		}
		MoneyAmount.text = text + ((float)MA / 100f).ToString("00.00") + "$";
		MoneyAmount.color = color;
		MoneyReason.text = MR;
		MoneyReason.color = color;
		if (MA == 0)
		{
			Object.Destroy(MoneyAmount);
			Object.Destroy(MoneyReason);
		}
		text = "-";
		color = Color.red;
		if (SG)
		{
			text = "+";
			color = Color.green;
		}
		scoreAmount.text = text + SA;
		scoreAmount.color = color;
		scoreReason.text = SR;
		scoreReason.color = color;
		if (SA == 0)
		{
			Object.Destroy(scoreAmount);
			Object.Destroy(scoreReason);
		}
	}
}
