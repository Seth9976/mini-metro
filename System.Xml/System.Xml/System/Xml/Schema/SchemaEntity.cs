using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023A RID: 570
	internal sealed class SchemaEntity : IDtdEntityInfo
	{
		// Token: 0x06001AE2 RID: 6882 RVA: 0x00099114 File Offset: 0x00097314
		internal SchemaEntity(XmlQualifiedName qname, bool isParameter)
		{
			this.qname = qname;
			this.isParameter = isParameter;
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00099135 File Offset: 0x00097335
		string IDtdEntityInfo.Name
		{
			get
			{
				return this.Name.Name;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x00099142 File Offset: 0x00097342
		bool IDtdEntityInfo.IsExternal
		{
			get
			{
				return this.IsExternal;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0009914A File Offset: 0x0009734A
		bool IDtdEntityInfo.IsDeclaredInExternal
		{
			get
			{
				return this.DeclaredInExternal;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00099152 File Offset: 0x00097352
		bool IDtdEntityInfo.IsUnparsedEntity
		{
			get
			{
				return !this.NData.IsEmpty;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00099162 File Offset: 0x00097362
		bool IDtdEntityInfo.IsParameterEntity
		{
			get
			{
				return this.isParameter;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x0009916A File Offset: 0x0009736A
		string IDtdEntityInfo.BaseUriString
		{
			get
			{
				return this.BaseURI;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00099172 File Offset: 0x00097372
		string IDtdEntityInfo.DeclaredUriString
		{
			get
			{
				return this.DeclaredURI;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x0009917A File Offset: 0x0009737A
		string IDtdEntityInfo.SystemId
		{
			get
			{
				return this.Url;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x00099182 File Offset: 0x00097382
		string IDtdEntityInfo.PublicId
		{
			get
			{
				return this.Pubid;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x0009918A File Offset: 0x0009738A
		string IDtdEntityInfo.Text
		{
			get
			{
				return this.Text;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00099192 File Offset: 0x00097392
		int IDtdEntityInfo.LineNumber
		{
			get
			{
				return this.Line;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x0009919A File Offset: 0x0009739A
		int IDtdEntityInfo.LinePosition
		{
			get
			{
				return this.Pos;
			}
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000991A4 File Offset: 0x000973A4
		internal static bool IsPredefinedEntity(string n)
		{
			return n == "lt" || n == "gt" || n == "amp" || n == "apos" || n == "quot";
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000991F2 File Offset: 0x000973F2
		internal XmlQualifiedName Name
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x000991FA File Offset: 0x000973FA
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00099202 File Offset: 0x00097402
		internal string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
				this.isExternal = true;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00099212 File Offset: 0x00097412
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x0009921A File Offset: 0x0009741A
		internal string Pubid
		{
			get
			{
				return this.pubid;
			}
			set
			{
				this.pubid = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x00099223 File Offset: 0x00097423
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x0009922B File Offset: 0x0009742B
		internal bool IsExternal
		{
			get
			{
				return this.isExternal;
			}
			set
			{
				this.isExternal = value;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00099234 File Offset: 0x00097434
		// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x0009923C File Offset: 0x0009743C
		internal bool DeclaredInExternal
		{
			get
			{
				return this.isDeclaredInExternal;
			}
			set
			{
				this.isDeclaredInExternal = value;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00099245 File Offset: 0x00097445
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0009924D File Offset: 0x0009744D
		internal XmlQualifiedName NData
		{
			get
			{
				return this.ndata;
			}
			set
			{
				this.ndata = value;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00099256 File Offset: 0x00097456
		// (set) Token: 0x06001AFC RID: 6908 RVA: 0x0009925E File Offset: 0x0009745E
		internal string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
				this.isExternal = false;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x0009926E File Offset: 0x0009746E
		// (set) Token: 0x06001AFE RID: 6910 RVA: 0x00099276 File Offset: 0x00097476
		internal int Line
		{
			get
			{
				return this.lineNumber;
			}
			set
			{
				this.lineNumber = value;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0009927F File Offset: 0x0009747F
		// (set) Token: 0x06001B00 RID: 6912 RVA: 0x00099287 File Offset: 0x00097487
		internal int Pos
		{
			get
			{
				return this.linePosition;
			}
			set
			{
				this.linePosition = value;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x00099290 File Offset: 0x00097490
		// (set) Token: 0x06001B02 RID: 6914 RVA: 0x000992A6 File Offset: 0x000974A6
		internal string BaseURI
		{
			get
			{
				if (this.baseURI != null)
				{
					return this.baseURI;
				}
				return string.Empty;
			}
			set
			{
				this.baseURI = value;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000992AF File Offset: 0x000974AF
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x000992B7 File Offset: 0x000974B7
		internal bool ParsingInProgress
		{
			get
			{
				return this.parsingInProgress;
			}
			set
			{
				this.parsingInProgress = value;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x000992C0 File Offset: 0x000974C0
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x000992D6 File Offset: 0x000974D6
		internal string DeclaredURI
		{
			get
			{
				if (this.declaredURI != null)
				{
					return this.declaredURI;
				}
				return string.Empty;
			}
			set
			{
				this.declaredURI = value;
			}
		}

		// Token: 0x04000A86 RID: 2694
		private XmlQualifiedName qname;

		// Token: 0x04000A87 RID: 2695
		private string url;

		// Token: 0x04000A88 RID: 2696
		private string pubid;

		// Token: 0x04000A89 RID: 2697
		private string text;

		// Token: 0x04000A8A RID: 2698
		private XmlQualifiedName ndata = XmlQualifiedName.Empty;

		// Token: 0x04000A8B RID: 2699
		private int lineNumber;

		// Token: 0x04000A8C RID: 2700
		private int linePosition;

		// Token: 0x04000A8D RID: 2701
		private bool isParameter;

		// Token: 0x04000A8E RID: 2702
		private bool isExternal;

		// Token: 0x04000A8F RID: 2703
		private bool parsingInProgress;

		// Token: 0x04000A90 RID: 2704
		private bool isDeclaredInExternal;

		// Token: 0x04000A91 RID: 2705
		private string baseURI;

		// Token: 0x04000A92 RID: 2706
		private string declaredURI;
	}
}
