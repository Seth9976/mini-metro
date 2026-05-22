using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001C0 RID: 448
	internal class SymbolsDictionary
	{
		// Token: 0x0600172A RID: 5930 RVA: 0x0008435E File Offset: 0x0008255E
		public SymbolsDictionary()
		{
			this.names = new Hashtable();
			this.particles = new ArrayList();
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00084383 File Offset: 0x00082583
		public int Count
		{
			get
			{
				return this.last + 1;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x0008438D File Offset: 0x0008258D
		// (set) Token: 0x0600172D RID: 5933 RVA: 0x00084395 File Offset: 0x00082595
		public bool IsUpaEnforced
		{
			get
			{
				return this.isUpaEnforced;
			}
			set
			{
				this.isUpaEnforced = value;
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000843A0 File Offset: 0x000825A0
		public int AddName(XmlQualifiedName name, object particle)
		{
			object obj = this.names[name];
			if (obj != null)
			{
				int num = (int)obj;
				if (this.particles[num] != particle)
				{
					this.isUpaEnforced = false;
				}
				return num;
			}
			this.names.Add(name, this.last);
			this.particles.Add(particle);
			int num2 = this.last;
			this.last = num2 + 1;
			return num2;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00084414 File Offset: 0x00082614
		public void AddNamespaceList(NamespaceList list, object particle, bool allowLocal)
		{
			switch (list.Type)
			{
			case NamespaceList.ListType.Any:
				this.particleLast = particle;
				return;
			case NamespaceList.ListType.Other:
				this.AddWildcard(list.Excluded, null);
				if (!allowLocal)
				{
					this.AddWildcard(string.Empty, null);
					return;
				}
				break;
			case NamespaceList.ListType.Set:
				foreach (object obj in list.Enumerate)
				{
					string text = (string)obj;
					this.AddWildcard(text, particle);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000844B0 File Offset: 0x000826B0
		private void AddWildcard(string wildcard, object particle)
		{
			if (this.wildcards == null)
			{
				this.wildcards = new Hashtable();
			}
			object obj = this.wildcards[wildcard];
			if (obj == null)
			{
				this.wildcards.Add(wildcard, this.last);
				this.particles.Add(particle);
				this.last++;
				return;
			}
			if (particle != null)
			{
				this.particles[(int)obj] = particle;
			}
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00084528 File Offset: 0x00082728
		public ICollection GetNamespaceListSymbols(NamespaceList list)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.names.Keys)
			{
				XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
				if (xmlQualifiedName != XmlQualifiedName.Empty && list.Allows(xmlQualifiedName))
				{
					arrayList.Add(this.names[xmlQualifiedName]);
				}
			}
			if (this.wildcards != null)
			{
				foreach (object obj2 in this.wildcards.Keys)
				{
					string text = (string)obj2;
					if (list.Allows(text))
					{
						arrayList.Add(this.wildcards[text]);
					}
				}
			}
			if (list.Type == NamespaceList.ListType.Any || list.Type == NamespaceList.ListType.Other)
			{
				arrayList.Add(this.last);
			}
			return arrayList;
		}

		// Token: 0x1700059A RID: 1434
		public int this[XmlQualifiedName name]
		{
			get
			{
				object obj = this.names[name];
				if (obj != null)
				{
					return (int)obj;
				}
				if (this.wildcards != null)
				{
					obj = this.wildcards[name.Namespace];
					if (obj != null)
					{
						return (int)obj;
					}
				}
				return this.last;
			}
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0008468E File Offset: 0x0008288E
		public bool Exists(XmlQualifiedName name)
		{
			return this.names[name] != null;
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000846A1 File Offset: 0x000828A1
		public object GetParticle(int symbol)
		{
			if (symbol != this.last)
			{
				return this.particles[symbol];
			}
			return this.particleLast;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000846C0 File Offset: 0x000828C0
		public string NameOf(int symbol)
		{
			foreach (object obj in this.names)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if ((int)dictionaryEntry.Value == symbol)
				{
					return ((XmlQualifiedName)dictionaryEntry.Key).ToString();
				}
			}
			if (this.wildcards != null)
			{
				foreach (object obj2 in this.wildcards)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if ((int)dictionaryEntry2.Value == symbol)
					{
						return (string)dictionaryEntry2.Key + ":*";
					}
				}
			}
			return "##other:*";
		}

		// Token: 0x040008FC RID: 2300
		private int last;

		// Token: 0x040008FD RID: 2301
		private Hashtable names;

		// Token: 0x040008FE RID: 2302
		private Hashtable wildcards;

		// Token: 0x040008FF RID: 2303
		private ArrayList particles;

		// Token: 0x04000900 RID: 2304
		private object particleLast;

		// Token: 0x04000901 RID: 2305
		private bool isUpaEnforced = true;
	}
}
