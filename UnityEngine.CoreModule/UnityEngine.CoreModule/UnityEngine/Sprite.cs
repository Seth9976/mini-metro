using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200015C RID: 348
	[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
	[NativeType("Runtime/Graphics/SpriteFrame.h")]
	[ExcludeFromPreset]
	[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
	[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
	public sealed class Sprite : Object
	{
		// Token: 0x0600076A RID: 1898 RVA: 0x00006B86 File Offset: 0x00004D86
		[RequiredByNativeCode]
		private Sprite()
		{
		}

		// Token: 0x0600076B RID: 1899
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetPackingRotation();

		// Token: 0x0600076C RID: 1900
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetPacked();

		// Token: 0x0600076D RID: 1901 RVA: 0x000118BC File Offset: 0x0000FABC
		internal Vector4 GetInnerUVs()
		{
			Vector4 vector;
			this.GetInnerUVs_Injected(out vector);
			return vector;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000118D4 File Offset: 0x0000FAD4
		internal Vector4 GetOuterUVs()
		{
			Vector4 vector;
			this.GetOuterUVs_Injected(out vector);
			return vector;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000118EC File Offset: 0x0000FAEC
		internal Vector4 GetPadding()
		{
			Vector4 vector;
			this.GetPadding_Injected(out vector);
			return vector;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00011904 File Offset: 0x0000FB04
		[FreeFunction("SpritesBindings::CreateSprite", ThrowsException = true)]
		internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, [Unmarshalled] SecondarySpriteTexture[] secondaryTexture)
		{
			return Sprite.CreateSprite_Injected(texture, ref rect, ref pivot, pixelsPerUnit, extrude, meshType, ref border, generateFallbackPhysicsShape, secondaryTexture);
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00011928 File Offset: 0x0000FB28
		public Bounds bounds
		{
			get
			{
				Bounds bounds;
				this.get_bounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00011940 File Offset: 0x0000FB40
		public Rect rect
		{
			get
			{
				Rect rect;
				this.get_rect_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00011958 File Offset: 0x0000FB58
		public Vector4 border
		{
			get
			{
				Vector4 vector;
				this.get_border_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000774 RID: 1908
		public extern Texture2D texture
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000775 RID: 1909
		public extern float pixelsPerUnit
		{
			[NativeMethod("GetPixelsToUnits")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000776 RID: 1910
		public extern Texture2D associatedAlphaSplitTexture
		{
			[NativeMethod("GetAlphaTexture")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00011970 File Offset: 0x0000FB70
		public Vector2 pivot
		{
			[NativeMethod("GetPivotInPixels")]
			get
			{
				Vector2 vector;
				this.get_pivot_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00011988 File Offset: 0x0000FB88
		public bool packed
		{
			get
			{
				return this.GetPacked() == 1;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000119A4 File Offset: 0x0000FBA4
		public SpritePackingRotation packingRotation
		{
			get
			{
				return (SpritePackingRotation)this.GetPackingRotation();
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600077A RID: 1914
		public extern Vector2[] vertices
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600077B RID: 1915
		public extern ushort[] triangles
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600077C RID: 1916
		public extern Vector2[] uv
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000119BC File Offset: 0x0000FBBC
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, meshType, border, generateFallbackPhysicsShape, null);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x000119E0 File Offset: 0x0000FBE0
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTextures)
		{
			bool flag = texture == null;
			Sprite sprite;
			if (flag)
			{
				sprite = null;
			}
			else
			{
				bool flag2 = rect.xMax > (float)texture.width || rect.yMax > (float)texture.height;
				if (flag2)
				{
					throw new ArgumentException(string.Format("Could not create sprite ({0}, {1}, {2}, {3}) from a {4}x{5} texture.", new object[] { rect.x, rect.y, rect.width, rect.height, texture.width, texture.height }));
				}
				bool flag3 = pixelsPerUnit <= 0f;
				if (flag3)
				{
					throw new ArgumentException("pixelsPerUnit must be set to a positive non-zero value.");
				}
				bool flag4 = secondaryTextures != null;
				if (flag4)
				{
					foreach (SecondarySpriteTexture secondarySpriteTexture in secondaryTextures)
					{
						bool flag5 = secondarySpriteTexture.texture == texture;
						if (flag5)
						{
							throw new ArgumentException(string.Format("{0} is using source Texture as Secondary Texture.", secondarySpriteTexture.name));
						}
					}
				}
				sprite = Sprite.CreateSprite(texture, rect, pivot, pixelsPerUnit, extrude, meshType, border, generateFallbackPhysicsShape, secondaryTextures);
			}
			return sprite;
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00011B24 File Offset: 0x0000FD24
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, meshType, border, false);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00011B48 File Offset: 0x0000FD48
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, meshType, Vector4.zero);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00011B6C File Offset: 0x0000FD6C
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, SpriteMeshType.Tight);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00011B8C File Offset: 0x0000FD8C
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, 0U);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00011BA8 File Offset: 0x0000FDA8
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot)
		{
			return Sprite.Create(texture, rect, pivot, 100f);
		}

		// Token: 0x06000784 RID: 1924
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetInnerUVs_Injected(out Vector4 ret);

		// Token: 0x06000785 RID: 1925
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetOuterUVs_Injected(out Vector4 ret);

		// Token: 0x06000786 RID: 1926
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetPadding_Injected(out Vector4 ret);

		// Token: 0x06000787 RID: 1927
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Sprite CreateSprite_Injected(Texture2D texture, ref Rect rect, ref Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, ref Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture);

		// Token: 0x06000788 RID: 1928
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_bounds_Injected(out Bounds ret);

		// Token: 0x06000789 RID: 1929
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_rect_Injected(out Rect ret);

		// Token: 0x0600078A RID: 1930
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_border_Injected(out Vector4 ret);

		// Token: 0x0600078B RID: 1931
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_pivot_Injected(out Vector2 ret);
	}
}
