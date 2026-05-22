using System;
using System.Text;

namespace System
{
	// Token: 0x020001E2 RID: 482
	internal class ArraySpec : ModifierSpec
	{
		// Token: 0x06001255 RID: 4693 RVA: 0x0004B46F File Offset: 0x0004966F
		internal ArraySpec(int dimensions, bool bound)
		{
			this.dimensions = dimensions;
			this.bound = bound;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0004B485 File Offset: 0x00049685
		public Type Resolve(Type type)
		{
			if (this.bound)
			{
				return type.MakeArrayType(1);
			}
			if (this.dimensions == 1)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.dimensions);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0004B4B3 File Offset: 0x000496B3
		public StringBuilder Append(StringBuilder sb)
		{
			if (this.bound)
			{
				return sb.Append("[*]");
			}
			return sb.Append('[').Append(',', this.dimensions - 1).Append(']');
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0004B4E7 File Offset: 0x000496E7
		public override string ToString()
		{
			return this.Append(new StringBuilder()).ToString();
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x0004B4F9 File Offset: 0x000496F9
		public int Rank
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0004B501 File Offset: 0x00049701
		public bool IsBound
		{
			get
			{
				return this.bound;
			}
		}

		// Token: 0x04000986 RID: 2438
		private int dimensions;

		// Token: 0x04000987 RID: 2439
		private bool bound;
	}
}
