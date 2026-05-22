using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000020 RID: 32
	public struct BackgroundRepeat : IEquatable<BackgroundRepeat>
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00003B15 File Offset: 0x00001D15
		public BackgroundRepeat(Repeat repeatX, Repeat repeatY)
		{
			this.x = repeatX;
			this.y = repeatY;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003B28 File Offset: 0x00001D28
		internal static BackgroundRepeat Initial()
		{
			return BackgroundPropertyHelper.ConvertScaleModeToBackgroundRepeat(ScaleMode.StretchToFill);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003B40 File Offset: 0x00001D40
		public override bool Equals(object obj)
		{
			return obj is BackgroundRepeat && this.Equals((BackgroundRepeat)obj);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003B6C File Offset: 0x00001D6C
		public bool Equals(BackgroundRepeat other)
		{
			return other.x == this.x && other.y == this.y;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003BA0 File Offset: 0x00001DA0
		public override int GetHashCode()
		{
			int num = 1500536833;
			num = num * -1521134295 + this.x.GetHashCode();
			return num * -1521134295 + this.y.GetHashCode();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003BF0 File Offset: 0x00001DF0
		public static bool operator ==(BackgroundRepeat style1, BackgroundRepeat style2)
		{
			return style1.Equals(style2);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003C0C File Offset: 0x00001E0C
		public static bool operator !=(BackgroundRepeat style1, BackgroundRepeat style2)
		{
			return !(style1 == style2);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003C28 File Offset: 0x00001E28
		public override string ToString()
		{
			return string.Format("(x:{0}, y:{1})", this.x, this.y);
		}

		// Token: 0x04000068 RID: 104
		public Repeat x;

		// Token: 0x04000069 RID: 105
		public Repeat y;
	}
}
