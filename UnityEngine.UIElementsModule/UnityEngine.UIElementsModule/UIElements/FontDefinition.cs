using System;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x02000280 RID: 640
	public struct FontDefinition : IEquatable<FontDefinition>
	{
		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0004AFC4 File Offset: 0x000491C4
		public Font font
		{
			get
			{
				return this.m_Font;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0004AFDC File Offset: 0x000491DC
		public FontAsset fontAsset
		{
			get
			{
				return this.m_FontAsset;
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0004AFF4 File Offset: 0x000491F4
		public static FontDefinition FromFont(Font f)
		{
			return new FontDefinition
			{
				m_Font = f
			};
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0004B018 File Offset: 0x00049218
		public static FontDefinition FromSDFFont(FontAsset f)
		{
			return new FontDefinition
			{
				m_FontAsset = f
			};
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0004B03C File Offset: 0x0004923C
		internal static FontDefinition FromObject(object obj)
		{
			Font font = obj as Font;
			bool flag = font != null;
			FontDefinition fontDefinition;
			if (flag)
			{
				fontDefinition = FontDefinition.FromFont(font);
			}
			else
			{
				FontAsset fontAsset = obj as FontAsset;
				bool flag2 = fontAsset != null;
				if (flag2)
				{
					fontDefinition = FontDefinition.FromSDFFont(fontAsset);
				}
				else
				{
					fontDefinition = default(FontDefinition);
				}
			}
			return fontDefinition;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0004B090 File Offset: 0x00049290
		internal bool IsEmpty()
		{
			return this.m_Font == null && this.m_FontAsset == null;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0004B0C0 File Offset: 0x000492C0
		public override string ToString()
		{
			bool flag = this.font != null;
			string text;
			if (flag)
			{
				text = string.Format("{0}", this.font);
			}
			else
			{
				text = string.Format("{0}", this.fontAsset);
			}
			return text;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0004B108 File Offset: 0x00049308
		public bool Equals(FontDefinition other)
		{
			return object.Equals(this.m_Font, other.m_Font) && object.Equals(this.m_FontAsset, other.m_FontAsset);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0004B144 File Offset: 0x00049344
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is FontDefinition)
			{
				FontDefinition fontDefinition = (FontDefinition)obj;
				flag = this.Equals(fontDefinition);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0004B170 File Offset: 0x00049370
		public override int GetHashCode()
		{
			return (((this.m_Font != null) ? this.m_Font.GetHashCode() : 0) * 397) ^ ((this.m_FontAsset != null) ? this.m_FontAsset.GetHashCode() : 0);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0004B1C4 File Offset: 0x000493C4
		public static bool operator ==(FontDefinition left, FontDefinition right)
		{
			return left.Equals(right);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0004B1E0 File Offset: 0x000493E0
		public static bool operator !=(FontDefinition left, FontDefinition right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040008B1 RID: 2225
		private Font m_Font;

		// Token: 0x040008B2 RID: 2226
		private FontAsset m_FontAsset;
	}
}
