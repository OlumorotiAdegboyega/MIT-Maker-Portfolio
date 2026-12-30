using UnityEngine;

public class SelectionBehavior : MonoBehaviour
{
	public GameObject placer;

	public void SwitchBuild(GameObject build)
	{
		placer.GetComponent<Placing>().brick = build;
	}
}
