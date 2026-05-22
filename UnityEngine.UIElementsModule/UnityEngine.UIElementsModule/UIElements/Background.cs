using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000277 RID: 631
	public struct Background : IEquatable<Background>
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0003F644 File Offset: 0x0003D844
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0003F65C File Offset: 0x0003D85C
		public Texture2D texture
		{
			get
			{
				return this.m_Texture;
			}
			set
			{
				bool flag = this.m_Texture == value;
				if (!flag)
				{
					this.m_Texture = value;
					this.m_Sprite = null;
					this.m_RenderTexture = null;
					this.m_VectorImage = null;
				}
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0003F698 File Offset: 0x0003D898
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0003F6B0 File Offset: 0x0003D8B0
		public Sprite sprite
		{
			get
			{
				return this.m_Sprite;
			}
			set
			{
				bool flag = this.m_Sprite == value;
				if (!flag)
				{
					this.m_Texture = null;
					this.m_Sprite = value;
					this.m_RenderTexture = null;
					this.m_VectorImage = null;
				}
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0003F6EC File Offset: 0x0003D8EC
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x0003F704 File Offset: 0x0003D904
		public RenderTexture renderTexture
		{
			get
			{
				return this.m_RenderTexture;
			}
			set
			{
				bool flag = this.m_RenderTexture == value;
				if (!flag)
				{
					this.m_Texture = null;
					this.m_Sprite = null;
					this.m_RenderTexture = value;
					this.m_VectorImage = null;
				}
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0003F740 File Offset: 0x0003D940
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0003F758 File Offset: 0x0003D958
		public VectorImage vectorImage
		{
			get
			{
				return this.m_VectorImage;
			}
			set
			{
				bool flag = this.vectorImage == value;
				if (!flag)
				{
					this.m_Texture = null;
					this.m_Sprite = null;
					this.m_RenderTexture = null;
					this.m_VectorImage = value;
				}
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0003F794 File Offset: 0x0003D994
		public static Background FromTexture2D(Texture2D t)
		{
			return new Background
			{
				texture = t
			};
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0003F7B8 File Offset: 0x0003D9B8
		public static Background FromRenderTexture(RenderTexture rt)
		{
			return new Background
			{
				renderTexture = rt
			};
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0003F7DC File Offset: 0x0003D9DC
		public static Background FromSprite(Sprite s)
		{
			return new Background
			{
				sprite = s
			};
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0003F800 File Offset: 0x0003DA00
		public static Background FromVectorImage(VectorImage vi)
		{
			return new Background
			{
				vectorImage = vi
			};
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0003F824 File Offset: 0x0003DA24
		internal static Background FromObject(object obj)
		{
			Texture2D texture2D = obj as Texture2D;
			bool flag = texture2D != null;
			Background background;
			if (flag)
			{
				background = Background.FromTexture2D(texture2D);
			}
			else
			{
				RenderTexture renderTexture = obj as RenderTexture;
				bool flag2 = renderTexture != null;
				if (flag2)
				{
					background = Background.FromRenderTexture(renderTexture);
				}
				else
				{
					Sprite sprite = obj as Sprite;
					bool flag3 = sprite != null;
					if (flag3)
					{
						background = Background.FromSprite(sprite);
					}
					else
					{
						VectorImage vectorImage = obj as VectorImage;
						bool flag4 = vectorImage != null;
						if (flag4)
						{
							background = Background.FromVectorImage(vectorImage);
						}
						else
						{
							background = default(Background);
						}
					}
				}
			}
			return background;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0003F8BC File Offset: 0x0003DABC
		public static bool operator ==(Background lhs, Background rhs)
		{
			return lhs.texture == rhs.texture && lhs.sprite == rhs.sprite && lhs.renderTexture == rhs.renderTexture && lhs.vectorImage == rhs.vectorImage;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0003F924 File Offset: 0x0003DB24
		public static bool operator !=(Background lhs, Background rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0003F940 File Offset: 0x0003DB40
		public bool Equals(Background other)
		{
			return other == this;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0003F960 File Offset: 0x0003DB60
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Background);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Background background = (Background)obj;
				flag2 = background == this;
			}
			return flag2;
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0003F99C File Offset: 0x0003DB9C
		public override int GetHashCode()
		{
			int num = 851985039;
			bool flag = this.texture != null;
			if (flag)
			{
				num = num * -1521134295 + this.texture.GetHashCode();
			}
			bool flag2 = this.sprite != null;
			if (flag2)
			{
				num = num * -1521134295 + this.sprite.GetHashCode();
			}
			bool flag3 = this.renderTexture != null;
			if (flag3)
			{
				num = num * -1521134295 + this.renderTexture.GetHashCode();
			}
			bool flag4 = this.vectorImage != null;
			if (flag4)
			{
				num = num * -1521134295 + this.vectorImage.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0003FA40 File Offset: 0x0003DC40
		public override string ToString()
		{
			bool flag = this.texture != null;
			string text;
			if (flag)
			{
				text = this.texture.ToString();
			}
			else
			{
				bool flag2 = this.sprite != null;
				if (flag2)
				{
					text = this.sprite.ToString();
				}
				else
				{
					bool flag3 = this.renderTexture != null;
					if (flag3)
					{
						text = this.renderTexture.ToString();
					}
					else
					{
						bool flag4 = this.vectorImage != null;
						if (flag4)
						{
							text = this.vectorImage.ToString();
						}
						else
						{
							text = "";
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0400086B RID: 2155
		private Texture2D m_Texture;

		// Token: 0x0400086C RID: 2156
		private Sprite m_Sprite;

		// Token: 0x0400086D RID: 2157
		private RenderTexture m_RenderTexture;

		// Token: 0x0400086E RID: 2158
		private VectorImage m_VectorImage;
	}
}
