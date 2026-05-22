using System;
using System.Collections;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x0200031C RID: 796
public class ScreenshotCamera : MonoBehaviour
{
	// Token: 0x060021D3 RID: 8659 RVA: 0x000D8F71 File Offset: 0x000D7171
	private void Start()
	{
		this.folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
	}

	// Token: 0x060021D4 RID: 8660 RVA: 0x000D8F80 File Offset: 0x000D7180
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			string text = string.Format("{0}/{1:D04}_{2}.png", this.folder, Time.frameCount, LocaleDatabase.Instance.CurrentLocale.Id);
			global::Metro.Debug.Log("Saving screenshot to {0}.", new object[] { text });
			base.StartCoroutine(this.CaptureScreenshot(text));
		}
	}

	// Token: 0x060021D5 RID: 8661 RVA: 0x000D8FE2 File Offset: 0x000D71E2
	private IEnumerator CaptureScreenshot(string name)
	{
		yield return new WaitForEndOfFrame();
		Texture2D texture2D = new Texture2D(Screen.width, Screen.height);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
		texture2D.Apply();
		Color32[] pixels = texture2D.GetPixels32();
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i].a = byte.MaxValue;
		}
		texture2D.SetPixels32(pixels);
		texture2D.Apply();
		byte[] array = texture2D.EncodeToPNG();
		File.WriteAllBytes(name, array);
		yield break;
	}

	// Token: 0x040016CF RID: 5839
	public int scale = 1;

	// Token: 0x040016D0 RID: 5840
	private string folder;
}
