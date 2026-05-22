using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000105 RID: 261
	internal abstract class Accessor
	{
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00002117 File Offset: 0x00000317
		internal Accessor()
		{
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0003DC30 File Offset: 0x0003BE30
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x0003DC38 File Offset: 0x0003BE38
		internal TypeMapping Mapping
		{
			get
			{
				return this.mapping;
			}
			set
			{
				this.mapping = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0003DC41 File Offset: 0x0003BE41
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0003DC49 File Offset: 0x0003BE49
		internal object Default
		{
			get
			{
				return this.defaultValue;
			}
			set
			{
				this.defaultValue = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0003DC52 File Offset: 0x0003BE52
		internal bool HasDefault
		{
			get
			{
				return this.defaultValue != null && this.defaultValue != DBNull.Value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0003DC6E File Offset: 0x0003BE6E
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0003DC84 File Offset: 0x0003BE84
		internal virtual string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0003DC8D File Offset: 0x0003BE8D
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x0003DC95 File Offset: 0x0003BE95
		internal bool Any
		{
			get
			{
				return this.any;
			}
			set
			{
				this.any = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0003DC9E File Offset: 0x0003BE9E
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x0003DCA6 File Offset: 0x0003BEA6
		internal string AnyNamespaces
		{
			get
			{
				return this.anyNs;
			}
			set
			{
				this.anyNs = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0003DCAF File Offset: 0x0003BEAF
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x0003DCB7 File Offset: 0x0003BEB7
		internal string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0003DCC0 File Offset: 0x0003BEC0
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x0003DCC8 File Offset: 0x0003BEC8
		internal XmlSchemaForm Form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0003DCD1 File Offset: 0x0003BED1
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x0003DCD9 File Offset: 0x0003BED9
		internal bool IsFixed
		{
			get
			{
				return this.isFixed;
			}
			set
			{
				this.isFixed = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0003DCE2 File Offset: 0x0003BEE2
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0003DCEA File Offset: 0x0003BEEA
		internal bool IsOptional
		{
			get
			{
				return this.isOptional;
			}
			set
			{
				this.isOptional = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0003DCF3 File Offset: 0x0003BEF3
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x0003DCFB File Offset: 0x0003BEFB
		internal bool IsTopLevelInSchema
		{
			get
			{
				return this.topLevelInSchema;
			}
			set
			{
				this.topLevelInSchema = value;
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0003DD04 File Offset: 0x0003BF04
		internal static string EscapeName(string name)
		{
			if (name == null || name.Length == 0)
			{
				return name;
			}
			return XmlConvert.EncodeLocalName(name);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0003DD1C File Offset: 0x0003BF1C
		internal static string EscapeQName(string name)
		{
			if (name == null || name.Length == 0)
			{
				return name;
			}
			int num = name.LastIndexOf(':');
			if (num < 0)
			{
				return XmlConvert.EncodeLocalName(name);
			}
			if (num == 0 || num == name.Length - 1)
			{
				throw new ArgumentException(Res.GetString("Invalid name character in '{0}'.", new object[] { name }), "name");
			}
			return new XmlQualifiedName(XmlConvert.EncodeLocalName(name.Substring(num + 1)), XmlConvert.EncodeLocalName(name.Substring(0, num))).ToString();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0003DD9C File Offset: 0x0003BF9C
		internal static string UnescapeName(string name)
		{
			return XmlConvert.DecodeName(name);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0003DDA4 File Offset: 0x0003BFA4
		internal string ToString(string defaultNs)
		{
			if (this.Any)
			{
				return ((this.Namespace == null) ? "##any" : this.Namespace) + ":" + this.Name;
			}
			if (!(this.Namespace == defaultNs))
			{
				return this.Namespace + ":" + this.Name;
			}
			return this.Name;
		}

		// Token: 0x040005CB RID: 1483
		private string name;

		// Token: 0x040005CC RID: 1484
		private object defaultValue;

		// Token: 0x040005CD RID: 1485
		private string ns;

		// Token: 0x040005CE RID: 1486
		private TypeMapping mapping;

		// Token: 0x040005CF RID: 1487
		private bool any;

		// Token: 0x040005D0 RID: 1488
		private string anyNs;

		// Token: 0x040005D1 RID: 1489
		private bool topLevelInSchema;

		// Token: 0x040005D2 RID: 1490
		private bool isFixed;

		// Token: 0x040005D3 RID: 1491
		private bool isOptional;

		// Token: 0x040005D4 RID: 1492
		private XmlSchemaForm form;
	}
}
