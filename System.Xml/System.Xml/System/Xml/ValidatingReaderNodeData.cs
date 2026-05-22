using System;

namespace System.Xml
{
	// Token: 0x02000035 RID: 53
	internal class ValidatingReaderNodeData
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00005B8F File Offset: 0x00003D8F
		public ValidatingReaderNodeData()
		{
			this.Clear(XmlNodeType.None);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005B9E File Offset: 0x00003D9E
		public ValidatingReaderNodeData(XmlNodeType nodeType)
		{
			this.Clear(nodeType);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00005BAD File Offset: 0x00003DAD
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00005BB5 File Offset: 0x00003DB5
		public string LocalName
		{
			get
			{
				return this.localName;
			}
			set
			{
				this.localName = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005BBE File Offset: 0x00003DBE
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00005BC6 File Offset: 0x00003DC6
		public string Namespace
		{
			get
			{
				return this.namespaceUri;
			}
			set
			{
				this.namespaceUri = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005BCF File Offset: 0x00003DCF
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00005BD7 File Offset: 0x00003DD7
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00005BE0 File Offset: 0x00003DE0
		public string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			if (this.nameWPrefix == null)
			{
				if (this.prefix.Length == 0)
				{
					this.nameWPrefix = this.localName;
				}
				else
				{
					this.nameWPrefix = nameTable.Add(this.prefix + ":" + this.localName);
				}
			}
			return this.nameWPrefix;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005C38 File Offset: 0x00003E38
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00005C40 File Offset: 0x00003E40
		public int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00005C49 File Offset: 0x00003E49
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00005C51 File Offset: 0x00003E51
		public string RawValue
		{
			get
			{
				return this.rawValue;
			}
			set
			{
				this.rawValue = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00005C5A File Offset: 0x00003E5A
		public string OriginalStringValue
		{
			get
			{
				return this.originalStringValue;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005C62 File Offset: 0x00003E62
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00005C6A File Offset: 0x00003E6A
		public XmlNodeType NodeType
		{
			get
			{
				return this.nodeType;
			}
			set
			{
				this.nodeType = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005C73 File Offset: 0x00003E73
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00005C7B File Offset: 0x00003E7B
		public AttributePSVIInfo AttInfo
		{
			get
			{
				return this.attributePSVIInfo;
			}
			set
			{
				this.attributePSVIInfo = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00005C84 File Offset: 0x00003E84
		public int LineNumber
		{
			get
			{
				return this.lineNo;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00005C8C File Offset: 0x00003E8C
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005C94 File Offset: 0x00003E94
		internal void Clear(XmlNodeType nodeType)
		{
			this.nodeType = nodeType;
			this.localName = string.Empty;
			this.prefix = string.Empty;
			this.namespaceUri = string.Empty;
			this.rawValue = string.Empty;
			if (this.attributePSVIInfo != null)
			{
				this.attributePSVIInfo.Reset();
			}
			this.nameWPrefix = null;
			this.lineNo = 0;
			this.linePos = 0;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00005CFC File Offset: 0x00003EFC
		internal void SetLineInfo(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005D0C File Offset: 0x00003F0C
		internal void SetLineInfo(IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				this.lineNo = lineInfo.LineNumber;
				this.linePos = lineInfo.LinePosition;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00005D29 File Offset: 0x00003F29
		internal void SetItemData(string localName, string prefix, string ns, int depth)
		{
			this.localName = localName;
			this.prefix = prefix;
			this.namespaceUri = ns;
			this.depth = depth;
			this.rawValue = string.Empty;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005D53 File Offset: 0x00003F53
		internal void SetItemData(string value)
		{
			this.SetItemData(value, value);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005D5D File Offset: 0x00003F5D
		internal void SetItemData(string value, string originalStringValue)
		{
			this.rawValue = value;
			this.originalStringValue = originalStringValue;
		}

		// Token: 0x04000092 RID: 146
		private string localName;

		// Token: 0x04000093 RID: 147
		private string namespaceUri;

		// Token: 0x04000094 RID: 148
		private string prefix;

		// Token: 0x04000095 RID: 149
		private string nameWPrefix;

		// Token: 0x04000096 RID: 150
		private string rawValue;

		// Token: 0x04000097 RID: 151
		private string originalStringValue;

		// Token: 0x04000098 RID: 152
		private int depth;

		// Token: 0x04000099 RID: 153
		private AttributePSVIInfo attributePSVIInfo;

		// Token: 0x0400009A RID: 154
		private XmlNodeType nodeType;

		// Token: 0x0400009B RID: 155
		private int lineNo;

		// Token: 0x0400009C RID: 156
		private int linePos;
	}
}
