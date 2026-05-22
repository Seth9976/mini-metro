using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000136 RID: 310
	public struct Cursor : IEquatable<Cursor>
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00027EF7 File Offset: 0x000260F7
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00027EFF File Offset: 0x000260FF
		public Texture2D texture { readonly get; set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00027F08 File Offset: 0x00026108
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00027F10 File Offset: 0x00026110
		public Vector2 hotspot { readonly get; set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x00027F19 File Offset: 0x00026119
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00027F21 File Offset: 0x00026121
		internal int defaultCursorId { readonly get; set; }

		// Token: 0x06000890 RID: 2192 RVA: 0x00027F2C File Offset: 0x0002612C
		public override bool Equals(object obj)
		{
			return obj is Cursor && this.Equals((Cursor)obj);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00027F58 File Offset: 0x00026158
		public bool Equals(Cursor other)
		{
			return EqualityComparer<Texture2D>.Default.Equals(this.texture, other.texture) && this.hotspot.Equals(other.hotspot) && this.defaultCursorId == other.defaultCursorId;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00027FAC File Offset: 0x000261AC
		public override int GetHashCode()
		{
			int num = 1500536833;
			num = num * -1521134295 + EqualityComparer<Texture2D>.Default.GetHashCode(this.texture);
			num = num * -1521134295 + EqualityComparer<Vector2>.Default.GetHashCode(this.hotspot);
			return num * -1521134295 + this.defaultCursorId.GetHashCode();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00028010 File Offset: 0x00026210
		public static bool operator ==(Cursor style1, Cursor style2)
		{
			return style1.Equals(style2);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0002802C File Offset: 0x0002622C
		public override string ToString()
		{
			return string.Format("texture={0}, hotspot={1}", this.texture, this.hotspot);
		}
	}
}
