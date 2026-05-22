using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000273 RID: 627
	internal struct Spacing
	{
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0003F32C File Offset: 0x0003D52C
		public float horizontal
		{
			get
			{
				return this.left + this.right;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0003F34C File Offset: 0x0003D54C
		public float vertical
		{
			get
			{
				return this.top + this.bottom;
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0003F36B File Offset: 0x0003D56B
		public Spacing(float left, float top, float right, float bottom)
		{
			this.left = left;
			this.top = top;
			this.right = right;
			this.bottom = bottom;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0003F38C File Offset: 0x0003D58C
		public static Rect operator -(Rect r, Spacing a)
		{
			r.x += a.left;
			r.y += a.top;
			r.width = Mathf.Max(0f, r.width - a.horizontal);
			r.height = Mathf.Max(0f, r.height - a.vertical);
			return r;
		}

		// Token: 0x0400085A RID: 2138
		public float left;

		// Token: 0x0400085B RID: 2139
		public float top;

		// Token: 0x0400085C RID: 2140
		public float right;

		// Token: 0x0400085D RID: 2141
		public float bottom;
	}
}
