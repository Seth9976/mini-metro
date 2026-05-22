using System;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020000CD RID: 205
	public struct RenderTextureDescriptor
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00009156 File Offset: 0x00007356
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000915E File Offset: 0x0000735E
		public int width { readonly get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00009167 File Offset: 0x00007367
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000916F File Offset: 0x0000736F
		public int height { readonly get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00009178 File Offset: 0x00007378
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00009180 File Offset: 0x00007380
		public int msaaSamples { readonly get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00009189 File Offset: 0x00007389
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00009191 File Offset: 0x00007391
		public int volumeDepth { readonly get; set; }

		// Token: 0x170000CB RID: 203
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000919A File Offset: 0x0000739A
		public int mipCount
		{
			[CompilerGenerated]
			set
			{
				this.<mipCount>k__BackingField = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000091A4 File Offset: 0x000073A4
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000091BC File Offset: 0x000073BC
		public GraphicsFormat graphicsFormat
		{
			get
			{
				return this._graphicsFormat;
			}
			set
			{
				this._graphicsFormat = value;
				this.SetOrClearRenderTextureCreationFlag(GraphicsFormatUtility.IsSRGBFormat(value), RenderTextureCreationFlags.SRGB);
				this.depthBufferBits = this.depthBufferBits;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000091E1 File Offset: 0x000073E1
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000091E9 File Offset: 0x000073E9
		public GraphicsFormat depthStencilFormat { readonly get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000091F4 File Offset: 0x000073F4
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00009211 File Offset: 0x00007411
		public int depthBufferBits
		{
			get
			{
				return GraphicsFormatUtility.GetDepthBits(this.depthStencilFormat);
			}
			set
			{
				this.depthStencilFormat = RenderTexture.GetDepthStencilFormatLegacy(value, this.graphicsFormat);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00009227 File Offset: 0x00007427
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000922F File Offset: 0x0000742F
		public TextureDimension dimension { readonly get; set; }

		// Token: 0x170000D0 RID: 208
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00009238 File Offset: 0x00007438
		public ShadowSamplingMode shadowSamplingMode
		{
			[CompilerGenerated]
			set
			{
				this.<shadowSamplingMode>k__BackingField = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00009241 File Offset: 0x00007441
		public VRTextureUsage vrUsage
		{
			[CompilerGenerated]
			set
			{
				this.<vrUsage>k__BackingField = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0000924A File Offset: 0x0000744A
		public RenderTextureMemoryless memoryless
		{
			[CompilerGenerated]
			set
			{
				this.<memoryless>k__BackingField = value;
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00009253 File Offset: 0x00007453
		[ExcludeFromDocs]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat)
		{
			this = new RenderTextureDescriptor(width, height, colorFormat, depthStencilFormat, Texture.GenerateAllMips);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00009268 File Offset: 0x00007468
		[ExcludeFromDocs]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount)
		{
			this = default(RenderTextureDescriptor);
			this._flags = RenderTextureCreationFlags.AutoGenerateMips | RenderTextureCreationFlags.AllowVerticalFlip;
			this.width = width;
			this.height = height;
			this.volumeDepth = 1;
			this.msaaSamples = 1;
			this.graphicsFormat = colorFormat;
			this.depthStencilFormat = depthStencilFormat;
			this.mipCount = mipCount;
			this.dimension = TextureDimension.Tex2D;
			this.shadowSamplingMode = ShadowSamplingMode.None;
			this.vrUsage = VRTextureUsage.None;
			this.memoryless = RenderTextureMemoryless.None;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000092E4 File Offset: 0x000074E4
		private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag)
		{
			if (value)
			{
				this._flags |= flag;
			}
			else
			{
				this._flags &= ~flag;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0000931A File Offset: 0x0000751A
		internal bool createdFromScript
		{
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.CreatedFromScript);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00009327 File Offset: 0x00007527
		public bool useDynamicScale
		{
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.DynamicallyScalable);
			}
		}

		// Token: 0x040002B8 RID: 696
		private GraphicsFormat _graphicsFormat;

		// Token: 0x040002BE RID: 702
		private RenderTextureCreationFlags _flags;
	}
}
