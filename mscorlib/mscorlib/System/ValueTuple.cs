using System;
using System.Collections;
using System.Numerics.Hashing;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple>, IValueTupleInternal, ITuple
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x000339A9 File Offset: 0x00031BA9
		public override bool Equals(object obj)
		{
			return obj is ValueTuple;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public bool Equals(ValueTuple other)
		{
			return true;
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000339A9 File Offset: 0x00031BA9
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return other is ValueTuple;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000339B4 File Offset: 0x00031BB4
		int IComparable.CompareTo(object other)
		{
			if (other == null)
			{
				return 1;
			}
			if (!(other is ValueTuple))
			{
				throw new ArgumentException(SR.Format("Argument must be of type {0}.", base.GetType().ToString()), "other");
			}
			return 0;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public int CompareTo(ValueTuple other)
		{
			return 0;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000339B4 File Offset: 0x00031BB4
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			if (other == null)
			{
				return 1;
			}
			if (!(other is ValueTuple))
			{
				throw new ArgumentException(SR.Format("Argument must be of type {0}.", base.GetType().ToString()), "other");
			}
			return 0;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		int IValueTupleInternal.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x000339EE File Offset: 0x00031BEE
		public override string ToString()
		{
			return "()";
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x000339F5 File Offset: 0x00031BF5
		string IValueTupleInternal.ToStringEnd()
		{
			return ")";
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		int ITuple.Length
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x000339FC File Offset: 0x00031BFC
		internal static int CombineHashCodes(int h1, int h2)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(global::System.Numerics.Hashing.HashHelpers.Combine(global::System.Numerics.Hashing.HashHelpers.RandomSeed, h1), h2);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00033A0F File Offset: 0x00031C0F
		internal static int CombineHashCodes(int h1, int h2, int h3)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2), h3);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00033A1E File Offset: 0x00031C1E
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2, h3), h4);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00033A2E File Offset: 0x00031C2E
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2, h3, h4), h5);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00033A40 File Offset: 0x00031C40
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2, h3, h4, h5), h6);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00033A54 File Offset: 0x00031C54
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2, h3, h4, h5, h6), h7);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00033A6A File Offset: 0x00031C6A
		internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7, int h8)
		{
			return global::System.Numerics.Hashing.HashHelpers.Combine(ValueTuple.CombineHashCodes(h1, h2, h3, h4, h5, h6, h7), h8);
		}
	}
}
