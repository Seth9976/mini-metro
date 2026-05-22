using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200009A RID: 154
	internal class XmlName : IXmlSchemaInfo
	{
		// Token: 0x06000932 RID: 2354 RVA: 0x00029F20 File Offset: 0x00028120
		public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
		{
			if (schemaInfo == null)
			{
				return new XmlName(prefix, localName, ns, hashCode, ownerDoc, next);
			}
			return new XmlNameEx(prefix, localName, ns, hashCode, ownerDoc, next, schemaInfo);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00029F43 File Offset: 0x00028143
		internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next)
		{
			this.prefix = prefix;
			this.localName = localName;
			this.ns = ns;
			this.name = null;
			this.hashCode = hashCode;
			this.ownerDoc = ownerDoc;
			this.next = next;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00029F7F File Offset: 0x0002817F
		public string LocalName
		{
			get
			{
				return this.localName;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00029F87 File Offset: 0x00028187
		public string NamespaceURI
		{
			get
			{
				return this.ns;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00029F8F File Offset: 0x0002818F
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00029F97 File Offset: 0x00028197
		public int HashCode
		{
			get
			{
				return this.hashCode;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00029F9F File Offset: 0x0002819F
		public XmlDocument OwnerDocument
		{
			get
			{
				return this.ownerDoc;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00029FA8 File Offset: 0x000281A8
		public string Name
		{
			get
			{
				if (this.name == null)
				{
					if (this.prefix.Length > 0)
					{
						if (this.localName.Length > 0)
						{
							string text = this.prefix + ":" + this.localName;
							XmlNameTable nameTable = this.ownerDoc.NameTable;
							lock (nameTable)
							{
								if (this.name == null)
								{
									this.name = this.ownerDoc.NameTable.Add(text);
								}
								goto IL_0099;
							}
						}
						this.name = this.prefix;
					}
					else
					{
						this.name = this.localName;
					}
				}
				IL_0099:
				return this.name;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual XmlSchemaValidity Validity
		{
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual bool IsNil
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual XmlSchemaSimpleType MemberType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual XmlSchemaType SchemaType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual XmlSchemaElement SchemaElement
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002A064 File Offset: 0x00028264
		public virtual bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo == null;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002A06C File Offset: 0x0002826C
		public static int GetHashCode(string name)
		{
			int num = 0;
			if (name != null)
			{
				for (int i = name.Length - 1; i >= 0; i--)
				{
					char c = name[i];
					if (c == ':')
					{
						break;
					}
					num += (num << 7) ^ (int)c;
				}
				num -= num >> 17;
				num -= num >> 11;
				num -= num >> 5;
			}
			return num;
		}

		// Token: 0x040003F8 RID: 1016
		private string prefix;

		// Token: 0x040003F9 RID: 1017
		private string localName;

		// Token: 0x040003FA RID: 1018
		private string ns;

		// Token: 0x040003FB RID: 1019
		private string name;

		// Token: 0x040003FC RID: 1020
		private int hashCode;

		// Token: 0x040003FD RID: 1021
		internal XmlDocument ownerDoc;

		// Token: 0x040003FE RID: 1022
		internal XmlName next;
	}
}
