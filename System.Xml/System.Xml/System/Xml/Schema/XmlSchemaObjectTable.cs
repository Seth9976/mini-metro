using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	/// <summary>Provides the collections for contained elements in the <see cref="T:System.Xml.Schema.XmlSchema" /> class (for example, Attributes, AttributeGroups, Elements, and so on).</summary>
	// Token: 0x02000292 RID: 658
	public class XmlSchemaObjectTable
	{
		// Token: 0x06001E39 RID: 7737 RVA: 0x000A6DB5 File Offset: 0x000A4FB5
		internal XmlSchemaObjectTable()
		{
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000A6DD3 File Offset: 0x000A4FD3
		internal void Add(XmlQualifiedName name, XmlSchemaObject value)
		{
			this.table.Add(name, value);
			this.entries.Add(new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value));
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000A6DF4 File Offset: 0x000A4FF4
		internal void Insert(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xmlSchemaObject = null;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table[name] = value;
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries[num] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
				return;
			}
			this.Add(name, value);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000A6E44 File Offset: 0x000A5044
		internal void Replace(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xmlSchemaObject;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table[name] = value;
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries[num] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000A6E89 File Offset: 0x000A5089
		internal void Clear()
		{
			this.table.Clear();
			this.entries.Clear();
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000A6EA4 File Offset: 0x000A50A4
		internal void Remove(XmlQualifiedName name)
		{
			XmlSchemaObject xmlSchemaObject;
			if (this.table.TryGetValue(name, out xmlSchemaObject))
			{
				this.table.Remove(name);
				int num = this.FindIndexByValue(xmlSchemaObject);
				this.entries.RemoveAt(num);
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000A6EE4 File Offset: 0x000A50E4
		private int FindIndexByValue(XmlSchemaObject xso)
		{
			for (int i = 0; i < this.entries.Count; i++)
			{
				if (this.entries[i].xso == xso)
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Gets the number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>The number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000A6F1E File Offset: 0x000A511E
		public int Count
		{
			get
			{
				return this.table.Count;
			}
		}

		/// <summary>Determines if the qualified name specified exists in the collection.</summary>
		/// <returns>true if the qualified name specified exists in the collection; otherwise, false.</returns>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" />.</param>
		// Token: 0x06001E41 RID: 7745 RVA: 0x000A6F2B File Offset: 0x000A512B
		public bool Contains(XmlQualifiedName name)
		{
			return this.table.ContainsKey(name);
		}

		/// <summary>Returns the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</returns>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" /> of the element to return.</param>
		// Token: 0x170007D7 RID: 2007
		public XmlSchemaObject this[XmlQualifiedName name]
		{
			get
			{
				XmlSchemaObject xmlSchemaObject;
				if (this.table.TryGetValue(name, out xmlSchemaObject))
				{
					return xmlSchemaObject;
				}
				return null;
			}
		}

		/// <summary>Returns a collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>A collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x000A6F5C File Offset: 0x000A515C
		public ICollection Values
		{
			get
			{
				return new XmlSchemaObjectTable.ValuesCollection(this.entries, this.table.Count);
			}
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> that can iterate through <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x06001E44 RID: 7748 RVA: 0x000A6F74 File Offset: 0x000A5174
		public IDictionaryEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectTable.XSODictionaryEnumerator(this.entries, this.table.Count, XmlSchemaObjectTable.EnumeratorType.DictionaryEntry);
		}

		// Token: 0x04000D2F RID: 3375
		private Dictionary<XmlQualifiedName, XmlSchemaObject> table = new Dictionary<XmlQualifiedName, XmlSchemaObject>();

		// Token: 0x04000D30 RID: 3376
		private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries = new List<XmlSchemaObjectTable.XmlSchemaObjectEntry>();

		// Token: 0x02000293 RID: 659
		internal enum EnumeratorType
		{
			// Token: 0x04000D32 RID: 3378
			Keys,
			// Token: 0x04000D33 RID: 3379
			Values,
			// Token: 0x04000D34 RID: 3380
			DictionaryEntry
		}

		// Token: 0x02000294 RID: 660
		internal struct XmlSchemaObjectEntry
		{
			// Token: 0x06001E45 RID: 7749 RVA: 0x000A6F8D File Offset: 0x000A518D
			public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value)
			{
				this.qname = name;
				this.xso = value;
			}

			// Token: 0x04000D35 RID: 3381
			internal XmlQualifiedName qname;

			// Token: 0x04000D36 RID: 3382
			internal XmlSchemaObject xso;
		}

		// Token: 0x02000295 RID: 661
		internal class ValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x06001E46 RID: 7750 RVA: 0x000A6F9D File Offset: 0x000A519D
			internal ValuesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
				this.entries = entries;
				this.size = size;
			}

			// Token: 0x170007D9 RID: 2009
			// (get) Token: 0x06001E47 RID: 7751 RVA: 0x000A6FB3 File Offset: 0x000A51B3
			public int Count
			{
				get
				{
					return this.size;
				}
			}

			// Token: 0x170007DA RID: 2010
			// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000A6FBB File Offset: 0x000A51BB
			public object SyncRoot
			{
				get
				{
					return ((ICollection)this.entries).SyncRoot;
				}
			}

			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x06001E49 RID: 7753 RVA: 0x000A6FC8 File Offset: 0x000A51C8
			public bool IsSynchronized
			{
				get
				{
					return ((ICollection)this.entries).IsSynchronized;
				}
			}

			// Token: 0x06001E4A RID: 7754 RVA: 0x000A6FD8 File Offset: 0x000A51D8
			public void CopyTo(Array array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				for (int i = 0; i < this.size; i++)
				{
					array.SetValue(this.entries[i].xso, arrayIndex++);
				}
			}

			// Token: 0x06001E4B RID: 7755 RVA: 0x000A7030 File Offset: 0x000A5230
			public IEnumerator GetEnumerator()
			{
				return new XmlSchemaObjectTable.XSOEnumerator(this.entries, this.size, XmlSchemaObjectTable.EnumeratorType.Values);
			}

			// Token: 0x04000D37 RID: 3383
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04000D38 RID: 3384
			private int size;
		}

		// Token: 0x02000296 RID: 662
		internal class XSOEnumerator : IEnumerator
		{
			// Token: 0x06001E4C RID: 7756 RVA: 0x000A7044 File Offset: 0x000A5244
			internal XSOEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
			{
				this.entries = entries;
				this.size = size;
				this.enumType = enumType;
				this.currentIndex = -1;
			}

			// Token: 0x170007DC RID: 2012
			// (get) Token: 0x06001E4D RID: 7757 RVA: 0x000A7068 File Offset: 0x000A5268
			public object Current
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has not started. Call MoveNext.", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has already finished.", new object[] { string.Empty }));
					}
					switch (this.enumType)
					{
					case XmlSchemaObjectTable.EnumeratorType.Keys:
						return this.currentKey;
					case XmlSchemaObjectTable.EnumeratorType.Values:
						return this.currentValue;
					case XmlSchemaObjectTable.EnumeratorType.DictionaryEntry:
						return new DictionaryEntry(this.currentKey, this.currentValue);
					default:
						return null;
					}
				}
			}

			// Token: 0x06001E4E RID: 7758 RVA: 0x000A710C File Offset: 0x000A530C
			public bool MoveNext()
			{
				if (this.currentIndex >= this.size - 1)
				{
					this.currentValue = null;
					this.currentKey = null;
					return false;
				}
				this.currentIndex++;
				this.currentValue = this.entries[this.currentIndex].xso;
				this.currentKey = this.entries[this.currentIndex].qname;
				return true;
			}

			// Token: 0x06001E4F RID: 7759 RVA: 0x000A7180 File Offset: 0x000A5380
			public void Reset()
			{
				this.currentIndex = -1;
				this.currentValue = null;
				this.currentKey = null;
			}

			// Token: 0x04000D39 RID: 3385
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04000D3A RID: 3386
			private XmlSchemaObjectTable.EnumeratorType enumType;

			// Token: 0x04000D3B RID: 3387
			protected int currentIndex;

			// Token: 0x04000D3C RID: 3388
			protected int size;

			// Token: 0x04000D3D RID: 3389
			protected XmlQualifiedName currentKey;

			// Token: 0x04000D3E RID: 3390
			protected XmlSchemaObject currentValue;
		}

		// Token: 0x02000297 RID: 663
		internal class XSODictionaryEnumerator : XmlSchemaObjectTable.XSOEnumerator, IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06001E50 RID: 7760 RVA: 0x000A7197 File Offset: 0x000A5397
			internal XSODictionaryEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
				: base(entries, size, enumType)
			{
			}

			// Token: 0x170007DD RID: 2013
			// (get) Token: 0x06001E51 RID: 7761 RVA: 0x000A71A4 File Offset: 0x000A53A4
			public DictionaryEntry Entry
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has not started. Call MoveNext.", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has already finished.", new object[] { string.Empty }));
					}
					return new DictionaryEntry(this.currentKey, this.currentValue);
				}
			}

			// Token: 0x170007DE RID: 2014
			// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000A7218 File Offset: 0x000A5418
			public object Key
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has not started. Call MoveNext.", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has already finished.", new object[] { string.Empty }));
					}
					return this.currentKey;
				}
			}

			// Token: 0x170007DF RID: 2015
			// (get) Token: 0x06001E53 RID: 7763 RVA: 0x000A7280 File Offset: 0x000A5480
			public object Value
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has not started. Call MoveNext.", new object[] { string.Empty }));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(Res.GetString("Enumeration has already finished.", new object[] { string.Empty }));
					}
					return this.currentValue;
				}
			}
		}
	}
}
