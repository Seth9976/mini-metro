using System;

namespace System.Reflection
{
	// Token: 0x02000614 RID: 1556
	internal sealed class SignatureByRefType : SignatureHasElementType
	{
		// Token: 0x06002DDF RID: 11743 RVA: 0x000B19F2 File Offset: 0x000AFBF2
		internal SignatureByRefType(SignatureType elementType)
			: base(elementType)
		{
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected sealed override bool IsByRefImpl()
		{
			return true;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsSZArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002DE4 RID: 11748 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsVariableBoundArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000B19FB File Offset: 0x000AFBFB
		public sealed override int GetArrayRank()
		{
			throw new ArgumentException("Must be an array type.");
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06002DE6 RID: 11750 RVA: 0x000B1A07 File Offset: 0x000AFC07
		protected sealed override string Suffix
		{
			get
			{
				return "&";
			}
		}
	}
}
