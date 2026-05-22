using System;

namespace System.Reflection
{
	// Token: 0x02000617 RID: 1559
	internal sealed class SignaturePointerType : SignatureHasElementType
	{
		// Token: 0x06002E12 RID: 11794 RVA: 0x000B19F2 File Offset: 0x000AFBF2
		internal SignaturePointerType(SignatureType elementType)
			: base(elementType)
		{
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected sealed override bool IsPointerImpl()
		{
			return true;
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsSZArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsVariableBoundArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000B19FB File Offset: 0x000AFBFB
		public sealed override int GetArrayRank()
		{
			throw new ArgumentException("Must be an array type.");
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x000B1BD8 File Offset: 0x000AFDD8
		protected sealed override string Suffix
		{
			get
			{
				return "*";
			}
		}
	}
}
