using UnityEngine;

public class Tutorial : MonoBehaviour
{
	public GameObject[] parts;

	private int place;

	public void Move(int step)
	{
		place += step;
		if (place < 0)
		{
			place = parts.Length - 1;
		}
		if (place >= parts.Length)
		{
			place = 0;
		}
	}

	private void Update()
	{
		for (int i = 0; i < parts.Length; i++)
		{
			if (place == i)
			{
				parts[i].gameObject.SetActive(value: true);
			}
			else
			{
				parts[i].gameObject.SetActive(value: false);
			}
		}
		if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A))
		{
			Move(-1);
		}
		if (Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
		{
			Move(1);
		}
	}
}
