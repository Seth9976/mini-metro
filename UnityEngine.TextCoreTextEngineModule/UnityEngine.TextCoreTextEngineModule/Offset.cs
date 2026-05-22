using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002E RID: 46
	internal struct Offset
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0001C664 File Offset: 0x0001A864
		public float left
		{
			get
			{
				return this.m_Left;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0001C67C File Offset: 0x0001A87C
		public float right
		{
			get
			{
				return this.m_Right;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0001C694 File Offset: 0x0001A894
		public float top
		{
			get
			{
				return this.m_Top;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		public float bottom
		{
			get
			{
				return this.m_Bottom;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0001C6C4 File Offset: 0x0001A8C4
		public static Offset zero
		{
			get
			{
				return Offset.k_ZeroOffset;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001C6DB File Offset: 0x0001A8DB
		public Offset(float left, float right, float top, float bottom)
		{
			this.m_Left = left;
			this.m_Right = right;
			this.m_Top = top;
			this.m_Bottom = bottom;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		public static bool operator ==(Offset lhs, Offset rhs)
		{
			return lhs.m_Left == rhs.m_Left && lhs.m_Right == rhs.m_Right && lhs.m_Top == rhs.m_Top && lhs.m_Bottom == rhs.m_Bottom;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001C74C File Offset: 0x0001A94C
		public static Offset operator *(Offset a, float b)
		{
			return new Offset(a.m_Left * b, a.m_Right * b, a.m_Top * b, a.m_Bottom * b);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001C784 File Offset: 0x0001A984
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001C7A8 File Offset: 0x0001A9A8
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0400020D RID: 525
		private float m_Left;

		// Token: 0x0400020E RID: 526
		private float m_Right;

		// Token: 0x0400020F RID: 527
		private float m_Top;

		// Token: 0x04000210 RID: 528
		private float m_Bottom;

		// Token: 0x04000211 RID: 529
		private static readonly Offset k_ZeroOffset = new Offset(0f, 0f, 0f, 0f);
	}
}
