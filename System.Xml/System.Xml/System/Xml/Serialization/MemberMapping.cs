using System;
using System.CodeDom.Compiler;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000116 RID: 278
	internal class MemberMapping : AccessorMapping
	{
		// Token: 0x06000E3E RID: 3646 RVA: 0x0003EBD4 File Offset: 0x0003CDD4
		internal MemberMapping()
		{
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0003EBE4 File Offset: 0x0003CDE4
		private MemberMapping(MemberMapping mapping)
			: base(mapping)
		{
			this.name = mapping.name;
			this.checkShouldPersist = mapping.checkShouldPersist;
			this.checkSpecified = mapping.checkSpecified;
			this.isReturnValue = mapping.isReturnValue;
			this.readOnly = mapping.readOnly;
			this.sequenceId = mapping.sequenceId;
			this.memberInfo = mapping.memberInfo;
			this.checkSpecifiedMemberInfo = mapping.checkSpecifiedMemberInfo;
			this.checkShouldPersistMethodInfo = mapping.checkShouldPersistMethodInfo;
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0003EC6B File Offset: 0x0003CE6B
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x0003EC73 File Offset: 0x0003CE73
		internal bool CheckShouldPersist
		{
			get
			{
				return this.checkShouldPersist;
			}
			set
			{
				this.checkShouldPersist = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0003EC7C File Offset: 0x0003CE7C
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0003EC84 File Offset: 0x0003CE84
		internal SpecifiedAccessor CheckSpecified
		{
			get
			{
				return this.checkSpecified;
			}
			set
			{
				this.checkSpecified = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0003EC8D File Offset: 0x0003CE8D
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x0003ECA3 File Offset: 0x0003CEA3
		internal string Name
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

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0003ECAC File Offset: 0x0003CEAC
		// (set) Token: 0x06000E47 RID: 3655 RVA: 0x0003ECB4 File Offset: 0x0003CEB4
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0003ECBD File Offset: 0x0003CEBD
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x0003ECC5 File Offset: 0x0003CEC5
		internal MemberInfo CheckSpecifiedMemberInfo
		{
			get
			{
				return this.checkSpecifiedMemberInfo;
			}
			set
			{
				this.checkSpecifiedMemberInfo = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0003ECCE File Offset: 0x0003CECE
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x0003ECD6 File Offset: 0x0003CED6
		internal MethodInfo CheckShouldPersistMethodInfo
		{
			get
			{
				return this.checkShouldPersistMethodInfo;
			}
			set
			{
				this.checkShouldPersistMethodInfo = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0003ECDF File Offset: 0x0003CEDF
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x0003ECE7 File Offset: 0x0003CEE7
		internal bool IsReturnValue
		{
			get
			{
				return this.isReturnValue;
			}
			set
			{
				this.isReturnValue = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0003ECF0 File Offset: 0x0003CEF0
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		internal bool ReadOnly
		{
			get
			{
				return this.readOnly;
			}
			set
			{
				this.readOnly = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x0003ED01 File Offset: 0x0003CF01
		internal bool IsSequence
		{
			get
			{
				return this.sequenceId >= 0;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0003ED0F File Offset: 0x0003CF0F
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0003ED17 File Offset: 0x0003CF17
		internal int SequenceId
		{
			get
			{
				return this.sequenceId;
			}
			set
			{
				this.sequenceId = value;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003ED20 File Offset: 0x0003CF20
		private string GetNullableType(TypeDesc td)
		{
			if (td.IsMappedType || (!td.IsValueType && (base.Elements[0].IsSoap || td.ArrayElementTypeDesc == null)))
			{
				return td.FullName;
			}
			if (td.ArrayElementTypeDesc != null)
			{
				return this.GetNullableType(td.ArrayElementTypeDesc) + "[]";
			}
			return "System.Nullable`1[" + td.FullName + "]";
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0003ED8F File Offset: 0x0003CF8F
		internal MemberMapping Clone()
		{
			return new MemberMapping(this);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0003ED97 File Offset: 0x0003CF97
		internal string GetTypeName(CodeDomProvider codeProvider)
		{
			if (base.IsNeedNullable && codeProvider.Supports(GeneratorSupport.GenericTypeReference))
			{
				return this.GetNullableType(base.TypeDesc);
			}
			return base.TypeDesc.FullName;
		}

		// Token: 0x04000603 RID: 1539
		private string name;

		// Token: 0x04000604 RID: 1540
		private bool checkShouldPersist;

		// Token: 0x04000605 RID: 1541
		private SpecifiedAccessor checkSpecified;

		// Token: 0x04000606 RID: 1542
		private bool isReturnValue;

		// Token: 0x04000607 RID: 1543
		private bool readOnly;

		// Token: 0x04000608 RID: 1544
		private int sequenceId = -1;

		// Token: 0x04000609 RID: 1545
		private MemberInfo memberInfo;

		// Token: 0x0400060A RID: 1546
		private MemberInfo checkSpecifiedMemberInfo;

		// Token: 0x0400060B RID: 1547
		private MethodInfo checkShouldPersistMethodInfo;
	}
}
