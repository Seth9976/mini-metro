using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000113 RID: 275
	internal abstract class AccessorMapping : Mapping
	{
		// Token: 0x06000E20 RID: 3616 RVA: 0x0003E204 File Offset: 0x0003C404
		internal AccessorMapping()
		{
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003E728 File Offset: 0x0003C928
		protected AccessorMapping(AccessorMapping mapping)
			: base(mapping)
		{
			this.typeDesc = mapping.typeDesc;
			this.attribute = mapping.attribute;
			this.elements = mapping.elements;
			this.sortedElements = mapping.sortedElements;
			this.text = mapping.text;
			this.choiceIdentifier = mapping.choiceIdentifier;
			this.xmlns = mapping.xmlns;
			this.ignore = mapping.ignore;
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0003E79C File Offset: 0x0003C99C
		internal bool IsAttribute
		{
			get
			{
				return this.attribute != null;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0003E7A7 File Offset: 0x0003C9A7
		internal bool IsText
		{
			get
			{
				return this.text != null && (this.elements == null || this.elements.Length == 0);
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x0003E7C7 File Offset: 0x0003C9C7
		internal bool IsParticle
		{
			get
			{
				return this.elements != null && this.elements.Length != 0;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0003E7DD File Offset: 0x0003C9DD
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x0003E7E5 File Offset: 0x0003C9E5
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

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0003E7EE File Offset: 0x0003C9EE
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x0003E7F6 File Offset: 0x0003C9F6
		internal AttributeAccessor Attribute
		{
			get
			{
				return this.attribute;
			}
			set
			{
				this.attribute = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0003E7FF File Offset: 0x0003C9FF
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0003E807 File Offset: 0x0003CA07
		internal ElementAccessor[] Elements
		{
			get
			{
				return this.elements;
			}
			set
			{
				this.elements = value;
				this.sortedElements = null;
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0003E817 File Offset: 0x0003CA17
		internal static void SortMostToLeastDerived(ElementAccessor[] elements)
		{
			Array.Sort(elements, new AccessorMapping.AccessorComparer());
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0003E824 File Offset: 0x0003CA24
		internal ElementAccessor[] ElementsSortedByDerivation
		{
			get
			{
				if (this.sortedElements != null)
				{
					return this.sortedElements;
				}
				if (this.elements == null)
				{
					return null;
				}
				this.sortedElements = new ElementAccessor[this.elements.Length];
				Array.Copy(this.elements, 0, this.sortedElements, 0, this.elements.Length);
				AccessorMapping.SortMostToLeastDerived(this.sortedElements);
				return this.sortedElements;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0003E889 File Offset: 0x0003CA89
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x0003E891 File Offset: 0x0003CA91
		internal TextAccessor Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0003E89A File Offset: 0x0003CA9A
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x0003E8A2 File Offset: 0x0003CAA2
		internal ChoiceIdentifierAccessor ChoiceIdentifier
		{
			get
			{
				return this.choiceIdentifier;
			}
			set
			{
				this.choiceIdentifier = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0003E8AB File Offset: 0x0003CAAB
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0003E8B3 File Offset: 0x0003CAB3
		internal XmlnsAccessor Xmlns
		{
			get
			{
				return this.xmlns;
			}
			set
			{
				this.xmlns = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0003E8BC File Offset: 0x0003CABC
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x0003E8C4 File Offset: 0x0003CAC4
		internal bool Ignore
		{
			get
			{
				return this.ignore;
			}
			set
			{
				this.ignore = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0003E8CD File Offset: 0x0003CACD
		internal Accessor Accessor
		{
			get
			{
				if (this.xmlns != null)
				{
					return this.xmlns;
				}
				if (this.attribute != null)
				{
					return this.attribute;
				}
				if (this.elements != null && this.elements.Length != 0)
				{
					return this.elements[0];
				}
				return this.text;
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0003E910 File Offset: 0x0003CB10
		private static bool IsNeedNullableMember(ElementAccessor element)
		{
			if (element.Mapping is ArrayMapping)
			{
				ArrayMapping arrayMapping = (ArrayMapping)element.Mapping;
				return arrayMapping.Elements != null && arrayMapping.Elements.Length == 1 && AccessorMapping.IsNeedNullableMember(arrayMapping.Elements[0]);
			}
			return element.IsNullable && element.Mapping.TypeDesc.IsValueType;
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0003E973 File Offset: 0x0003CB73
		internal bool IsNeedNullable
		{
			get
			{
				return this.xmlns == null && this.attribute == null && (this.elements != null && this.elements.Length == 1) && AccessorMapping.IsNeedNullableMember(this.elements[0]);
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0003E9AC File Offset: 0x0003CBAC
		internal static bool ElementsMatch(ElementAccessor[] a, ElementAccessor[] b)
		{
			if (a == null)
			{
				return b == null;
			}
			if (b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i].Name != b[i].Name || a[i].Namespace != b[i].Namespace || a[i].Form != b[i].Form || a[i].IsNullable != b[i].IsNullable)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0003EA38 File Offset: 0x0003CC38
		internal bool Match(AccessorMapping mapping)
		{
			if (this.Elements != null && this.Elements.Length != 0)
			{
				if (!AccessorMapping.ElementsMatch(this.Elements, mapping.Elements))
				{
					return false;
				}
				if (this.Text == null)
				{
					return mapping.Text == null;
				}
			}
			if (this.Attribute != null)
			{
				return mapping.Attribute != null && (this.Attribute.Name == mapping.Attribute.Name && this.Attribute.Namespace == mapping.Attribute.Namespace) && this.Attribute.Form == mapping.Attribute.Form;
			}
			if (this.Text != null)
			{
				return mapping.Text != null;
			}
			return mapping.Accessor == null;
		}

		// Token: 0x040005FB RID: 1531
		private TypeDesc typeDesc;

		// Token: 0x040005FC RID: 1532
		private AttributeAccessor attribute;

		// Token: 0x040005FD RID: 1533
		private ElementAccessor[] elements;

		// Token: 0x040005FE RID: 1534
		private ElementAccessor[] sortedElements;

		// Token: 0x040005FF RID: 1535
		private TextAccessor text;

		// Token: 0x04000600 RID: 1536
		private ChoiceIdentifierAccessor choiceIdentifier;

		// Token: 0x04000601 RID: 1537
		private XmlnsAccessor xmlns;

		// Token: 0x04000602 RID: 1538
		private bool ignore;

		// Token: 0x02000114 RID: 276
		internal class AccessorComparer : IComparer
		{
			// Token: 0x06000E3A RID: 3642 RVA: 0x0003EB00 File Offset: 0x0003CD00
			public int Compare(object o1, object o2)
			{
				if (o1 == o2)
				{
					return 0;
				}
				Accessor accessor = (Accessor)o1;
				Accessor accessor2 = (Accessor)o2;
				int weight = accessor.Mapping.TypeDesc.Weight;
				int weight2 = accessor2.Mapping.TypeDesc.Weight;
				if (weight == weight2)
				{
					return 0;
				}
				if (weight < weight2)
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
