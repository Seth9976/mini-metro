using System;

namespace System.Xml.Schema
{
	// Token: 0x02000231 RID: 561
	internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
	{
		// Token: 0x06001A15 RID: 6677 RVA: 0x00091660 File Offset: 0x0008F860
		public SchemaAttDef(XmlQualifiedName name, string prefix)
			: base(name, prefix)
		{
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0009166A File Offset: 0x0008F86A
		public SchemaAttDef(XmlQualifiedName name)
			: base(name, null)
		{
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00091674 File Offset: 0x0008F874
		private SchemaAttDef()
		{
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001A18 RID: 6680 RVA: 0x0009167C File Offset: 0x0008F87C
		string IDtdAttributeInfo.Prefix
		{
			get
			{
				return this.Prefix;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x00091684 File Offset: 0x0008F884
		string IDtdAttributeInfo.LocalName
		{
			get
			{
				return this.Name.Name;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x00091691 File Offset: 0x0008F891
		int IDtdAttributeInfo.LineNumber
		{
			get
			{
				return this.LineNumber;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x00091699 File Offset: 0x0008F899
		int IDtdAttributeInfo.LinePosition
		{
			get
			{
				return this.LinePosition;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000916A1 File Offset: 0x0008F8A1
		bool IDtdAttributeInfo.IsNonCDataType
		{
			get
			{
				return this.TokenizedType > XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x000916AC File Offset: 0x0008F8AC
		bool IDtdAttributeInfo.IsDeclaredInExternal
		{
			get
			{
				return this.IsDeclaredInExternal;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x000916B4 File Offset: 0x0008F8B4
		bool IDtdAttributeInfo.IsXmlAttribute
		{
			get
			{
				return this.Reserved > SchemaAttDef.Reserve.None;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x000916BF File Offset: 0x0008F8BF
		string IDtdDefaultAttributeInfo.DefaultValueExpanded
		{
			get
			{
				return this.DefaultValueExpanded;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000916C7 File Offset: 0x0008F8C7
		object IDtdDefaultAttributeInfo.DefaultValueTyped
		{
			get
			{
				return this.DefaultValueTyped;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x000916CF File Offset: 0x0008F8CF
		int IDtdDefaultAttributeInfo.ValueLineNumber
		{
			get
			{
				return this.ValueLineNumber;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000916D7 File Offset: 0x0008F8D7
		int IDtdDefaultAttributeInfo.ValueLinePosition
		{
			get
			{
				return this.ValueLinePosition;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x000916DF File Offset: 0x0008F8DF
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x000916E7 File Offset: 0x0008F8E7
		internal int LinePosition
		{
			get
			{
				return this.linePos;
			}
			set
			{
				this.linePos = value;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x000916F0 File Offset: 0x0008F8F0
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x000916F8 File Offset: 0x0008F8F8
		internal int LineNumber
		{
			get
			{
				return this.lineNum;
			}
			set
			{
				this.lineNum = value;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x00091701 File Offset: 0x0008F901
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x00091709 File Offset: 0x0008F909
		internal int ValueLinePosition
		{
			get
			{
				return this.valueLinePos;
			}
			set
			{
				this.valueLinePos = value;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x00091712 File Offset: 0x0008F912
		// (set) Token: 0x06001A2A RID: 6698 RVA: 0x0009171A File Offset: 0x0008F91A
		internal int ValueLineNumber
		{
			get
			{
				return this.valueLineNum;
			}
			set
			{
				this.valueLineNum = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x00091723 File Offset: 0x0008F923
		// (set) Token: 0x06001A2C RID: 6700 RVA: 0x00091739 File Offset: 0x0008F939
		internal string DefaultValueExpanded
		{
			get
			{
				if (this.defExpanded == null)
				{
					return string.Empty;
				}
				return this.defExpanded;
			}
			set
			{
				this.defExpanded = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x00091742 File Offset: 0x0008F942
		// (set) Token: 0x06001A2E RID: 6702 RVA: 0x0009174F File Offset: 0x0008F94F
		internal XmlTokenizedType TokenizedType
		{
			get
			{
				return base.Datatype.TokenizedType;
			}
			set
			{
				base.Datatype = XmlSchemaDatatype.FromXmlTokenizedType(value);
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x0009175D File Offset: 0x0008F95D
		// (set) Token: 0x06001A30 RID: 6704 RVA: 0x00091765 File Offset: 0x0008F965
		internal SchemaAttDef.Reserve Reserved
		{
			get
			{
				return this.reserved;
			}
			set
			{
				this.reserved = value;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x0009176E File Offset: 0x0008F96E
		internal bool DefaultValueChecked
		{
			get
			{
				return this.defaultValueChecked;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001A32 RID: 6706 RVA: 0x00091776 File Offset: 0x0008F976
		// (set) Token: 0x06001A33 RID: 6707 RVA: 0x0009177E File Offset: 0x0008F97E
		internal XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this.schemaAttribute;
			}
			set
			{
				this.schemaAttribute = value;
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00091788 File Offset: 0x0008F988
		internal void CheckXmlSpace(IValidationEventHandling validationEventHandling)
		{
			if (this.datatype.TokenizedType == XmlTokenizedType.ENUMERATION && this.values != null && this.values.Count <= 2)
			{
				string text = this.values[0].ToString();
				if (this.values.Count == 2)
				{
					string text2 = this.values[1].ToString();
					if ((text == "default" || text2 == "default") && (text == "preserve" || text2 == "preserve"))
					{
						return;
					}
				}
				else if (text == "default" || text == "preserve")
				{
					return;
				}
			}
			validationEventHandling.SendEvent(new XmlSchemaException("Invalid xml:space syntax.", string.Empty), XmlSeverityType.Error);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x0009185B File Offset: 0x0008FA5B
		internal SchemaAttDef Clone()
		{
			return (SchemaAttDef)base.MemberwiseClone();
		}

		// Token: 0x04000A46 RID: 2630
		private string defExpanded;

		// Token: 0x04000A47 RID: 2631
		private int lineNum;

		// Token: 0x04000A48 RID: 2632
		private int linePos;

		// Token: 0x04000A49 RID: 2633
		private int valueLineNum;

		// Token: 0x04000A4A RID: 2634
		private int valueLinePos;

		// Token: 0x04000A4B RID: 2635
		private SchemaAttDef.Reserve reserved;

		// Token: 0x04000A4C RID: 2636
		private bool defaultValueChecked;

		// Token: 0x04000A4D RID: 2637
		private XmlSchemaAttribute schemaAttribute;

		// Token: 0x04000A4E RID: 2638
		public static readonly SchemaAttDef Empty = new SchemaAttDef();

		// Token: 0x02000232 RID: 562
		internal enum Reserve
		{
			// Token: 0x04000A50 RID: 2640
			None,
			// Token: 0x04000A51 RID: 2641
			XmlSpace,
			// Token: 0x04000A52 RID: 2642
			XmlLang
		}
	}
}
