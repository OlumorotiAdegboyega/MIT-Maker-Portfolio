using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
	private int s;

	public void LoadingScene(int scene)
	{
		s = scene;
		if ((bool)gameObject.GetComponent<AudioSource>())
		{
			gameObject.GetComponent<AudioSource>().Play();
		}
		Time.timeScale = 1f;
		Invoke("LS", 0.75f);
	}

	private void LS()
	{
		SceneManager.LoadScene(s);
	}

	private void Update()
	{
		Cursor.visible = true;
	}
}
