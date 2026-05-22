using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace Unity.Cloud.UserReporting.Plugin.SimpleJson
{
	// Token: 0x0200036A RID: 874
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonObject : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x0600240B RID: 9227 RVA: 0x000E1053 File Offset: 0x000DF253
		public JsonObject()
		{
			this._members = new Dictionary<string, object>();
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000E1066 File Offset: 0x000DF266
		public JsonObject(IEqualityComparer<string> comparer)
		{
			this._members = new Dictionary<string, object>(comparer);
		}

		// Token: 0x17000926 RID: 2342
		public object this[int index]
		{
			get
			{
				return JsonObject.GetAtIndex(this._members, index);
			}
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x000E1088 File Offset: 0x000DF288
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

		// Token: 0x0600240F RID: 9231 RVA: 0x000E1104 File Offset: 0x000DF304
		public void Add(string key, object value)
		{
			this._members.Add(key, value);
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000E1113 File Offset: 0x000DF313
		public bool ContainsKey(string key)
		{
			return this._members.ContainsKey(key);
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x000E1121 File Offset: 0x000DF321
		public ICollection<string> Keys
		{
			get
			{
				return this._members.Keys;
			}
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000E112E File Offset: 0x000DF32E
		public bool Remove(string key)
		{
			return this._members.Remove(key);
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000E113C File Offset: 0x000DF33C
		public bool TryGetValue(string key, out object value)
		{
			return this._members.TryGetValue(key, out value);
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x000E114B File Offset: 0x000DF34B
		public ICollection<object> Values
		{
			get
			{
				return this._members.Values;
			}
		}

		// Token: 0x17000929 RID: 2345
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

		// Token: 0x06002417 RID: 9239 RVA: 0x000E1175 File Offset: 0x000DF375
		public void Add(KeyValuePair<string, object> item)
		{
			this._members.Add(item.Key, item.Value);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000E1190 File Offset: 0x000DF390
		public void Clear()
		{
			this._members.Clear();
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000E119D File Offset: 0x000DF39D
		public bool Contains(KeyValuePair<string, object> item)
		{
			return this._members.ContainsKey(item.Key) && this._members[item.Key] == item.Value;
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000E11D0 File Offset: 0x000DF3D0
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = this.Count;
			foreach (KeyValuePair<string, object> keyValuePair in this)
			{
				array[arrayIndex++] = keyValuePair;
				if (--num <= 0)
				{
					break;
				}
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x000E1240 File Offset: 0x000DF440
		public int Count
		{
			get
			{
				return this._members.Count;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x00003D18 File Offset: 0x00001F18
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x000E124D File Offset: 0x000DF44D
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this._members.Remove(item.Key);
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000E1261 File Offset: 0x000DF461
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000E1261 File Offset: 0x000DF461
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000E1273 File Offset: 0x000DF473
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this);
		}

		// Token: 0x04001878 RID: 6264
		private readonly Dictionary<string, object> _members;
	}
}
