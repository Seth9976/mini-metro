using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000117 RID: 279
	internal class MembersMapping : TypeMapping
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0003EDC6 File Offset: 0x0003CFC6
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x0003EDCE File Offset: 0x0003CFCE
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0003EDD7 File Offset: 0x0003CFD7
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x0003EDDF File Offset: 0x0003CFDF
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0003EDE8 File Offset: 0x0003CFE8
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0003EDF0 File Offset: 0x0003CFF0
		internal bool HasWrapperElement
		{
			get
			{
				return this.hasWrapperElement;
			}
			set
			{
				this.hasWrapperElement = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0003EDF9 File Offset: 0x0003CFF9
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x0003EE01 File Offset: 0x0003D001
		internal bool ValidateRpcWrapperElement
		{
			get
			{
				return this.validateRpcWrapperElement;
			}
			set
			{
				this.validateRpcWrapperElement = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0003EE0A File Offset: 0x0003D00A
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x0003EE12 File Offset: 0x0003D012
		internal bool WriteAccessors
		{
			get
			{
				return this.writeAccessors;
			}
			set
			{
				this.writeAccessors = value;
			}
		}

		// Token: 0x0400060C RID: 1548
		private MemberMapping[] members;

		// Token: 0x0400060D RID: 1549
		private bool hasWrapperElement = true;

		// Token: 0x0400060E RID: 1550
		private bool validateRpcWrapperElement;

		// Token: 0x0400060F RID: 1551
		private bool writeAccessors = true;

		// Token: 0x04000610 RID: 1552
		private MemberMapping xmlnsMember;
	}
}
