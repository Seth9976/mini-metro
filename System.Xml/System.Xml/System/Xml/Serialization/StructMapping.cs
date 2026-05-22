using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000112 RID: 274
	internal class StructMapping : TypeMapping, INameScope
	{
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x0003E20C File Offset: 0x0003C40C
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0003E214 File Offset: 0x0003C414
		internal StructMapping BaseMapping
		{
			get
			{
				return this.baseMapping;
			}
			set
			{
				this.baseMapping = value;
				if (!base.IsAnonymousType && this.baseMapping != null)
				{
					this.nextDerivedMapping = this.baseMapping.derivedMappings;
					this.baseMapping.derivedMappings = this;
				}
				if (value.isSequence && !this.isSequence)
				{
					this.isSequence = true;
					if (this.baseMapping.IsSequence)
					{
						for (StructMapping structMapping = this.derivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
						{
							structMapping.SetSequence();
						}
					}
				}
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0003E292 File Offset: 0x0003C492
		internal StructMapping DerivedMappings
		{
			get
			{
				return this.derivedMappings;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0003E29A File Offset: 0x0003C49A
		internal bool IsFullyInitialized
		{
			get
			{
				return this.baseMapping != null && this.Members != null;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0003E2AF File Offset: 0x0003C4AF
		internal NameTable LocalElements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new NameTable();
				}
				return this.elements;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0003E2CA File Offset: 0x0003C4CA
		internal NameTable LocalAttributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new NameTable();
				}
				return this.attributes;
			}
		}

		// Token: 0x1700039B RID: 923
		object INameScope.this[string name, string ns]
		{
			get
			{
				object obj = this.LocalElements[name, ns];
				if (obj != null)
				{
					return obj;
				}
				if (this.baseMapping != null)
				{
					return ((INameScope)this.baseMapping)[name, ns];
				}
				return null;
			}
			set
			{
				this.LocalElements[name, ns] = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0003E32F File Offset: 0x0003C52F
		internal StructMapping NextDerivedMapping
		{
			get
			{
				return this.nextDerivedMapping;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0003E337 File Offset: 0x0003C537
		internal bool HasSimpleContent
		{
			get
			{
				return this.hasSimpleContent;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0003E340 File Offset: 0x0003C540
		internal bool HasXmlnsMember
		{
			get
			{
				for (StructMapping structMapping = this; structMapping != null; structMapping = structMapping.BaseMapping)
				{
					if (structMapping.XmlnsMember != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0003E366 File Offset: 0x0003C566
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0003E36E File Offset: 0x0003C56E
		internal MemberMapping[] Members
		{
			get
			{
				return this.members;
			}
			set
			{
				this.members = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0003E377 File Offset: 0x0003C577
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0003E37F File Offset: 0x0003C57F
		internal MemberMapping XmlnsMember
		{
			get
			{
				return this.xmlnsMember;
			}
			set
			{
				this.xmlnsMember = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0003E388 File Offset: 0x0003C588
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0003E390 File Offset: 0x0003C590
		internal bool IsOpenModel
		{
			get
			{
				return this.openModel;
			}
			set
			{
				this.openModel = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0003E399 File Offset: 0x0003C599
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0003E3B4 File Offset: 0x0003C5B4
		internal CodeIdentifiers Scope
		{
			get
			{
				if (this.scope == null)
				{
					this.scope = new CodeIdentifiers();
				}
				return this.scope;
			}
			set
			{
				this.scope = value;
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0003E3C0 File Offset: 0x0003C5C0
		internal MemberMapping FindDeclaringMapping(MemberMapping member, out StructMapping declaringMapping, string parent)
		{
			declaringMapping = null;
			if (this.BaseMapping != null)
			{
				MemberMapping memberMapping = this.BaseMapping.FindDeclaringMapping(member, out declaringMapping, parent);
				if (memberMapping != null)
				{
					return memberMapping;
				}
			}
			if (this.members == null)
			{
				return null;
			}
			int i = 0;
			while (i < this.members.Length)
			{
				if (this.members[i].Name == member.Name)
				{
					if (this.members[i].TypeDesc != member.TypeDesc)
					{
						throw new InvalidOperationException(Res.GetString("Member {0}.{1} of type {2} hides base class member {3}.{4} of type {5}. Use XmlElementAttribute or XmlAttributeAttribute to specify a new name.", new object[]
						{
							parent,
							member.Name,
							member.TypeDesc.FullName,
							base.TypeName,
							this.members[i].Name,
							this.members[i].TypeDesc.FullName
						}));
					}
					if (!this.members[i].Match(member))
					{
						throw new InvalidOperationException(Res.GetString("Member '{0}.{1}' hides inherited member '{2}.{3}', but has different custom attributes.", new object[]
						{
							parent,
							member.Name,
							base.TypeName,
							this.members[i].Name
						}));
					}
					declaringMapping = this;
					return this.members[i];
				}
				else
				{
					i++;
				}
			}
			return null;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003E4FC File Offset: 0x0003C6FC
		internal bool Declares(MemberMapping member, string parent)
		{
			StructMapping structMapping;
			return this.FindDeclaringMapping(member, out structMapping, parent) != null;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003E518 File Offset: 0x0003C718
		internal void SetContentModel(TextAccessor text, bool hasElements)
		{
			if (this.BaseMapping == null || this.BaseMapping.TypeDesc.IsRoot)
			{
				this.hasSimpleContent = !hasElements && text != null && !text.Mapping.IsList;
			}
			else if (this.BaseMapping.HasSimpleContent)
			{
				if (text != null || hasElements)
				{
					throw new InvalidOperationException(Res.GetString("Cannot serialize object of type '{0}'. Base type '{1}' has simpleContent and can only be extended by adding XmlAttribute elements. Please consider changing XmlText member of the base class to string array.", new object[]
					{
						base.TypeDesc.FullName,
						this.BaseMapping.TypeDesc.FullName
					}));
				}
				this.hasSimpleContent = true;
			}
			else
			{
				this.hasSimpleContent = false;
			}
			if (!this.hasSimpleContent && text != null && !text.Mapping.TypeDesc.CanBeTextValue)
			{
				throw new InvalidOperationException(Res.GetString("Cannot serialize object of type '{0}'. Consider changing type of XmlText member '{0}.{1}' from {2} to string or string array.", new object[]
				{
					base.TypeDesc.FullName,
					text.Name,
					text.Mapping.TypeDesc.FullName
				}));
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0003E617 File Offset: 0x0003C817
		internal bool HasElements
		{
			get
			{
				return this.elements != null && this.elements.Values.Count > 0;
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003E638 File Offset: 0x0003C838
		internal bool HasExplicitSequence()
		{
			if (this.members != null)
			{
				for (int i = 0; i < this.members.Length; i++)
				{
					if (this.members[i].IsParticle && this.members[i].IsSequence)
					{
						return true;
					}
				}
			}
			return this.baseMapping != null && this.baseMapping.HasExplicitSequence();
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0003E698 File Offset: 0x0003C898
		internal void SetSequence()
		{
			if (base.TypeDesc.IsRoot)
			{
				return;
			}
			StructMapping structMapping = this;
			while (!structMapping.BaseMapping.IsSequence && structMapping.BaseMapping != null && !structMapping.BaseMapping.TypeDesc.IsRoot)
			{
				structMapping = structMapping.BaseMapping;
			}
			structMapping.IsSequence = true;
			for (StructMapping structMapping2 = structMapping.DerivedMappings; structMapping2 != null; structMapping2 = structMapping2.NextDerivedMapping)
			{
				structMapping2.SetSequence();
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0003E705 File Offset: 0x0003C905
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x0003E71F File Offset: 0x0003C91F
		internal bool IsSequence
		{
			get
			{
				return this.isSequence && !base.TypeDesc.IsRoot;
			}
			set
			{
				this.isSequence = value;
			}
		}

		// Token: 0x040005F0 RID: 1520
		private MemberMapping[] members;

		// Token: 0x040005F1 RID: 1521
		private StructMapping baseMapping;

		// Token: 0x040005F2 RID: 1522
		private StructMapping derivedMappings;

		// Token: 0x040005F3 RID: 1523
		private StructMapping nextDerivedMapping;

		// Token: 0x040005F4 RID: 1524
		private MemberMapping xmlnsMember;

		// Token: 0x040005F5 RID: 1525
		private bool hasSimpleContent;

		// Token: 0x040005F6 RID: 1526
		private bool openModel;

		// Token: 0x040005F7 RID: 1527
		private bool isSequence;

		// Token: 0x040005F8 RID: 1528
		private NameTable elements;

		// Token: 0x040005F9 RID: 1529
		private NameTable attributes;

		// Token: 0x040005FA RID: 1530
		private CodeIdentifiers scope;
	}
}
