using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000239 RID: 569
public static class JSON
{
	// Token: 0x060018EF RID: 6383 RVA: 0x000A8868 File Offset: 0x000A6A68
	public static object Load(string filename)
	{
		TextAsset textAsset = null;
		string text;
		if (filename.EndsWith(".txt"))
		{
			text = File.ReadAllText(filename);
		}
		else
		{
			textAsset = Resources.Load(filename, typeof(TextAsset)) as TextAsset;
			if (textAsset == null)
			{
				return null;
			}
			text = textAsset.text;
		}
		object obj = Json.Deserialize(text);
		if (textAsset != null)
		{
			Resources.UnloadAsset(textAsset);
		}
		return JSON.ToObject(obj);
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x000A88D4 File Offset: 0x000A6AD4
	public static object LoadFromString(string jsonText)
	{
		object obj = null;
		try
		{
			obj = Json.Deserialize(jsonText);
		}
		catch (OverflowException)
		{
			global::Metro.Debug.Log("JSON.LoadFromString: Unable to parse JSON '{0}'", new object[] { jsonText });
			return null;
		}
		return JSON.ToObject(obj);
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x000A8920 File Offset: 0x000A6B20
	public static bool ToBool(object jsonObject)
	{
		return jsonObject != null && jsonObject is bool && (bool)jsonObject;
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x000A8935 File Offset: 0x000A6B35
	public static int ToInt(object jsonObject, int defaultValue = 0)
	{
		if (jsonObject == null || !(jsonObject is long))
		{
			return defaultValue;
		}
		return Convert.ToInt32((long)jsonObject);
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x000A894F File Offset: 0x000A6B4F
	public static float ToFloat(object jsonObject, float defaultValue = 0f)
	{
		if (jsonObject == null)
		{
			return defaultValue;
		}
		return Convert.ToSingle(jsonObject);
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x000A895C File Offset: 0x000A6B5C
	public static string ToString(object jsonObject)
	{
		if (jsonObject == null || !(jsonObject is string))
		{
			return null;
		}
		return jsonObject as string;
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x000A8974 File Offset: 0x000A6B74
	public static Color32 ToColor(object jsonObject)
	{
		JSON.Array array = JSON.ToArray(jsonObject);
		if (array == null || (array.Count != 3 && array.Count != 4))
		{
			return Color.white;
		}
		Color32 color = new Color32((byte)array.GetInt(0), (byte)array.GetInt(1), (byte)array.GetInt(2), byte.MaxValue);
		if (array.Count == 4)
		{
			color.a = (byte)array.GetInt(3);
		}
		return color;
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x000A89E5 File Offset: 0x000A6BE5
	public static JSON.Dictionary ToDictionary(object jsonObject)
	{
		if (jsonObject == null || !(jsonObject is JSON.Dictionary))
		{
			return null;
		}
		return jsonObject as JSON.Dictionary;
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x000A89FA File Offset: 0x000A6BFA
	public static JSON.Array ToArray(object jsonObject)
	{
		if (jsonObject == null || !(jsonObject is JSON.Array))
		{
			return null;
		}
		return jsonObject as JSON.Array;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x000A8A0F File Offset: 0x000A6C0F
	public static object ToObject(object jsonObject)
	{
		if (jsonObject is Dictionary<string, object>)
		{
			return new JSON.Dictionary(jsonObject as Dictionary<string, object>);
		}
		if (jsonObject is List<object>)
		{
			return new JSON.Array(jsonObject as List<object>);
		}
		return jsonObject;
	}

	// Token: 0x0200023A RID: 570
	public class Array
	{
		// Token: 0x060018F9 RID: 6393 RVA: 0x000A8A3A File Offset: 0x000A6C3A
		public Array(List<object> array)
		{
			this.array = array;
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x000A8A49 File Offset: 0x000A6C49
		public int Count
		{
			get
			{
				return this.array.Count;
			}
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x000A8A56 File Offset: 0x000A6C56
		public bool GetBool(int index)
		{
			return JSON.ToBool(this[index]);
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000A8A64 File Offset: 0x000A6C64
		public int GetInt(int index)
		{
			return JSON.ToInt(this[index], 0);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000A8A73 File Offset: 0x000A6C73
		public float GetFloat(int index)
		{
			return JSON.ToFloat(this[index], 0f);
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000A8A86 File Offset: 0x000A6C86
		public string GetString(int index)
		{
			return JSON.ToString(this[index]);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x000A8A94 File Offset: 0x000A6C94
		public Color32 GetColor(int index)
		{
			return JSON.ToColor(this[index]);
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x000A8AA2 File Offset: 0x000A6CA2
		public JSON.Array GetArray(int index)
		{
			return JSON.ToArray(this[index]);
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000A8AB0 File Offset: 0x000A6CB0
		public JSON.Dictionary GetDictionary(int index)
		{
			return JSON.ToDictionary(this[index]);
		}

		// Token: 0x170006C0 RID: 1728
		public object this[int index]
		{
			get
			{
				return JSON.ToObject(this.array[index]);
			}
		}

		// Token: 0x04000EEA RID: 3818
		private List<object> array;
	}

	// Token: 0x0200023B RID: 571
	public class Dictionary
	{
		// Token: 0x06001903 RID: 6403 RVA: 0x000A8AD1 File Offset: 0x000A6CD1
		public Dictionary(Dictionary<string, object> dictionary)
		{
			this.dictionary = dictionary;
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x000A8AE0 File Offset: 0x000A6CE0
		public bool GetBool(string key)
		{
			return JSON.ToBool(this[key]);
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000A8AEE File Offset: 0x000A6CEE
		public int GetInt(string key, int defaultValue = 0)
		{
			return JSON.ToInt(this[key], defaultValue);
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000A8AFD File Offset: 0x000A6CFD
		public float GetFloat(string key, float defaultValue = 0f)
		{
			return JSON.ToFloat(this[key], defaultValue);
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000A8B0C File Offset: 0x000A6D0C
		public string GetString(string key)
		{
			return JSON.ToString(this[key]);
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x000A8B1A File Offset: 0x000A6D1A
		public Color32 GetColor(string key)
		{
			return JSON.ToColor(this[key]);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x000A8B28 File Offset: 0x000A6D28
		public JSON.Array GetArray(string key)
		{
			return JSON.ToArray(this[key]);
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000A8B36 File Offset: 0x000A6D36
		public JSON.Dictionary GetDictionary(string key)
		{
			return JSON.ToDictionary(this[key]);
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000A8B44 File Offset: 0x000A6D44
		public bool ContainsKey(string key)
		{
			return this.dictionary.ContainsKey(key);
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x000A8B52 File Offset: 0x000A6D52
		public Dictionary<string, object>.KeyCollection Keys
		{
			get
			{
				return this.dictionary.Keys;
			}
		}

		// Token: 0x170006C2 RID: 1730
		public object this[string key]
		{
			get
			{
				if (!this.dictionary.ContainsKey(key))
				{
					return null;
				}
				return JSON.ToObject(this.dictionary[key]);
			}
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000A8B82 File Offset: 0x000A6D82
		public static JSON.Dictionary Merge(JSON.Dictionary left, JSON.Dictionary right)
		{
			return new JSON.Dictionary(JSON.Dictionary.MergeDictionary(left.dictionary, right.dictionary));
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000A8B9C File Offset: 0x000A6D9C
		public static Dictionary<string, object> MergeDictionary(Dictionary<string, object> left, Dictionary<string, object> right)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (string text in left.Keys)
			{
				dictionary[text] = JSON.Dictionary.CloneObject(left[text]);
			}
			foreach (string text2 in right.Keys)
			{
				object obj = (dictionary.ContainsKey(text2) ? dictionary[text2] : null);
				object obj2 = right[text2];
				dictionary[text2] = JSON.Dictionary.MergeObject(obj, obj2);
			}
			return dictionary;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000A8C6C File Offset: 0x000A6E6C
		private static object MergeObject(object left, object right)
		{
			if (left is Dictionary<string, object> && right is Dictionary<string, object>)
			{
				return JSON.Dictionary.MergeDictionary(left as Dictionary<string, object>, right as Dictionary<string, object>);
			}
			return JSON.Dictionary.CloneObject(right);
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x000A8C98 File Offset: 0x000A6E98
		private static object CloneObject(object jsonObject)
		{
			if (jsonObject is List<object>)
			{
				List<object> list = jsonObject as List<object>;
				List<object> list2 = new List<object>(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					list2.Add(JSON.Dictionary.CloneObject(list[i]));
				}
				return list2;
			}
			if (jsonObject is Dictionary<string, object>)
			{
				Dictionary<string, object> dictionary = jsonObject as Dictionary<string, object>;
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				foreach (string text in dictionary.Keys)
				{
					dictionary2[text] = JSON.Dictionary.CloneObject(dictionary[text]);
				}
				return dictionary2;
			}
			if (jsonObject is string)
			{
				return string.Copy(jsonObject as string);
			}
			return jsonObject;
		}

		// Token: 0x04000EEB RID: 3819
		private Dictionary<string, object> dictionary;
	}
}
