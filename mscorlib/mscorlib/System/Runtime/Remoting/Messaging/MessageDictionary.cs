using System;
using System.Collections;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200049B RID: 1179
	[Serializable]
	internal class MessageDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06002611 RID: 9745 RVA: 0x000984DD File Offset: 0x000966DD
		public MessageDictionary(IMethodMessage message)
		{
			this._message = message;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x000984EC File Offset: 0x000966EC
		internal bool HasUserData()
		{
			if (this._internalProperties == null)
			{
				return false;
			}
			if (this._internalProperties is MessageDictionary)
			{
				return ((MessageDictionary)this._internalProperties).HasUserData();
			}
			return this._internalProperties.Count > 0;
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x00098524 File Offset: 0x00096724
		internal IDictionary InternalDictionary
		{
			get
			{
				if (this._internalProperties != null && this._internalProperties is MessageDictionary)
				{
					return ((MessageDictionary)this._internalProperties).InternalDictionary;
				}
				return this._internalProperties;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x00098552 File Offset: 0x00096752
		public string[] MethodKeys
		{
			set
			{
				this._methodKeys = value;
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0009855B File Offset: 0x0009675B
		protected virtual IDictionary AllocInternalProperties()
		{
			this._ownProperties = true;
			return new Hashtable();
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x00098569 File Offset: 0x00096769
		public IDictionary GetInternalProperties()
		{
			if (this._internalProperties == null)
			{
				this._internalProperties = this.AllocInternalProperties();
			}
			return this._internalProperties;
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x00098588 File Offset: 0x00096788
		private bool IsOverridenKey(string key)
		{
			if (this._ownProperties)
			{
				return false;
			}
			foreach (string text in this._methodKeys)
			{
				if (key == text)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06002618 RID: 9752 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000507 RID: 1287
		public object this[object key]
		{
			get
			{
				string text = (string)key;
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					if (this._methodKeys[i] == text)
					{
						return this.GetMethodProperty(text);
					}
				}
				if (this._internalProperties != null)
				{
					return this._internalProperties[key];
				}
				return null;
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x00098624 File Offset: 0x00096824
		protected virtual object GetMethodProperty(string key)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1637783905U)
			{
				if (num <= 1201911322U)
				{
					if (num != 990701179U)
					{
						if (num == 1201911322U)
						{
							if (key == "__CallContext")
							{
								return this._message.LogicalCallContext;
							}
						}
					}
					else if (key == "__Uri")
					{
						return this._message.Uri;
					}
				}
				else if (num != 1619225942U)
				{
					if (num == 1637783905U)
					{
						if (key == "__Return")
						{
							return ((IMethodReturnMessage)this._message).ReturnValue;
						}
					}
				}
				else if (key == "__Args")
				{
					return this._message.Args;
				}
			}
			else if (num <= 2010141056U)
			{
				if (num != 1960967436U)
				{
					if (num == 2010141056U)
					{
						if (key == "__TypeName")
						{
							return this._message.TypeName;
						}
					}
				}
				else if (key == "__OutArgs")
				{
					return ((IMethodReturnMessage)this._message).OutArgs;
				}
			}
			else if (num != 3166241401U)
			{
				if (num == 3679129400U)
				{
					if (key == "__MethodSignature")
					{
						return this._message.MethodSignature;
					}
				}
			}
			else if (key == "__MethodName")
			{
				return this._message.MethodName;
			}
			return null;
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000987A8 File Offset: 0x000969A8
		protected virtual void SetMethodProperty(string key, object value)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1637783905U)
			{
				if (num <= 1201911322U)
				{
					if (num != 990701179U)
					{
						if (num != 1201911322U)
						{
							return;
						}
						key == "__CallContext";
						return;
					}
					else
					{
						if (!(key == "__Uri"))
						{
							return;
						}
						((IInternalMessage)this._message).Uri = (string)value;
						return;
					}
				}
				else
				{
					if (num == 1619225942U)
					{
						key == "__Args";
						return;
					}
					if (num != 1637783905U)
					{
						return;
					}
					key == "__Return";
					return;
				}
			}
			else if (num <= 2010141056U)
			{
				if (num == 1960967436U)
				{
					key == "__OutArgs";
					return;
				}
				if (num != 2010141056U)
				{
					return;
				}
				key == "__TypeName";
				return;
			}
			else
			{
				if (num == 3166241401U)
				{
					key == "__MethodName";
					return;
				}
				if (num != 3679129400U)
				{
					return;
				}
				key == "__MethodSignature";
				return;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x000988A0 File Offset: 0x00096AA0
		public ICollection Keys
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					arrayList.Add(this._methodKeys[i]);
				}
				if (this._internalProperties != null)
				{
					foreach (object obj in this._internalProperties.Keys)
					{
						string text = (string)obj;
						if (!this.IsOverridenKey(text))
						{
							arrayList.Add(text);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x0009893C File Offset: 0x00096B3C
		public ICollection Values
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this._methodKeys.Length; i++)
				{
					arrayList.Add(this.GetMethodProperty(this._methodKeys[i]));
				}
				if (this._internalProperties != null)
				{
					foreach (object obj in this._internalProperties)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						if (!this.IsOverridenKey((string)dictionaryEntry.Key))
						{
							arrayList.Add(dictionaryEntry.Value);
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000989EC File Offset: 0x00096BEC
		public void Add(object key, object value)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					this.SetMethodProperty(text, value);
					return;
				}
			}
			if (this._internalProperties == null)
			{
				this._internalProperties = this.AllocInternalProperties();
			}
			this._internalProperties[key] = value;
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00098A4D File Offset: 0x00096C4D
		public void Clear()
		{
			if (this._internalProperties != null)
			{
				this._internalProperties.Clear();
			}
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00098A64 File Offset: 0x00096C64
		public bool Contains(object key)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					return true;
				}
			}
			return this._internalProperties != null && this._internalProperties.Contains(key);
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x00098AB4 File Offset: 0x00096CB4
		public void Remove(object key)
		{
			string text = (string)key;
			for (int i = 0; i < this._methodKeys.Length; i++)
			{
				if (this._methodKeys[i] == text)
				{
					throw new ArgumentException("key was invalid");
				}
			}
			if (this._internalProperties != null)
			{
				this._internalProperties.Remove(key);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x00098B0A File Offset: 0x00096D0A
		public int Count
		{
			get
			{
				if (this._internalProperties != null)
				{
					return this._internalProperties.Count + this._methodKeys.Length;
				}
				return this._methodKeys.Length;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x000025B1 File Offset: 0x000007B1
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x00098B31 File Offset: 0x00096D31
		public void CopyTo(Array array, int index)
		{
			this.Values.CopyTo(array, index);
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x00098B40 File Offset: 0x00096D40
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MessageDictionary.DictionaryEnumerator(this);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x00098B40 File Offset: 0x00096D40
		public IDictionaryEnumerator GetEnumerator()
		{
			return new MessageDictionary.DictionaryEnumerator(this);
		}

		// Token: 0x040012FA RID: 4858
		private IDictionary _internalProperties;

		// Token: 0x040012FB RID: 4859
		protected IMethodMessage _message;

		// Token: 0x040012FC RID: 4860
		private string[] _methodKeys;

		// Token: 0x040012FD RID: 4861
		private bool _ownProperties;

		// Token: 0x0200049C RID: 1180
		private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600262A RID: 9770 RVA: 0x00098B48 File Offset: 0x00096D48
			public DictionaryEnumerator(MessageDictionary methodDictionary)
			{
				this._methodDictionary = methodDictionary;
				this._hashtableEnum = ((this._methodDictionary._internalProperties != null) ? this._methodDictionary._internalProperties.GetEnumerator() : null);
				this._posMethod = -1;
			}

			// Token: 0x1700050D RID: 1293
			// (get) Token: 0x0600262B RID: 9771 RVA: 0x00098B84 File Offset: 0x00096D84
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x0600262C RID: 9772 RVA: 0x00098B94 File Offset: 0x00096D94
			public bool MoveNext()
			{
				if (this._posMethod != -2)
				{
					this._posMethod++;
					if (this._posMethod < this._methodDictionary._methodKeys.Length)
					{
						return true;
					}
					this._posMethod = -2;
				}
				if (this._hashtableEnum == null)
				{
					return false;
				}
				while (this._hashtableEnum.MoveNext())
				{
					if (!this._methodDictionary.IsOverridenKey((string)this._hashtableEnum.Key))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600262D RID: 9773 RVA: 0x00098C0F File Offset: 0x00096E0F
			public void Reset()
			{
				this._posMethod = -1;
				this._hashtableEnum.Reset();
			}

			// Token: 0x1700050E RID: 1294
			// (get) Token: 0x0600262E RID: 9774 RVA: 0x00098C24 File Offset: 0x00096E24
			public DictionaryEntry Entry
			{
				get
				{
					if (this._posMethod >= 0)
					{
						return new DictionaryEntry(this._methodDictionary._methodKeys[this._posMethod], this._methodDictionary.GetMethodProperty(this._methodDictionary._methodKeys[this._posMethod]));
					}
					if (this._posMethod == -1 || this._hashtableEnum == null)
					{
						throw new InvalidOperationException("The enumerator is positioned before the first element of the collection or after the last element");
					}
					return this._hashtableEnum.Entry;
				}
			}

			// Token: 0x1700050F RID: 1295
			// (get) Token: 0x0600262F RID: 9775 RVA: 0x00098C98 File Offset: 0x00096E98
			public object Key
			{
				get
				{
					return this.Entry.Key;
				}
			}

			// Token: 0x17000510 RID: 1296
			// (get) Token: 0x06002630 RID: 9776 RVA: 0x00098CB4 File Offset: 0x00096EB4
			public object Value
			{
				get
				{
					return this.Entry.Value;
				}
			}

			// Token: 0x040012FE RID: 4862
			private MessageDictionary _methodDictionary;

			// Token: 0x040012FF RID: 4863
			private IDictionaryEnumerator _hashtableEnum;

			// Token: 0x04001300 RID: 4864
			private int _posMethod;
		}
	}
}
