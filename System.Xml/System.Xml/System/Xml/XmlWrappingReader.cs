using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000078 RID: 120
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x00021384 File Offset: 0x0001F584
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.reader = baseReader;
			this.readerAsIXmlLineInfo = baseReader as IXmlLineInfo;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0002139F File Offset: 0x0001F59F
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.reader.Settings;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x000213AC File Offset: 0x0001F5AC
		public override XmlNodeType NodeType
		{
			get
			{
				return this.reader.NodeType;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x000213B9 File Offset: 0x0001F5B9
		public override string Name
		{
			get
			{
				return this.reader.Name;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x000213C6 File Offset: 0x0001F5C6
		public override string LocalName
		{
			get
			{
				return this.reader.LocalName;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x000213D3 File Offset: 0x0001F5D3
		public override string NamespaceURI
		{
			get
			{
				return this.reader.NamespaceURI;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x000213E0 File Offset: 0x0001F5E0
		public override string Prefix
		{
			get
			{
				return this.reader.Prefix;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x000213ED File Offset: 0x0001F5ED
		public override bool HasValue
		{
			get
			{
				return this.reader.HasValue;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000213FA File Offset: 0x0001F5FA
		public override string Value
		{
			get
			{
				return this.reader.Value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00021407 File Offset: 0x0001F607
		public override int Depth
		{
			get
			{
				return this.reader.Depth;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0000BDD2 File Offset: 0x00009FD2
		public override string BaseURI
		{
			get
			{
				return this.reader.BaseURI;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0000BDDF File Offset: 0x00009FDF
		public override bool IsEmptyElement
		{
			get
			{
				return this.reader.IsEmptyElement;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00021414 File Offset: 0x0001F614
		public override bool IsDefault
		{
			get
			{
				return this.reader.IsDefault;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00021421 File Offset: 0x0001F621
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.reader.XmlSpace;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0002142E File Offset: 0x0001F62E
		public override string XmlLang
		{
			get
			{
				return this.reader.XmlLang;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0002143B File Offset: 0x0001F63B
		public override Type ValueType
		{
			get
			{
				return this.reader.ValueType;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00021448 File Offset: 0x0001F648
		public override int AttributeCount
		{
			get
			{
				return this.reader.AttributeCount;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00021455 File Offset: 0x0001F655
		public override bool EOF
		{
			get
			{
				return this.reader.EOF;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00021462 File Offset: 0x0001F662
		public override ReadState ReadState
		{
			get
			{
				return this.reader.ReadState;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0002146F File Offset: 0x0001F66F
		public override bool HasAttributes
		{
			get
			{
				return this.reader.HasAttributes;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0000BE25 File Offset: 0x0000A025
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0002147C File Offset: 0x0001F67C
		public override bool CanResolveEntity
		{
			get
			{
				return this.reader.CanResolveEntity;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00021489 File Offset: 0x0001F689
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.reader.SchemaInfo;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00021496 File Offset: 0x0001F696
		public override char QuoteChar
		{
			get
			{
				return this.reader.QuoteChar;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000214A3 File Offset: 0x0001F6A3
		public override string GetAttribute(string name)
		{
			return this.reader.GetAttribute(name);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000214B1 File Offset: 0x0001F6B1
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this.reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000214C0 File Offset: 0x0001F6C0
		public override string GetAttribute(int i)
		{
			return this.reader.GetAttribute(i);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000214CE File Offset: 0x0001F6CE
		public override bool MoveToAttribute(string name)
		{
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000214DC File Offset: 0x0001F6DC
		public override bool MoveToAttribute(string name, string ns)
		{
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000214EB File Offset: 0x0001F6EB
		public override void MoveToAttribute(int i)
		{
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000214F9 File Offset: 0x0001F6F9
		public override bool MoveToFirstAttribute()
		{
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00021506 File Offset: 0x0001F706
		public override bool MoveToNextAttribute()
		{
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00021513 File Offset: 0x0001F713
		public override bool MoveToElement()
		{
			return this.reader.MoveToElement();
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00021520 File Offset: 0x0001F720
		public override bool Read()
		{
			return this.reader.Read();
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002152D File Offset: 0x0001F72D
		public override void Close()
		{
			this.reader.Close();
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0002153A File Offset: 0x0001F73A
		public override void Skip()
		{
			this.reader.Skip();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00021547 File Offset: 0x0001F747
		public override string LookupNamespace(string prefix)
		{
			return this.reader.LookupNamespace(prefix);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00021555 File Offset: 0x0001F755
		public override void ResolveEntity()
		{
			this.reader.ResolveEntity();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00021562 File Offset: 0x0001F762
		public override bool ReadAttributeValue()
		{
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0002156F File Offset: 0x0001F76F
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo != null && this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00021586 File Offset: 0x0001F786
		public virtual int LineNumber
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0002159D File Offset: 0x0001F79D
		public virtual int LinePosition
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x000215B4 File Offset: 0x0001F7B4
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.reader.DtdInfo;
			}
		}

		// Token: 0x0400031D RID: 797
		protected XmlReader reader;

		// Token: 0x0400031E RID: 798
		protected IXmlLineInfo readerAsIXmlLineInfo;
	}
}
