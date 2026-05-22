using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000021 RID: 33
	public struct BackgroundSize : IEquatable<BackgroundSize>
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00003C5C File Offset: 0x00001E5C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00003C74 File Offset: 0x00001E74
		public BackgroundSizeType sizeType
		{
			get
			{
				return this.m_SizeType;
			}
			set
			{
				this.m_SizeType = value;
				this.m_X = new Length(0f);
				this.m_Y = new Length(0f);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003CA0 File Offset: 0x00001EA0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public Length x
		{
			get
			{
				return this.m_X;
			}
			set
			{
				this.m_X = value;
				this.m_SizeType = BackgroundSizeType.Length;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003CCC File Offset: 0x00001ECC
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00003CE4 File Offset: 0x00001EE4
		public Length y
		{
			get
			{
				return this.m_Y;
			}
			set
			{
				this.m_Y = value;
				this.m_SizeType = BackgroundSizeType.Length;
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003CF5 File Offset: 0x00001EF5
		public BackgroundSize(Length sizeX, Length sizeY)
		{
			this.m_SizeType = BackgroundSizeType.Length;
			this.m_X = sizeX;
			this.m_Y = sizeY;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003C74 File Offset: 0x00001E74
		public BackgroundSize(BackgroundSizeType sizeType)
		{
			this.m_SizeType = sizeType;
			this.m_X = new Length(0f);
			this.m_Y = new Length(0f);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003D10 File Offset: 0x00001F10
		internal static BackgroundSize Initial()
		{
			return BackgroundPropertyHelper.ConvertScaleModeToBackgroundSize(ScaleMode.StretchToFill);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003D28 File Offset: 0x00001F28
		public override bool Equals(object obj)
		{
			return obj is BackgroundSize && this.Equals((BackgroundSize)obj);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003D54 File Offset: 0x00001F54
		public bool Equals(BackgroundSize other)
		{
			return other.x == this.x && other.y == this.y && other.sizeType == this.sizeType;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003DA0 File Offset: 0x00001FA0
		public override int GetHashCode()
		{
			int num = 1500536833;
			num = num * -1521134295 + this.m_SizeType.GetHashCode();
			num = num * -1521134295 + this.m_X.GetHashCode();
			return num * -1521134295 + this.m_Y.GetHashCode();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003E08 File Offset: 0x00002008
		public static bool operator ==(BackgroundSize style1, BackgroundSize style2)
		{
			return style1.Equals(style2);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003E24 File Offset: 0x00002024
		public static bool operator !=(BackgroundSize style1, BackgroundSize style2)
		{
			return !(style1 == style2);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003E40 File Offset: 0x00002040
		public override string ToString()
		{
			return string.Format("(sizeType:{0} x:{1}, y:{2})", this.sizeType, this.x, this.y);
		}

		// Token: 0x0400006A RID: 106
		private BackgroundSizeType m_SizeType;

		// Token: 0x0400006B RID: 107
		private Length m_X;

		// Token: 0x0400006C RID: 108
		private Length m_Y;
	}
}
