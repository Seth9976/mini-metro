using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000126 RID: 294
	internal class NameTable : INameScope
	{
		// Token: 0x06000EA5 RID: 3749 RVA: 0x0003FF04 File Offset: 0x0003E104
		internal void Add(XmlQualifiedName qname, object value)
		{
			this.Add(qname.Name, qname.Namespace, value);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003FF1C File Offset: 0x0003E11C
		internal void Add(string name, string ns, object value)
		{
			NameKey nameKey = new NameKey(name, ns);
			this.table.Add(nameKey, value);
		}

		// Token: 0x170003E0 RID: 992
		internal object this[XmlQualifiedName qname]
		{
			get
			{
				return this.table[new NameKey(qname.Name, qname.Namespace)];
			}
			set
			{
				this.table[new NameKey(qname.Name, qname.Namespace)] = value;
			}
		}

		// Token: 0x170003E1 RID: 993
		internal object this[string name, string ns]
		{
			get
			{
				return this.table[new NameKey(name, ns)];
			}
			set
			{
				this.table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		object INameScope.this[string name, string ns]
		{
			get
			{
				return this.table[new NameKey(name, ns)];
			}
			set
			{
				this.table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0003FFA4 File Offset: 0x0003E1A4
		internal ICollection Values
		{
			get
			{
				return this.table.Values;
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
		internal Array ToArray(Type type)
		{
			Array array = Array.CreateInstance(type, this.table.Count);
			this.table.Values.CopyTo(array, 0);
			return array;
		}

		// Token: 0x04000638 RID: 1592
		private Hashtable table = new Hashtable();
	}
}
