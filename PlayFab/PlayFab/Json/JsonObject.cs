using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace PlayFab.Json
{
	// Token: 0x0200003F RID: 63
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("simple-json", "1.0.0")]
	public class JsonObject : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x00013853 File Offset: 0x00011A53
		public JsonObject()
		{
			this._members = new Dictionary<string, object>(16);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00013868 File Offset: 0x00011A68
		public JsonObject(IEqualityComparer<string> comparer)
		{
			this._members = new Dictionary<string, object>(comparer);
		}

		// Token: 0x1700001C RID: 28
		public object this[int index]
		{
			get
			{
				return JsonObject.GetAtIndex(this._members, index);
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001388C File Offset: 0x00011A8C
		internal static object GetAtIndex(IDictionary<string, object> obj, int index)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (index >= obj.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int num = 0;
			foreach (KeyValuePair<string, object> keyValuePair in obj)
			{
				if (num++ == index)
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00013908 File Offset: 0x00011B08
		public void Add(string key, object value)
		{
			this._members.Add(key, value);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00013917 File Offset: 0x00011B17
		public bool ContainsKey(string key)
		{
			return this._members.ContainsKey(key);
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00013925 File Offset: 0x00011B25
		public ICollection<string> Keys
		{
			get
			{
				return this._members.Keys;
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00013932 File Offset: 0x00011B32
		public bool Remove(string key)
		{
			return this._members.Remove(key);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00013940 File Offset: 0x00011B40
		public bool TryGetValue(string key, out object value)
		{
			return this._members.TryGetValue(key, out value);
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001394F File Offset: 0x00011B4F
		public ICollection<object> Values
		{
			get
			{
				return this._members.Values;
			}
		}

		// Token: 0x1700001F RID: 31
		public object this[string key]
		{
			get
			{
				return this._members[key];
			}
			set
			{
				this._members[key] = value;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00013979 File Offset: 0x00011B79
		public void Add(KeyValuePair<string, object> item)
		{
			this._members.Add(item.Key, item.Value);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00013994 File Offset: 0x00011B94
		public void Clear()
		{
			this._members.Clear();
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000139A4 File Offset: 0x00011BA4
		public bool Contains(KeyValuePair<string, object> item)
		{
			object obj;
			return this._members.TryGetValue(item.Key, out obj) && obj == item.Value;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000139D4 File Offset: 0x00011BD4
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = this.Count;
			foreach (KeyValuePair<string, object> keyValuePair in this._members)
			{
				array[arrayIndex++] = keyValuePair;
				if (--num <= 0)
				{
					break;
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00013A4C File Offset: 0x00011C4C
		public int Count
		{
			get
			{
				return this._members.Count;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00013A59 File Offset: 0x00011C59
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00013A5C File Offset: 0x00011C5C
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this._members.Remove(item.Key);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00013A70 File Offset: 0x00011C70
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00013A70 File Offset: 0x00011C70
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00013A82 File Offset: 0x00011C82
		public override string ToString()
		{
			return PlayFabSimpleJson.SerializeObject(this._members, null);
		}

		// Token: 0x0400034E RID: 846
		private const int DICTIONARY_DEFAULT_SIZE = 16;

		// Token: 0x0400034F RID: 847
		private readonly Dictionary<string, object> _members;
	}
}
