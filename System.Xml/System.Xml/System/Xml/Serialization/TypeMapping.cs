using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200010C RID: 268
	internal abstract class TypeMapping : Mapping
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003DFE8 File Offset: 0x0003C1E8
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x0003DFF0 File Offset: 0x0003C1F0
		internal bool ReferencedByTopLevelElement
		{
			get
			{
				return this.referencedByTopLevelElement;
			}
			set
			{
				this.referencedByTopLevelElement = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003DFF9 File Offset: 0x0003C1F9
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0003E00B File Offset: 0x0003C20B
		internal bool ReferencedByElement
		{
			get
			{
				return this.referencedByElement || this.referencedByTopLevelElement;
			}
			set
			{
				this.referencedByElement = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x0003E014 File Offset: 0x0003C214
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x0003E01C File Offset: 0x0003C21C
		internal string Namespace
		{
			get
			{
				return this.typeNs;
			}
			set
			{
				this.typeNs = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0003E025 File Offset: 0x0003C225
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x0003E02D File Offset: 0x0003C22D
		internal string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0003E036 File Offset: 0x0003C236
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0003E03E File Offset: 0x0003C23E
		internal TypeDesc TypeDesc
		{
			get
			{
				return this.typeDesc;
			}
			set
			{
				this.typeDesc = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0003E047 File Offset: 0x0003C247
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0003E04F File Offset: 0x0003C24F
		internal bool IncludeInSchema
		{
			get
			{
				return this.includeInSchema;
			}
			set
			{
				this.includeInSchema = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00004CFD File Offset: 0x00002EFD
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual bool IsList
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0003E058 File Offset: 0x0003C258
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0003E060 File Offset: 0x0003C260
		internal bool IsReference
		{
			get
			{
				return this.reference;
			}
			set
			{
				this.reference = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003E069 File Offset: 0x0003C269
		internal bool IsAnonymousType
		{
			get
			{
				return this.typeName == null || this.typeName.Length == 0;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0003E083 File Offset: 0x0003C283
		internal virtual string DefaultElementName
		{
			get
			{
				if (!this.IsAnonymousType)
				{
					return this.typeName;
				}
				return XmlConvert.EncodeLocalName(this.typeDesc.Name);
			}
		}

		// Token: 0x040005DE RID: 1502
		private TypeDesc typeDesc;

		// Token: 0x040005DF RID: 1503
		private string typeNs;

		// Token: 0x040005E0 RID: 1504
		private string typeName;

		// Token: 0x040005E1 RID: 1505
		private bool referencedByElement;

		// Token: 0x040005E2 RID: 1506
		private bool referencedByTopLevelElement;

		// Token: 0x040005E3 RID: 1507
		private bool includeInSchema = true;

		// Token: 0x040005E4 RID: 1508
		private bool reference;
	}
}
