using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x02000237 RID: 567
	internal abstract class SchemaDeclBase
	{
		// Token: 0x06001AA2 RID: 6818 RVA: 0x00098CA0 File Offset: 0x00096EA0
		protected SchemaDeclBase(XmlQualifiedName name, string prefix)
		{
			this.name = name;
			this.prefix = prefix;
			this.maxLength = -1L;
			this.minLength = -1L;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00098CD1 File Offset: 0x00096ED1
		protected SchemaDeclBase()
		{
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x00098CE4 File Offset: 0x00096EE4
		// (set) Token: 0x06001AA5 RID: 6821 RVA: 0x00098CEC File Offset: 0x00096EEC
		internal XmlQualifiedName Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x00098CF5 File Offset: 0x00096EF5
		// (set) Token: 0x06001AA7 RID: 6823 RVA: 0x00098D0B File Offset: 0x00096F0B
		internal string Prefix
		{
			get
			{
				if (this.prefix != null)
				{
					return this.prefix;
				}
				return string.Empty;
			}
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x00098D14 File Offset: 0x00096F14
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x00098D1C File Offset: 0x00096F1C
		internal bool IsDeclaredInExternal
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x00098D25 File Offset: 0x00096F25
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x00098D2D File Offset: 0x00096F2D
		internal SchemaDeclBase.Use Presence
		{
			get
			{
				return this.presence;
			}
			set
			{
				this.presence = value;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x00098D36 File Offset: 0x00096F36
		// (set) Token: 0x06001AAD RID: 6829 RVA: 0x00098D3E File Offset: 0x00096F3E
		internal long MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				this.maxLength = value;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00098D47 File Offset: 0x00096F47
		// (set) Token: 0x06001AAF RID: 6831 RVA: 0x00098D4F File Offset: 0x00096F4F
		internal long MinLength
		{
			get
			{
				return this.minLength;
			}
			set
			{
				this.minLength = value;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x00098D58 File Offset: 0x00096F58
		// (set) Token: 0x06001AB1 RID: 6833 RVA: 0x00098D60 File Offset: 0x00096F60
		internal XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
			set
			{
				this.schemaType = value;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x00098D69 File Offset: 0x00096F69
		// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x00098D71 File Offset: 0x00096F71
		internal XmlSchemaDatatype Datatype
		{
			get
			{
				return this.datatype;
			}
			set
			{
				this.datatype = value;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00098D7A File Offset: 0x00096F7A
		internal void AddValue(string value)
		{
			if (this.values == null)
			{
				this.values = new List<string>();
			}
			this.values.Add(value);
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x00098D9B File Offset: 0x00096F9B
		// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x00098DA3 File Offset: 0x00096FA3
		internal List<string> Values
		{
			get
			{
				return this.values;
			}
			set
			{
				this.values = value;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00098DAC File Offset: 0x00096FAC
		// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x00098DC2 File Offset: 0x00096FC2
		internal string DefaultValueRaw
		{
			get
			{
				if (this.defaultValueRaw == null)
				{
					return string.Empty;
				}
				return this.defaultValueRaw;
			}
			set
			{
				this.defaultValueRaw = value;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x00098DCB File Offset: 0x00096FCB
		// (set) Token: 0x06001ABA RID: 6842 RVA: 0x00098DD3 File Offset: 0x00096FD3
		internal object DefaultValueTyped
		{
			get
			{
				return this.defaultValueTyped;
			}
			set
			{
				this.defaultValueTyped = value;
			}
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00098DDC File Offset: 0x00096FDC
		internal bool CheckEnumeration(object pVal)
		{
			return (this.datatype.TokenizedType != XmlTokenizedType.NOTATION && this.datatype.TokenizedType != XmlTokenizedType.ENUMERATION) || this.values.Contains(pVal.ToString());
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00098E0E File Offset: 0x0009700E
		internal bool CheckValue(object pVal)
		{
			return (this.presence != SchemaDeclBase.Use.Fixed && this.presence != SchemaDeclBase.Use.RequiredFixed) || (this.defaultValueTyped != null && this.datatype.IsEqual(pVal, this.defaultValueTyped));
		}

		// Token: 0x04000A66 RID: 2662
		protected XmlQualifiedName name = XmlQualifiedName.Empty;

		// Token: 0x04000A67 RID: 2663
		protected string prefix;

		// Token: 0x04000A68 RID: 2664
		protected bool isDeclaredInExternal;

		// Token: 0x04000A69 RID: 2665
		protected SchemaDeclBase.Use presence;

		// Token: 0x04000A6A RID: 2666
		protected XmlSchemaType schemaType;

		// Token: 0x04000A6B RID: 2667
		protected XmlSchemaDatatype datatype;

		// Token: 0x04000A6C RID: 2668
		protected string defaultValueRaw;

		// Token: 0x04000A6D RID: 2669
		protected object defaultValueTyped;

		// Token: 0x04000A6E RID: 2670
		protected long maxLength;

		// Token: 0x04000A6F RID: 2671
		protected long minLength;

		// Token: 0x04000A70 RID: 2672
		protected List<string> values;

		// Token: 0x02000238 RID: 568
		internal enum Use
		{
			// Token: 0x04000A72 RID: 2674
			Default,
			// Token: 0x04000A73 RID: 2675
			Required,
			// Token: 0x04000A74 RID: 2676
			Implied,
			// Token: 0x04000A75 RID: 2677
			Fixed,
			// Token: 0x04000A76 RID: 2678
			RequiredFixed
		}
	}
}
