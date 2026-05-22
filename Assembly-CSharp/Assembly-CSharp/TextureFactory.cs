using System;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class TextureFactory
{
	// Token: 0x060021F9 RID: 8697 RVA: 0x000020F2 File Offset: 0x000002F2
	private TextureFactory()
	{
	}

	// Token: 0x060021FA RID: 8698 RVA: 0x000D9778 File Offset: 0x000D7978
	public bool CreateTextureFromScreen(string name, Rect source, int textureWidth, int textureHeight)
	{
		int num = Mathf.NextPowerOfTwo((int)source.width);
		int num2 = Mathf.NextPowerOfTwo((int)source.height);
		Texture2D texture2D = new Texture2D(num, num2);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply(true);
		Graphics.DrawTexture(new Rect(0f, 0f, (float)num, (float)num2), texture2D);
		Texture2D texture2D2 = new Texture2D(textureWidth, textureHeight);
		texture2D2.ReadPixels(new Rect(0f, 0f, (float)textureWidth, (float)textureHeight), 0, 0);
		Futile.atlasManager.LoadAtlasFromTexture(name, texture2D2);
		return true;
	}

	// Token: 0x17000888 RID: 2184
	// (get) Token: 0x060021FB RID: 8699 RVA: 0x000D9804 File Offset: 0x000D7A04
	public static TextureFactory Instance
	{
		get
		{
			if (TextureFactory.instance == null)
			{
				TextureFactory.instance = new TextureFactory();
			}
			return TextureFactory.instance;
		}
	}

	// Token: 0x040016F7 RID: 5879
	private static TextureFactory instance;
}
