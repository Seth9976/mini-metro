using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002F RID: 47
	internal struct HighlightState
	{
		// Token: 0x0600012B RID: 299 RVA: 0x0001C7EB File Offset: 0x0001A9EB
		public HighlightState(Color32 color, Offset padding)
		{
			this.color = color;
			this.padding = padding;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public static bool operator ==(HighlightState lhs, HighlightState rhs)
		{
			return lhs.color.r == rhs.color.r && lhs.color.g == rhs.color.g && lhs.color.b == rhs.color.b && lhs.color.a == rhs.color.a && lhs.padding == rhs.padding;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0001C884 File Offset: 0x0001AA84
		public static bool operator !=(HighlightState lhs, HighlightState rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001C8A0 File Offset: 0x0001AAA0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001C8C4 File Offset: 0x0001AAC4
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x04000212 RID: 530
		public Color32 color;

		// Token: 0x04000213 RID: 531
		public Offset padding;
	}
}
