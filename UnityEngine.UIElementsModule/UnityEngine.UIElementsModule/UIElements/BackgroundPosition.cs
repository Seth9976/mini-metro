using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001E RID: 30
	public struct BackgroundPosition : IEquatable<BackgroundPosition>
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x0000383F File Offset: 0x00001A3F
		public BackgroundPosition(BackgroundPositionKeyword keyword)
		{
			this.keyword = keyword;
			this.offset = new Length(0f);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003859 File Offset: 0x00001A59
		public BackgroundPosition(BackgroundPositionKeyword keyword, Length offset)
		{
			this.keyword = keyword;
			this.offset = offset;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000386C File Offset: 0x00001A6C
		internal static BackgroundPosition Initial()
		{
			return BackgroundPropertyHelper.ConvertScaleModeToBackgroundPosition(ScaleMode.StretchToFill);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003884 File Offset: 0x00001A84
		public override bool Equals(object obj)
		{
			return obj is BackgroundPosition && this.Equals((BackgroundPosition)obj);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000038B0 File Offset: 0x00001AB0
		public bool Equals(BackgroundPosition other)
		{
			return other.offset == this.offset && other.keyword == this.keyword;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000038E8 File Offset: 0x00001AE8
		public override int GetHashCode()
		{
			int num = 1500536833;
			num = num * -1521134295 + this.keyword.GetHashCode();
			return num * -1521134295 + this.offset.GetHashCode();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003938 File Offset: 0x00001B38
		public static bool operator ==(BackgroundPosition style1, BackgroundPosition style2)
		{
			return style1.Equals(style2);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003954 File Offset: 0x00001B54
		public static bool operator !=(BackgroundPosition style1, BackgroundPosition style2)
		{
			return !(style1 == style2);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003970 File Offset: 0x00001B70
		public override string ToString()
		{
			return string.Format("(type:{0} x:{1})", this.keyword, this.offset);
		}

		// Token: 0x04000066 RID: 102
		public BackgroundPositionKeyword keyword;

		// Token: 0x04000067 RID: 103
		public Length offset;
	}
}
