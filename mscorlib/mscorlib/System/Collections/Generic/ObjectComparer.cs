using System;

namespace System.Collections.Generic
{
	// Token: 0x0200075F RID: 1887
	[Serializable]
	internal class ObjectComparer<T> : Comparer<T>
	{
		// Token: 0x06003D13 RID: 15635 RVA: 0x000E92C2 File Offset: 0x000E74C2
		public override int Compare(T x, T y)
		{
			return Comparer.Default.Compare(x, y);
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x000E92DA File Offset: 0x000E74DA
		public override bool Equals(object obj)
		{
			return obj is ObjectComparer<T>;
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
