using UnityEngine;
using UnityEngine.SceneManagement;

public class restart : MonoBehaviour
{
	public void loadMenu(string scene)
	{
		SceneManager.LoadScene(scene);
	}
}
