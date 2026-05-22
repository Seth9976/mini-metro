using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Emit
{
	// Token: 0x02000652 RID: 1618
	[StructLayout(0)]
	internal class ArrayType : SymbolType
	{
		// Token: 0x060031B8 RID: 12728 RVA: 0x000B992E File Offset: 0x000B7B2E
		internal ArrayType(Type elementType, int rank)
			: base(elementType)
		{
			this.rank = rank;
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x000B9940 File Offset: 0x000B7B40
		internal override Type InternalResolve()
		{
			Type type = this.m_baseType.InternalResolve();
			if (this.rank == 0)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.rank);
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000B9974 File Offset: 0x000B7B74
		internal override Type RuntimeResolve()
		{
			Type type = this.m_baseType.RuntimeResolve();
			if (this.rank == 0)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.rank);
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected override bool IsArrayImpl()
		{
			return true;
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000B99A8 File Offset: 0x000B7BA8
		public override int GetArrayRank()
		{
			if (this.rank != 0)
			{
				return this.rank;
			}
			return 1;
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x000B99BC File Offset: 0x000B7BBC
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(elementName);
			stringBuilder.Append("[");
			for (int i = 1; i < this.rank; i++)
			{
				stringBuilder.Append(",");
			}
			if (this.rank == 1)
			{
				stringBuilder.Append("*");
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001A06 RID: 6662
		private int rank;
	}
}
