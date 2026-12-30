// RestingNotice.cs (Remilia): The on-screen note when she cannot be played.
using UnityEngine;

namespace RemiliaScarlet;

public class RestingNotice : MonoBehaviour
{
	private const float Seconds = 20f;

	private string title;

	private string text;

	private float until;

	public static void Show(GameObject on, string title, string text)
	{
		RestingNotice restingNotice = on.AddComponent<RestingNotice>();
		restingNotice.title = title;
		restingNotice.text = text;
		restingNotice.until = Time.unscaledTime + 20f;
	}

	private void OnGUI()
	{
		if (Time.unscaledTime > until)
		{
			Object.Destroy(this);
			return;
		}
		GUI.Box(new Rect(20f, 20f, 480f, 84f), title);
		GUI.Label(new Rect(36f, 46f, 450f, 54f), text);
	}
}
