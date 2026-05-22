using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class FAtlasManager
{
	// Token: 0x06000012 RID: 18 RVA: 0x000027F8 File Offset: 0x000009F8
	public FAtlas GetAtlasWithName(string name)
	{
		int count = this._atlases.Count;
		for (int i = 0; i < count; i++)
		{
			if (this._atlases[i].name == name)
			{
				return this._atlases[i];
			}
		}
		return null;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002844 File Offset: 0x00000A44
	public bool DoesContainAtlas(string name)
	{
		int count = this._atlases.Count;
		for (int i = 0; i < count; i++)
		{
			if (this._atlases[i].name == name)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002888 File Offset: 0x00000A88
	public void LoadAtlasFromTexture(string name, Texture texture)
	{
		if (this.DoesContainAtlas(name))
		{
			return;
		}
		FAtlas fatlas = new FAtlas(name, texture, FAtlasManager._nextAtlasIndex++);
		this.AddAtlas(fatlas);
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000028BC File Offset: 0x00000ABC
	public void LoadAtlasFromTexture(string name, string dataPath, Texture texture)
	{
		if (this.DoesContainAtlas(name))
		{
			return;
		}
		FAtlas fatlas = new FAtlas(name, dataPath, texture, FAtlasManager._nextAtlasIndex++, false);
		this.AddAtlas(fatlas);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000028F4 File Offset: 0x00000AF4
	public bool ActuallyLoadAtlasOrImage(string name, string imagePath, string dataPath)
	{
		if (this.DoesContainAtlas(name))
		{
			return true;
		}
		bool flag = dataPath == "";
		FAtlas fatlas = FAtlas.CreateAtlas(name, imagePath, dataPath, FAtlasManager._nextAtlasIndex++, flag);
		if (fatlas == null)
		{
			return false;
		}
		this.AddAtlas(fatlas);
		return true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0000293C File Offset: 0x00000B3C
	private void AddAtlas(FAtlas atlas)
	{
		int count = atlas.elements.Count;
		for (int i = 0; i < count; i++)
		{
			FAtlasElement fatlasElement = atlas.elements[i];
			fatlasElement.atlas = atlas;
			fatlasElement.atlasIndex = atlas.index;
			if (this._allElementsByName.ContainsKey(fatlasElement.name))
			{
				throw new FutileException("Duplicate element name '" + fatlasElement.name + "' found! All element names must be unique!");
			}
			this._allElementsByName.Add(fatlasElement.name, fatlasElement);
		}
		this._atlases.Add(atlas);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000029D0 File Offset: 0x00000BD0
	public bool LoadAtlas(string atlasPath, TextureFormat format = TextureFormat.ARGB32, bool generateMipmaps = false)
	{
		if (this.DoesContainAtlas(atlasPath))
		{
			return true;
		}
		if (format == TextureFormat.Alpha8)
		{
			int num;
			int num2;
			IntPtr intPtr;
			if (Application.platform == RuntimePlatform.Android)
			{
				string text = string.Format("{0}_rle.bytes", atlasPath);
				IntPtr androidAssetManager = NativeExtensions.GetAndroidAssetManager();
				intPtr = NativeExtensions.decompressRLEImageAndroid(out num, out num2, text, androidAssetManager);
			}
			else if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				TextAsset textAsset = Resources.Load(string.Format("{0}_rle", atlasPath), typeof(TextAsset)) as TextAsset;
				if (textAsset == null)
				{
					return false;
				}
				byte[] bytes = textAsset.bytes;
				GCHandle gchandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
				intPtr = NativeExtensions.decompressRLEData(out num, out num2, gchandle.AddrOfPinnedObject(), bytes.Length);
				gchandle.Free();
				Resources.UnloadAsset(textAsset);
			}
			else
			{
				string text2 = string.Format("{0}/{1}_rle.bytes", Application.streamingAssetsPath, atlasPath);
				intPtr = NativeExtensions.decompressRLEFile(out num, out num2, text2);
			}
			if (intPtr != IntPtr.Zero)
			{
				Texture2D texture2D = new Texture2D(num, num2, format, false);
				texture2D.LoadRawTextureData(intPtr, num * num2);
				texture2D.Apply();
				if (generateMipmaps)
				{
					Texture2D texture2D2 = new Texture2D(num, num2, format, true);
					texture2D2.SetPixelData<byte>(texture2D.GetRawTextureData<byte>(), 0, 0);
					texture2D2.Apply(true, true);
					global::UnityEngine.Object.Destroy(texture2D);
					texture2D = texture2D2;
				}
				this.LoadAtlasFromTexture(atlasPath, atlasPath, texture2D);
				return true;
			}
			return false;
		}
		else
		{
			TextAsset textAsset2 = Resources.Load(atlasPath + "_png", typeof(TextAsset)) as TextAsset;
			if (textAsset2 != null)
			{
				Texture2D texture2D3 = new Texture2D(0, 0, format, generateMipmaps);
				texture2D3.LoadImage(textAsset2.bytes);
				Resources.UnloadAsset(textAsset2);
				this.LoadAtlasFromTexture(atlasPath, atlasPath, texture2D3);
				return true;
			}
			this.ActuallyLoadAtlasOrImage(atlasPath, atlasPath, atlasPath);
			return true;
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002B70 File Offset: 0x00000D70
	public bool LoadImage(string imagePath, bool generateMipMaps = false)
	{
		if (this.DoesContainAtlas(imagePath))
		{
			return true;
		}
		string text = imagePath + "_png";
		byte[] array = null;
		TextAsset textAsset = Resources.Load(text, typeof(TextAsset)) as TextAsset;
		if (textAsset != null)
		{
			array = textAsset.bytes;
		}
		if (array == null)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				IntPtr androidAssetManager = NativeExtensions.GetAndroidAssetManager();
				int num = NativeExtensions.readAsset(imagePath + ".png", androidAssetManager, IntPtr.Zero, 0);
				if (num > 0)
				{
					array = new byte[num];
					GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
					NativeExtensions.readAsset(imagePath + ".png", androidAssetManager, gchandle.AddrOfPinnedObject(), num);
					gchandle.Free();
				}
			}
			else
			{
				string text2 = Application.streamingAssetsPath + "/" + imagePath + ".png";
				if (File.Exists(text2))
				{
					array = File.ReadAllBytes(text2);
				}
			}
		}
		if (array != null)
		{
			Texture2D texture2D = new Texture2D(0, 0, TextureFormat.ARGB32, generateMipMaps);
			texture2D.LoadImage(array);
			this.LoadAtlasFromTexture(imagePath, texture2D);
			if (textAsset != null)
			{
				Resources.UnloadAsset(textAsset);
			}
			return true;
		}
		return this.ActuallyLoadAtlasOrImage(imagePath, imagePath, "");
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002C84 File Offset: 0x00000E84
	public void ActuallyUnloadAtlasOrImage(string name)
	{
		bool flag = false;
		for (int i = this._atlases.Count - 1; i >= 0; i--)
		{
			FAtlas fatlas = this._atlases[i];
			if (fatlas.name == name)
			{
				int count = fatlas.elements.Count;
				for (int j = 0; j < count; j++)
				{
					this._allElementsByName.Remove(fatlas.elements[j].name);
				}
				fatlas.Unload();
				this._atlases.RemoveAt(i);
				flag = true;
			}
		}
		if (flag)
		{
			Resources.UnloadUnusedAssets();
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002D1D File Offset: 0x00000F1D
	public void UnloadAtlas(string atlasPath)
	{
		this.ActuallyUnloadAtlasOrImage(atlasPath);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002D1D File Offset: 0x00000F1D
	public void UnloadImage(string imagePath)
	{
		this.ActuallyUnloadAtlasOrImage(imagePath);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002D28 File Offset: 0x00000F28
	public FAtlasElement GetElementWithName(string elementName)
	{
		FAtlasElement fatlasElement;
		if (this._allElementsByName.TryGetValue(elementName, out fatlasElement))
		{
			return fatlasElement;
		}
		return null;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002D48 File Offset: 0x00000F48
	public FFont GetFontWithName(string fontName)
	{
		if (this._fontsByName.ContainsKey(fontName))
		{
			return this._fontsByName[fontName];
		}
		throw new FutileException("Couldn't find font named '" + fontName + "'");
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002D7C File Offset: 0x00000F7C
	public bool LoadFont(string name, int size, string elementName, string configPath, FTextParams textParams)
	{
		FAtlasElement elementWithName = this.GetElementWithName(elementName);
		if (elementWithName == null)
		{
			return false;
		}
		FFont ffont = new FStaticFont(name, size, elementWithName, configPath, textParams);
		this._fonts.Add(ffont);
		this._fontsByName.Add(name, ffont);
		return true;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002DC0 File Offset: 0x00000FC0
	public void LoadDynamicFont(string name, string resourceName, int size, FontStyle style, FTextParams textParams)
	{
		FFont ffont = new FDynamicFont(name, resourceName, size, style, textParams);
		this._fonts.Add(ffont);
		this._fontsByName.Add(name, ffont);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002DF4 File Offset: 0x00000FF4
	public void UnloadFont(string name)
	{
		if (this._fontsByName.ContainsKey(name))
		{
			FFont ffont = this._fontsByName[name];
			this._fonts.Remove(ffont);
			this._fontsByName.Remove(name);
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002E38 File Offset: 0x00001038
	public void LogAllElementNames()
	{
		Debug.Log("Logging all element names:");
		foreach (KeyValuePair<string, FAtlasElement> keyValuePair in this._allElementsByName)
		{
			Debug.Log("'" + keyValuePair.Value.name + "'");
		}
	}

	// Token: 0x04000017 RID: 23
	private static int _nextAtlasIndex;

	// Token: 0x04000018 RID: 24
	private List<FAtlas> _atlases = new List<FAtlas>();

	// Token: 0x04000019 RID: 25
	private Dictionary<string, FAtlasElement> _allElementsByName = new Dictionary<string, FAtlasElement>();

	// Token: 0x0400001A RID: 26
	private List<FFont> _fonts = new List<FFont>();

	// Token: 0x0400001B RID: 27
	private Dictionary<string, FFont> _fontsByName = new Dictionary<string, FFont>();
}
