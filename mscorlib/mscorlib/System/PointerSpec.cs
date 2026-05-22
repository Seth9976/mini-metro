using System;
using System.Text;

namespace System
{
	// Token: 0x020001E3 RID: 483
	internal class PointerSpec : ModifierSpec
	{
		// Token: 0x0600125B RID: 4699 RVA: 0x0004B509 File Offset: 0x00049709
		internal PointerSpec(int pointer_level)
		{
			this.pointer_level = pointer_level;
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0004B518 File Offset: 0x00049718
		public Type Resolve(Type type)
		{
			for (int i = 0; i < this.pointer_level; i++)
			{
				type = type.MakePointerType();
			}
			return type;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0004B53F File Offset: 0x0004973F
		public StringBuilder Append(StringBuilder sb)
		{
			return sb.Append('*', this.pointer_level);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0004B54F File Offset: 0x0004974F
		public override string ToString()
		{
			return this.Append(new StringBuilder()).ToString();
		}

		// Token: 0x04000988 RID: 2440
		private int pointer_level;
	}
}
