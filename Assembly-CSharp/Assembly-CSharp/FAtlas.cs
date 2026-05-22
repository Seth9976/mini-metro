using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class FAtlas
{
	// Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000002FC
	public FAtlas(string name, Texture texture, int index)
	{
		this._name = name;
		this._dataPath = "";
		this._index = index;
		this._texture = texture;
		this._texture.name = name;
		this._textureSize = new Vector2((float)this._texture.width, (float)this._texture.height);
		this.CreateAtlasFromSingleImage();
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0000217C File Offset: 0x0000037C
	public FAtlas(string name, string dataPath, Texture texture, int index, bool shouldLoadAsSingleImage = false)
	{
		this._name = name;
		this._dataPath = dataPath;
		this._index = index;
		this._texture = texture;
		this._textureSize = new Vector2((float)this._texture.width, (float)this._texture.height);
		if (shouldLoadAsSingleImage)
		{
			this._isSingleImage = true;
			this.CreateAtlasFromSingleImage();
			return;
		}
		this._isSingleImage = false;
		this.LoadAtlasData();
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002204 File Offset: 0x00000404
	public static FAtlas CreateAtlas(string name, string imagePath, string dataPath, int index, bool shouldLoadAsSingleImage)
	{
		Texture texture = Resources.Load(imagePath, typeof(Texture)) as Texture;
		if (texture == null)
		{
			return null;
		}
		return new FAtlas(name, dataPath, texture, index, shouldLoadAsSingleImage)
		{
			_isTextureAnAsset = true
		};
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002244 File Offset: 0x00000444
	private void LoadAtlasData()
	{
		TextAsset textAsset = Resources.Load(this._dataPath, typeof(TextAsset)) as TextAsset;
		if (textAsset == null)
		{
			throw new FutileException("Couldn't load the atlas data from: " + this._dataPath);
		}
		Dictionary<string, object> dictionary = textAsset.text.dictionaryFromJson();
		if (dictionary == null)
		{
			throw new FutileException("The atlas at " + this._dataPath + " was not a proper JSON file. Make sure to select \"Unity3D\" in TexturePacker.");
		}
		Dictionary<string, object> dictionary2 = (Dictionary<string, object>)dictionary["frames"];
		float resourceScaleInverse = Futile.resourceScaleInverse;
		int num = 0;
		foreach (KeyValuePair<string, object> keyValuePair in dictionary2)
		{
			FAtlasElement fatlasElement = new FAtlasElement();
			fatlasElement.indexInAtlas = num++;
			string text = keyValuePair.Key;
			if (Futile.shouldRemoveAtlasElementFileExtensions)
			{
				int num2 = text.LastIndexOf(".");
				if (num2 >= 0)
				{
					text = text.Substring(0, num2);
				}
			}
			fatlasElement.name = text;
			IDictionary dictionary3 = (IDictionary)keyValuePair.Value;
			fatlasElement.isTrimmed = (bool)dictionary3["trimmed"];
			if ((bool)dictionary3["rotated"])
			{
				throw new NotSupportedException("Futile no longer supports TexturePacker's \"rotated\" flag. Please disable it when creating the " + this._dataPath + " atlas.");
			}
			IDictionary dictionary4 = (IDictionary)dictionary3["frame"];
			float num3 = float.Parse(dictionary4["x"].ToString());
			float num4 = float.Parse(dictionary4["y"].ToString());
			float num5 = float.Parse(dictionary4["w"].ToString());
			float num6 = float.Parse(dictionary4["h"].ToString());
			Rect rect = new Rect(num3 / this._textureSize.x, (this._textureSize.y - num4 - num6) / this._textureSize.y, num5 / this._textureSize.x, num6 / this._textureSize.y);
			fatlasElement.uvRect = rect;
			fatlasElement.uvTopLeft.Set(rect.xMin, rect.yMax);
			fatlasElement.uvTopRight.Set(rect.xMax, rect.yMax);
			fatlasElement.uvBottomRight.Set(rect.xMax, rect.yMin);
			fatlasElement.uvBottomLeft.Set(rect.xMin, rect.yMin);
			IDictionary dictionary5 = (IDictionary)dictionary3["sourceSize"];
			fatlasElement.sourcePixelSize.x = float.Parse(dictionary5["w"].ToString());
			fatlasElement.sourcePixelSize.y = float.Parse(dictionary5["h"].ToString());
			fatlasElement.sourceSize.x = fatlasElement.sourcePixelSize.x * resourceScaleInverse;
			fatlasElement.sourceSize.y = fatlasElement.sourcePixelSize.y * resourceScaleInverse;
			IDictionary dictionary6 = (IDictionary)dictionary3["spriteSourceSize"];
			float num7 = float.Parse(dictionary6["x"].ToString()) * resourceScaleInverse;
			float num8 = float.Parse(dictionary6["y"].ToString()) * resourceScaleInverse;
			float num9 = float.Parse(dictionary6["w"].ToString()) * resourceScaleInverse;
			float num10 = float.Parse(dictionary6["h"].ToString()) * resourceScaleInverse;
			fatlasElement.sourceRect = new Rect(num7, num8, num9, num10);
			this._elements.Add(fatlasElement);
			this._elementsByName.Add(fatlasElement.name, fatlasElement);
		}
		Resources.UnloadAsset(textAsset);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000261C File Offset: 0x0000081C
	private void CreateAtlasFromSingleImage()
	{
		FAtlasElement fatlasElement = new FAtlasElement();
		fatlasElement.name = this._name;
		fatlasElement.indexInAtlas = 0;
		float resourceScaleInverse = Futile.resourceScaleInverse;
		Rect rect = new Rect(0f, 0f, 1f, 1f);
		fatlasElement.uvRect = rect;
		fatlasElement.uvTopLeft.Set(rect.xMin, rect.yMax);
		fatlasElement.uvTopRight.Set(rect.xMax, rect.yMax);
		fatlasElement.uvBottomRight.Set(rect.xMax, rect.yMin);
		fatlasElement.uvBottomLeft.Set(rect.xMin, rect.yMin);
		fatlasElement.sourceSize = new Vector2(this._textureSize.x * resourceScaleInverse, this._textureSize.y * resourceScaleInverse);
		fatlasElement.sourcePixelSize = new Vector2(this._textureSize.x, this._textureSize.y);
		fatlasElement.sourceRect = new Rect(0f, 0f, this._textureSize.x * resourceScaleInverse, this._textureSize.y * resourceScaleInverse);
		fatlasElement.isTrimmed = false;
		this._elements.Add(fatlasElement);
		this._elementsByName.Add(fatlasElement.name, fatlasElement);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002768 File Offset: 0x00000968
	public void Unload()
	{
		if (this._isTextureAnAsset)
		{
			Resources.UnloadAsset(this._texture);
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0000277D File Offset: 0x0000097D
	public void DestroyTexture()
	{
		global::UnityEngine.Object.Destroy(this._texture);
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600000A RID: 10 RVA: 0x0000278A File Offset: 0x0000098A
	public List<FAtlasElement> elements
	{
		get
		{
			return this._elements;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600000B RID: 11 RVA: 0x00002792 File Offset: 0x00000992
	public int index
	{
		get
		{
			return this._index;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600000C RID: 12 RVA: 0x0000279A File Offset: 0x0000099A
	public Texture texture
	{
		get
		{
			return this._texture;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600000D RID: 13 RVA: 0x000027A2 File Offset: 0x000009A2
	public Vector2 textureSize
	{
		get
		{
			return this._textureSize;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600000E RID: 14 RVA: 0x000027AA File Offset: 0x000009AA
	public string name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600000F RID: 15 RVA: 0x000027B2 File Offset: 0x000009B2
	public string dataPath
	{
		get
		{
			return this._dataPath;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000010 RID: 16 RVA: 0x000027BA File Offset: 0x000009BA
	public bool isSingleImage
	{
		get
		{
			return this._isSingleImage;
		}
	}

	// Token: 0x0400000E RID: 14
	private string _name;

	// Token: 0x0400000F RID: 15
	private string _dataPath;

	// Token: 0x04000010 RID: 16
	private int _index;

	// Token: 0x04000011 RID: 17
	private List<FAtlasElement> _elements = new List<FAtlasElement>();

	// Token: 0x04000012 RID: 18
	private Dictionary<string, FAtlasElement> _elementsByName = new Dictionary<string, FAtlasElement>();

	// Token: 0x04000013 RID: 19
	private Texture _texture;

	// Token: 0x04000014 RID: 20
	private Vector2 _textureSize;

	// Token: 0x04000015 RID: 21
	private bool _isSingleImage;

	// Token: 0x04000016 RID: 22
	private bool _isTextureAnAsset;
}
