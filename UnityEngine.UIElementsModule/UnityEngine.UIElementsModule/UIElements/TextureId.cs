using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026A RID: 618
	internal struct TextureId
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x0003E5B0 File Offset: 0x0003C7B0
		public TextureId(int index)
		{
			this.m_Index = index + 1;
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0003E5BC File Offset: 0x0003C7BC
		public int index
		{
			get
			{
				return this.m_Index - 1;
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0003E5C8 File Offset: 0x0003C7C8
		public float ConvertToGpu()
		{
			return (float)this.index;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0003E5E4 File Offset: 0x0003C7E4
		public override bool Equals(object obj)
		{
			bool flag = !(obj is TextureId);
			return !flag && (TextureId)obj == this;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0003E61C File Offset: 0x0003C81C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this.m_Index.GetHashCode();
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0003E63C File Offset: 0x0003C83C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(TextureId left, TextureId right)
		{
			return left.m_Index == right.m_Index;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0003E65C File Offset: 0x0003C85C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(TextureId left, TextureId right)
		{
			return !(left == right);
		}

		// Token: 0x0400083E RID: 2110
		private readonly int m_Index;

		// Token: 0x0400083F RID: 2111
		public static readonly TextureId invalid = new TextureId(-1);
	}
}
