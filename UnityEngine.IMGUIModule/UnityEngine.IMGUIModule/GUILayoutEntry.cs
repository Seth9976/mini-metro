using System;

namespace UnityEngine
{
	// Token: 0x0200001B RID: 27
	internal class GUILayoutEntry
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00005BC4 File Offset: 0x00003DC4
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00005BDC File Offset: 0x00003DDC
		public GUIStyle style
		{
			get
			{
				return this.m_Style;
			}
			set
			{
				this.m_Style = value;
				this.ApplyStyleSettings(value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00005BEE File Offset: 0x00003DEE
		public virtual int marginLeft
		{
			get
			{
				return this.style.margin.left;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00005C00 File Offset: 0x00003E00
		public virtual int marginRight
		{
			get
			{
				return this.style.margin.right;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00005C12 File Offset: 0x00003E12
		public virtual int marginTop
		{
			get
			{
				return this.style.margin.top;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00005C24 File Offset: 0x00003E24
		public virtual int marginBottom
		{
			get
			{
				return this.style.margin.bottom;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00005C36 File Offset: 0x00003E36
		public int marginHorizontal
		{
			get
			{
				return this.marginLeft + this.marginRight;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00005C45 File Offset: 0x00003E45
		public int marginVertical
		{
			get
			{
				return this.marginBottom + this.marginTop;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005C54 File Offset: 0x00003E54
		public GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style)
		{
			this.minWidth = _minWidth;
			this.maxWidth = _maxWidth;
			this.minHeight = _minHeight;
			this.maxHeight = _maxHeight;
			bool flag = _style == null;
			if (flag)
			{
				_style = GUIStyle.none;
			}
			this.style = _style;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public virtual void CalcWidth()
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public virtual void CalcHeight()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005CD3 File Offset: 0x00003ED3
		public virtual void SetHorizontal(float x, float width)
		{
			this.rect.x = x;
			this.rect.width = width;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005CF0 File Offset: 0x00003EF0
		public virtual void SetVertical(float y, float height)
		{
			this.rect.y = y;
			this.rect.height = height;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005D10 File Offset: 0x00003F10
		protected virtual void ApplyStyleSettings(GUIStyle style)
		{
			this.stretchWidth = ((style.fixedWidth == 0f && style.stretchWidth) ? 1 : 0);
			this.stretchHeight = ((style.fixedHeight == 0f && style.stretchHeight) ? 1 : 0);
			this.m_Style = style;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005D64 File Offset: 0x00003F64
		public virtual void ApplyOptions(GUILayoutOption[] options)
		{
			bool flag = options == null;
			if (!flag)
			{
				foreach (GUILayoutOption guilayoutOption in options)
				{
					switch (guilayoutOption.type)
					{
					case GUILayoutOption.Type.fixedWidth:
						this.minWidth = (this.maxWidth = (float)guilayoutOption.value);
						this.stretchWidth = 0;
						break;
					case GUILayoutOption.Type.fixedHeight:
						this.minHeight = (this.maxHeight = (float)guilayoutOption.value);
						this.stretchHeight = 0;
						break;
					case GUILayoutOption.Type.minWidth:
					{
						this.minWidth = (float)guilayoutOption.value;
						bool flag2 = this.maxWidth < this.minWidth;
						if (flag2)
						{
							this.maxWidth = this.minWidth;
						}
						break;
					}
					case GUILayoutOption.Type.maxWidth:
					{
						this.maxWidth = (float)guilayoutOption.value;
						bool flag3 = this.minWidth > this.maxWidth;
						if (flag3)
						{
							this.minWidth = this.maxWidth;
						}
						this.stretchWidth = 0;
						break;
					}
					case GUILayoutOption.Type.minHeight:
					{
						this.minHeight = (float)guilayoutOption.value;
						bool flag4 = this.maxHeight < this.minHeight;
						if (flag4)
						{
							this.maxHeight = this.minHeight;
						}
						break;
					}
					case GUILayoutOption.Type.maxHeight:
					{
						this.maxHeight = (float)guilayoutOption.value;
						bool flag5 = this.minHeight > this.maxHeight;
						if (flag5)
						{
							this.minHeight = this.maxHeight;
						}
						this.stretchHeight = 0;
						break;
					}
					case GUILayoutOption.Type.stretchWidth:
						this.stretchWidth = (int)guilayoutOption.value;
						break;
					case GUILayoutOption.Type.stretchHeight:
						this.stretchHeight = (int)guilayoutOption.value;
						break;
					}
				}
				bool flag6 = this.maxWidth != 0f && this.maxWidth < this.minWidth;
				if (flag6)
				{
					this.maxWidth = this.minWidth;
				}
				bool flag7 = this.maxHeight != 0f && this.maxHeight < this.minHeight;
				if (flag7)
				{
					this.maxHeight = this.minHeight;
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005F8C File Offset: 0x0000418C
		public override string ToString()
		{
			string text = "";
			for (int i = 0; i < GUILayoutEntry.indent; i++)
			{
				text += " ";
			}
			return string.Concat(new string[]
			{
				text,
				UnityString.Format("{1}-{0} (x:{2}-{3}, y:{4}-{5})", new object[]
				{
					(this.style != null) ? this.style.name : "NULL",
					base.GetType(),
					this.rect.x,
					this.rect.xMax,
					this.rect.y,
					this.rect.yMax
				}),
				"   -   W: ",
				this.minWidth.ToString(),
				"-",
				this.maxWidth.ToString(),
				(this.stretchWidth != 0) ? "+" : "",
				", H: ",
				this.minHeight.ToString(),
				"-",
				this.maxHeight.ToString(),
				(this.stretchHeight != 0) ? "+" : ""
			});
		}

		// Token: 0x040000B5 RID: 181
		public float minWidth;

		// Token: 0x040000B6 RID: 182
		public float maxWidth;

		// Token: 0x040000B7 RID: 183
		public float minHeight;

		// Token: 0x040000B8 RID: 184
		public float maxHeight;

		// Token: 0x040000B9 RID: 185
		public Rect rect = new Rect(0f, 0f, 0f, 0f);

		// Token: 0x040000BA RID: 186
		public int stretchWidth;

		// Token: 0x040000BB RID: 187
		public int stretchHeight;

		// Token: 0x040000BC RID: 188
		public bool consideredForMargin = true;

		// Token: 0x040000BD RID: 189
		private GUIStyle m_Style = GUIStyle.none;

		// Token: 0x040000BE RID: 190
		internal static Rect kDummyRect = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x040000BF RID: 191
		protected static int indent = 0;
	}
}
