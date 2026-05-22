using System;

namespace System.Reflection
{
	// Token: 0x02000613 RID: 1555
	internal sealed class SignatureArrayType : SignatureHasElementType
	{
		// Token: 0x06002DD7 RID: 11735 RVA: 0x000B1983 File Offset: 0x000AFB83
		internal SignatureArrayType(SignatureType elementType, int rank, bool isMultiDim)
			: base(elementType)
		{
			this._rank = rank;
			this._isMultiDim = isMultiDim;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected sealed override bool IsArrayImpl()
		{
			return true;
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06002DDB RID: 11739 RVA: 0x000B199A File Offset: 0x000AFB9A
		public sealed override bool IsSZArray
		{
			get
			{
				return !this._isMultiDim;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06002DDC RID: 11740 RVA: 0x000B19A5 File Offset: 0x000AFBA5
		public sealed override bool IsVariableBoundArray
		{
			get
			{
				return this._isMultiDim;
			}
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000B19AD File Offset: 0x000AFBAD
		public sealed override int GetArrayRank()
		{
			return this._rank;
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06002DDE RID: 11742 RVA: 0x000B19B5 File Offset: 0x000AFBB5
		protected sealed override string Suffix
		{
			get
			{
				if (!this._isMultiDim)
				{
					return "[]";
				}
				if (this._rank == 1)
				{
					return "[*]";
				}
				return "[" + new string(',', this._rank - 1) + "]";
			}
		}

		// Token: 0x0400185B RID: 6235
		private readonly int _rank;

		// Token: 0x0400185C RID: 6236
		private readonly bool _isMultiDim;
	}
}
