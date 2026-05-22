using System;

namespace System.Xml
{
	// Token: 0x0200007F RID: 127
	internal class XsdCachingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x00021D93 File Offset: 0x0001FF93
		internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod)
		{
			this.coreReader = reader;
			this.lineInfo = lineInfo;
			this.cacheHandler = handlerMethod;
			this.attributeEvents = new ValidatingReaderNodeData[8];
			this.contentEvents = new ValidatingReaderNodeData[4];
			this.Init();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00021DD0 File Offset: 0x0001FFD0
		private void Init()
		{
			this.coreReaderNameTable = this.coreReader.NameTable;
			this.cacheState = XsdCachingReader.CachingReaderState.Init;
			this.contentIndex = 0;
			this.currentAttrIndex = -1;
			this.currentContentIndex = -1;
			this.attributeCount = 0;
			this.cachedNode = null;
			this.readAhead = false;
			if (this.coreReader.NodeType == XmlNodeType.Element)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(this.coreReader.NodeType);
				validatingReaderNodeData.SetItemData(this.coreReader.LocalName, this.coreReader.Prefix, this.coreReader.NamespaceURI, this.coreReader.Depth);
				validatingReaderNodeData.SetLineInfo(this.lineInfo);
				this.RecordAttributes();
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00021E81 File Offset: 0x00020081
		internal void Reset(XmlReader reader)
		{
			this.coreReader = reader;
			this.Init();
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00021E90 File Offset: 0x00020090
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.coreReader.Settings;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00021E9D File Offset: 0x0002009D
		public override XmlNodeType NodeType
		{
			get
			{
				return this.cachedNode.NodeType;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00021EAA File Offset: 0x000200AA
		public override string Name
		{
			get
			{
				return this.cachedNode.GetAtomizedNameWPrefix(this.coreReaderNameTable);
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00021EBD File Offset: 0x000200BD
		public override string LocalName
		{
			get
			{
				return this.cachedNode.LocalName;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00021ECA File Offset: 0x000200CA
		public override string NamespaceURI
		{
			get
			{
				return this.cachedNode.Namespace;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00021ED7 File Offset: 0x000200D7
		public override string Prefix
		{
			get
			{
				return this.cachedNode.Prefix;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00021EE4 File Offset: 0x000200E4
		public override bool HasValue
		{
			get
			{
				return XmlReader.HasValueInternal(this.cachedNode.NodeType);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00021EF6 File Offset: 0x000200F6
		public override string Value
		{
			get
			{
				if (!this.returnOriginalStringValues)
				{
					return this.cachedNode.RawValue;
				}
				return this.cachedNode.OriginalStringValue;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00021F17 File Offset: 0x00020117
		public override int Depth
		{
			get
			{
				return this.cachedNode.Depth;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00021F24 File Offset: 0x00020124
		public override string BaseURI
		{
			get
			{
				return this.coreReader.BaseURI;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00021F31 File Offset: 0x00020131
		public override char QuoteChar
		{
			get
			{
				return this.coreReader.QuoteChar;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00021F3E File Offset: 0x0002013E
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.coreReader.XmlSpace;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00021F4B File Offset: 0x0002014B
		public override string XmlLang
		{
			get
			{
				return this.coreReader.XmlLang;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00021F58 File Offset: 0x00020158
		public override int AttributeCount
		{
			get
			{
				return this.attributeCount;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00021F60 File Offset: 0x00020160
		public override string GetAttribute(string name)
		{
			int num;
			if (name.IndexOf(':') == -1)
			{
				num = this.GetAttributeIndexWithoutPrefix(name);
			}
			else
			{
				num = this.GetAttributeIndexWithPrefix(name);
			}
			if (num < 0)
			{
				return null;
			}
			return this.attributeEvents[num].RawValue;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00021FA0 File Offset: 0x000201A0
		public override string GetAttribute(string name, string namespaceURI)
		{
			namespaceURI = ((namespaceURI == null) ? string.Empty : this.coreReaderNameTable.Get(namespaceURI));
			name = this.coreReaderNameTable.Get(name);
			for (int i = 0; i < this.attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this.attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, name) && Ref.Equal(validatingReaderNodeData.Namespace, namespaceURI))
				{
					return validatingReaderNodeData.RawValue;
				}
			}
			return null;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00022011 File Offset: 0x00020211
		public override string GetAttribute(int i)
		{
			if (i < 0 || i >= this.attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return this.attributeEvents[i].RawValue;
		}

		// Token: 0x170001C3 RID: 451
		public override string this[int i]
		{
			get
			{
				return this.GetAttribute(i);
			}
		}

		// Token: 0x170001C4 RID: 452
		public override string this[string name]
		{
			get
			{
				return this.GetAttribute(name);
			}
		}

		// Token: 0x170001C5 RID: 453
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this.GetAttribute(name, namespaceURI);
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00022038 File Offset: 0x00020238
		public override bool MoveToAttribute(string name)
		{
			int num;
			if (name.IndexOf(':') == -1)
			{
				num = this.GetAttributeIndexWithoutPrefix(name);
			}
			else
			{
				num = this.GetAttributeIndexWithPrefix(name);
			}
			if (num >= 0)
			{
				this.currentAttrIndex = num;
				this.cachedNode = this.attributeEvents[num];
				return true;
			}
			return false;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00022080 File Offset: 0x00020280
		public override bool MoveToAttribute(string name, string ns)
		{
			ns = ((ns == null) ? string.Empty : this.coreReaderNameTable.Get(ns));
			name = this.coreReaderNameTable.Get(name);
			for (int i = 0; i < this.attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this.attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, name) && Ref.Equal(validatingReaderNodeData.Namespace, ns))
				{
					this.currentAttrIndex = i;
					this.cachedNode = this.attributeEvents[i];
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00022101 File Offset: 0x00020301
		public override void MoveToAttribute(int i)
		{
			if (i < 0 || i >= this.attributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this.currentAttrIndex = i;
			this.cachedNode = this.attributeEvents[i];
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00022130 File Offset: 0x00020330
		public override bool MoveToFirstAttribute()
		{
			if (this.attributeCount == 0)
			{
				return false;
			}
			this.currentAttrIndex = 0;
			this.cachedNode = this.attributeEvents[0];
			return true;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00022154 File Offset: 0x00020354
		public override bool MoveToNextAttribute()
		{
			if (this.currentAttrIndex + 1 < this.attributeCount)
			{
				ValidatingReaderNodeData[] array = this.attributeEvents;
				int num = this.currentAttrIndex + 1;
				this.currentAttrIndex = num;
				this.cachedNode = array[num];
				return true;
			}
			return false;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00022192 File Offset: 0x00020392
		public override bool MoveToElement()
		{
			if (this.cacheState != XsdCachingReader.CachingReaderState.Replay || this.cachedNode.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			this.currentContentIndex = 0;
			this.currentAttrIndex = -1;
			this.Read();
			return true;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000221C4 File Offset: 0x000203C4
		public override bool Read()
		{
			switch (this.cacheState)
			{
			case XsdCachingReader.CachingReaderState.Init:
				this.cacheState = XsdCachingReader.CachingReaderState.Record;
				break;
			case XsdCachingReader.CachingReaderState.Record:
				break;
			case XsdCachingReader.CachingReaderState.Replay:
				if (this.currentContentIndex >= this.contentIndex)
				{
					this.cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
					this.cacheHandler(this);
					return (this.coreReader.NodeType == XmlNodeType.Element && !this.readAhead) || this.coreReader.Read();
				}
				this.cachedNode = this.contentEvents[this.currentContentIndex];
				if (this.currentContentIndex > 0)
				{
					this.ClearAttributesInfo();
				}
				this.currentContentIndex++;
				return true;
			default:
				return false;
			}
			ValidatingReaderNodeData validatingReaderNodeData = null;
			if (this.coreReader.Read())
			{
				switch (this.coreReader.NodeType)
				{
				case XmlNodeType.Element:
					this.cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
					return false;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					validatingReaderNodeData = this.AddContent(this.coreReader.NodeType);
					validatingReaderNodeData.SetItemData(this.coreReader.Value);
					validatingReaderNodeData.SetLineInfo(this.lineInfo);
					validatingReaderNodeData.Depth = this.coreReader.Depth;
					break;
				case XmlNodeType.EndElement:
					validatingReaderNodeData = this.AddContent(this.coreReader.NodeType);
					validatingReaderNodeData.SetItemData(this.coreReader.LocalName, this.coreReader.Prefix, this.coreReader.NamespaceURI, this.coreReader.Depth);
					validatingReaderNodeData.SetLineInfo(this.lineInfo);
					break;
				}
				this.cachedNode = validatingReaderNodeData;
				return true;
			}
			this.cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
			return false;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00022384 File Offset: 0x00020584
		internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(XmlNodeType.Text);
			validatingReaderNodeData.SetItemData(textValue, originalStringValue);
			validatingReaderNodeData.SetLineInfo(lineNo, linePos);
			validatingReaderNodeData.Depth = depth;
			return validatingReaderNodeData;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000223A8 File Offset: 0x000205A8
		internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.RecordTextNode(textValue, originalStringValue, this.coreReader.Depth + 1, 0, 0);
			int num = this.contentIndex - 2;
			ValidatingReaderNodeData validatingReaderNodeData2 = this.contentEvents[num];
			this.contentEvents[num] = validatingReaderNodeData;
			this.contentEvents[this.contentIndex - 1] = validatingReaderNodeData2;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000223F8 File Offset: 0x000205F8
		internal void RecordEndElementNode()
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.AddContent(XmlNodeType.EndElement);
			validatingReaderNodeData.SetItemData(this.coreReader.LocalName, this.coreReader.Prefix, this.coreReader.NamespaceURI, this.coreReader.Depth);
			validatingReaderNodeData.SetLineInfo(this.coreReader as IXmlLineInfo);
			if (this.coreReader.IsEmptyElement)
			{
				this.readAhead = true;
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00022463 File Offset: 0x00020663
		internal string ReadOriginalContentAsString()
		{
			this.returnOriginalStringValues = true;
			string text = base.InternalReadContentAsString();
			this.returnOriginalStringValues = false;
			return text;
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00022479 File Offset: 0x00020679
		public override bool EOF
		{
			get
			{
				return this.cacheState == XsdCachingReader.CachingReaderState.ReaderClosed && this.coreReader.EOF;
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00022491 File Offset: 0x00020691
		public override void Close()
		{
			this.coreReader.Close();
			this.cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000224A5 File Offset: 0x000206A5
		public override ReadState ReadState
		{
			get
			{
				return this.coreReader.ReadState;
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000224B4 File Offset: 0x000206B4
		public override void Skip()
		{
			XmlNodeType nodeType = this.cachedNode.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Attribute)
				{
					this.Read();
					return;
				}
				this.MoveToElement();
			}
			if (this.coreReader.NodeType != XmlNodeType.EndElement && !this.readAhead)
			{
				int num = this.coreReader.Depth - 1;
				while (this.coreReader.Read() && this.coreReader.Depth > num)
				{
				}
			}
			this.coreReader.Read();
			this.cacheState = XsdCachingReader.CachingReaderState.ReaderClosed;
			this.cacheHandler(this);
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00022547 File Offset: 0x00020747
		public override XmlNameTable NameTable
		{
			get
			{
				return this.coreReaderNameTable;
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0002254F File Offset: 0x0002074F
		public override string LookupNamespace(string prefix)
		{
			return this.coreReader.LookupNamespace(prefix);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0002255D File Offset: 0x0002075D
		public override void ResolveEntity()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00022564 File Offset: 0x00020764
		public override bool ReadAttributeValue()
		{
			if (this.cachedNode.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			this.cachedNode = this.CreateDummyTextNode(this.cachedNode.RawValue, this.cachedNode.Depth + 1);
			return true;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000075BF File Offset: 0x000057BF
		bool IXmlLineInfo.HasLineInfo()
		{
			return true;
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0002259B File Offset: 0x0002079B
		int IXmlLineInfo.LineNumber
		{
			get
			{
				return this.cachedNode.LineNumber;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000225A8 File Offset: 0x000207A8
		int IXmlLineInfo.LinePosition
		{
			get
			{
				return this.cachedNode.LinePosition;
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000225B5 File Offset: 0x000207B5
		internal void SetToReplayMode()
		{
			this.cacheState = XsdCachingReader.CachingReaderState.Replay;
			this.currentContentIndex = 0;
			this.currentAttrIndex = -1;
			this.Read();
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000225D3 File Offset: 0x000207D3
		internal XmlReader GetCoreReader()
		{
			return this.coreReader;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000225DB File Offset: 0x000207DB
		internal IXmlLineInfo GetLineInfo()
		{
			return this.lineInfo;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x000225E3 File Offset: 0x000207E3
		private void ClearAttributesInfo()
		{
			this.attributeCount = 0;
			this.currentAttrIndex = -1;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000225F4 File Offset: 0x000207F4
		private ValidatingReaderNodeData AddAttribute(int attIndex)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.attributeEvents[attIndex];
			if (validatingReaderNodeData != null)
			{
				validatingReaderNodeData.Clear(XmlNodeType.Attribute);
				return validatingReaderNodeData;
			}
			if (attIndex >= this.attributeEvents.Length - 1)
			{
				ValidatingReaderNodeData[] array = new ValidatingReaderNodeData[this.attributeEvents.Length * 2];
				Array.Copy(this.attributeEvents, 0, array, 0, this.attributeEvents.Length);
				this.attributeEvents = array;
			}
			validatingReaderNodeData = this.attributeEvents[attIndex];
			if (validatingReaderNodeData == null)
			{
				validatingReaderNodeData = new ValidatingReaderNodeData(XmlNodeType.Attribute);
				this.attributeEvents[attIndex] = validatingReaderNodeData;
			}
			return validatingReaderNodeData;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00022670 File Offset: 0x00020870
		private ValidatingReaderNodeData AddContent(XmlNodeType nodeType)
		{
			ValidatingReaderNodeData validatingReaderNodeData = this.contentEvents[this.contentIndex];
			if (validatingReaderNodeData != null)
			{
				validatingReaderNodeData.Clear(nodeType);
				this.contentIndex++;
				return validatingReaderNodeData;
			}
			if (this.contentIndex >= this.contentEvents.Length - 1)
			{
				ValidatingReaderNodeData[] array = new ValidatingReaderNodeData[this.contentEvents.Length * 2];
				Array.Copy(this.contentEvents, 0, array, 0, this.contentEvents.Length);
				this.contentEvents = array;
			}
			validatingReaderNodeData = this.contentEvents[this.contentIndex];
			if (validatingReaderNodeData == null)
			{
				validatingReaderNodeData = new ValidatingReaderNodeData(nodeType);
				this.contentEvents[this.contentIndex] = validatingReaderNodeData;
			}
			this.contentIndex++;
			return validatingReaderNodeData;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0002271C File Offset: 0x0002091C
		private void RecordAttributes()
		{
			this.attributeCount = this.coreReader.AttributeCount;
			if (this.coreReader.MoveToFirstAttribute())
			{
				int num = 0;
				do
				{
					ValidatingReaderNodeData validatingReaderNodeData = this.AddAttribute(num);
					validatingReaderNodeData.SetItemData(this.coreReader.LocalName, this.coreReader.Prefix, this.coreReader.NamespaceURI, this.coreReader.Depth);
					validatingReaderNodeData.SetLineInfo(this.lineInfo);
					validatingReaderNodeData.RawValue = this.coreReader.Value;
					num++;
				}
				while (this.coreReader.MoveToNextAttribute());
				this.coreReader.MoveToElement();
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000227BC File Offset: 0x000209BC
		private int GetAttributeIndexWithoutPrefix(string name)
		{
			name = this.coreReaderNameTable.Get(name);
			if (name == null)
			{
				return -1;
			}
			for (int i = 0; i < this.attributeCount; i++)
			{
				ValidatingReaderNodeData validatingReaderNodeData = this.attributeEvents[i];
				if (Ref.Equal(validatingReaderNodeData.LocalName, name) && validatingReaderNodeData.Prefix.Length == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00022814 File Offset: 0x00020A14
		private int GetAttributeIndexWithPrefix(string name)
		{
			name = this.coreReaderNameTable.Get(name);
			if (name == null)
			{
				return -1;
			}
			for (int i = 0; i < this.attributeCount; i++)
			{
				if (Ref.Equal(this.attributeEvents[i].GetAtomizedNameWPrefix(this.coreReaderNameTable), name))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00022863 File Offset: 0x00020A63
		private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth)
		{
			if (this.textNode == null)
			{
				this.textNode = new ValidatingReaderNodeData(XmlNodeType.Text);
			}
			this.textNode.Depth = depth;
			this.textNode.RawValue = attributeValue;
			return this.textNode;
		}

		// Token: 0x0400034C RID: 844
		private XmlReader coreReader;

		// Token: 0x0400034D RID: 845
		private XmlNameTable coreReaderNameTable;

		// Token: 0x0400034E RID: 846
		private ValidatingReaderNodeData[] contentEvents;

		// Token: 0x0400034F RID: 847
		private ValidatingReaderNodeData[] attributeEvents;

		// Token: 0x04000350 RID: 848
		private ValidatingReaderNodeData cachedNode;

		// Token: 0x04000351 RID: 849
		private XsdCachingReader.CachingReaderState cacheState;

		// Token: 0x04000352 RID: 850
		private int contentIndex;

		// Token: 0x04000353 RID: 851
		private int attributeCount;

		// Token: 0x04000354 RID: 852
		private bool returnOriginalStringValues;

		// Token: 0x04000355 RID: 853
		private CachingEventHandler cacheHandler;

		// Token: 0x04000356 RID: 854
		private int currentAttrIndex;

		// Token: 0x04000357 RID: 855
		private int currentContentIndex;

		// Token: 0x04000358 RID: 856
		private bool readAhead;

		// Token: 0x04000359 RID: 857
		private IXmlLineInfo lineInfo;

		// Token: 0x0400035A RID: 858
		private ValidatingReaderNodeData textNode;

		// Token: 0x02000080 RID: 128
		private enum CachingReaderState
		{
			// Token: 0x0400035C RID: 860
			None,
			// Token: 0x0400035D RID: 861
			Init,
			// Token: 0x0400035E RID: 862
			Record,
			// Token: 0x0400035F RID: 863
			Replay,
			// Token: 0x04000360 RID: 864
			ReaderClosed,
			// Token: 0x04000361 RID: 865
			Error
		}
	}
}
