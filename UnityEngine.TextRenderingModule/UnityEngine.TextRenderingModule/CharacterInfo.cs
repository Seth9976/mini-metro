using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[UsedByNativeCode]
	public struct CharacterInfo
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000027B8 File Offset: 0x000009B8
		public int advance
		{
			get
			{
				return (int)Math.Round((double)this.width, MidpointRounding.AwayFromZero);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000027D8 File Offset: 0x000009D8
		public int glyphWidth
		{
			get
			{
				return (int)this.vert.width;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000027F8 File Offset: 0x000009F8
		public int glyphHeight
		{
			get
			{
				return (int)(-(int)this.vert.height);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002818 File Offset: 0x00000A18
		public int minY
		{
			get
			{
				return (int)(this.vert.y + this.vert.height);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002844 File Offset: 0x00000A44
		public int maxY
		{
			get
			{
				return (int)this.vert.y;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002864 File Offset: 0x00000A64
		public int minX
		{
			get
			{
				return (int)this.vert.x;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002884 File Offset: 0x00000A84
		public int maxX
		{
			get
			{
				return (int)(this.vert.x + this.vert.width);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000028B0 File Offset: 0x00000AB0
		internal Vector2 uvBottomLeftUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x, this.uv.y);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000028E0 File Offset: 0x00000AE0
		internal Vector2 uvBottomRightUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x + this.uv.width, this.uv.y);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000291C File Offset: 0x00000B1C
		internal Vector2 uvTopRightUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x + this.uv.width, this.uv.y + this.uv.height);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002964 File Offset: 0x00000B64
		internal Vector2 uvTopLeftUnFlipped
		{
			get
			{
				return new Vector2(this.uv.x, this.uv.y + this.uv.height);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000029A0 File Offset: 0x00000BA0
		public Vector2 uvBottomLeft
		{
			get
			{
				return this.uvBottomLeftUnFlipped;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000029B8 File Offset: 0x00000BB8
		public Vector2 uvBottomRight
		{
			get
			{
				return this.flipped ? this.uvTopLeftUnFlipped : this.uvBottomRightUnFlipped;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000029E0 File Offset: 0x00000BE0
		public Vector2 uvTopRight
		{
			get
			{
				return this.uvTopRightUnFlipped;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000029F8 File Offset: 0x00000BF8
		public Vector2 uvTopLeft
		{
			get
			{
				return this.flipped ? this.uvBottomRightUnFlipped : this.uvTopLeftUnFlipped;
			}
		}

		// Token: 0x04000038 RID: 56
		public int index;

		// Token: 0x04000039 RID: 57
		[Obsolete("CharacterInfo.uv is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead.")]
		public Rect uv;

		// Token: 0x0400003A RID: 58
		[Obsolete("CharacterInfo.vert is deprecated. Use minX, maxX, minY, maxY instead.")]
		public Rect vert;

		// Token: 0x0400003B RID: 59
		[Obsolete("CharacterInfo.width is deprecated. Use advance instead.")]
		[NativeName("advance")]
		public float width;

		// Token: 0x0400003C RID: 60
		public int size;

		// Token: 0x0400003D RID: 61
		public FontStyle style;

		// Token: 0x0400003E RID: 62
		[Obsolete("CharacterInfo.flipped is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead, which will be correct regardless of orientation.")]
		public bool flipped;
	}
}
