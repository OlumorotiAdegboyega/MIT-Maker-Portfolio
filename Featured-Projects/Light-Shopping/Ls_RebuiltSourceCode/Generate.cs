using UnityEngine;

public class Generate : MonoBehaviour
{
	public GameObject shelf;

	public GameObject player;

	public int summonAmount;

	private void summon()
	{
		for (int i = 0; i < summonAmount; i++)
		{
			Object.Instantiate(position: new Vector2(2f + transform.position.x + 2f * (float)i, transform.position.y), original: shelf, rotation: Quaternion.identity);
			Object.Instantiate(position: new Vector2(-2f - transform.position.x - 2f * (float)i, transform.position.y), original: shelf, rotation: Quaternion.identity);
		}
	}

	private void Start()
	{
		summon();
	}
}
