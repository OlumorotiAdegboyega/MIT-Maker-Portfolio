using UnityEngine;

public class destroyStructure : MonoBehaviour
{
	private void OnCollisionEnter2D(Collision2D other)
	{
		if (other.gameObject.tag == "Build")
		{
			Object.Destroy(other.gameObject);
		}
		Object.Destroy(gameObject);
	}
}
