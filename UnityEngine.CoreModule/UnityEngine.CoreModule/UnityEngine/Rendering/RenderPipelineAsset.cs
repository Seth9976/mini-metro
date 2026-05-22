using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000272 RID: 626
	public abstract class RenderPipelineAsset : ScriptableObject
	{
		// Token: 0x06000902 RID: 2306 RVA: 0x0001522C File Offset: 0x0001342C
		internal RenderPipeline InternalCreatePipeline()
		{
			RenderPipeline renderPipeline = null;
			try
			{
				renderPipeline = this.CreatePipeline();
			}
			catch (Exception ex)
			{
				bool flag = !ex.Data.Contains("InvalidImport") || !(ex.Data["InvalidImport"] is int) || (int)ex.Data["InvalidImport"] != 1;
				if (flag)
				{
					Debug.LogException(ex);
				}
			}
			return renderPipeline;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual string[] renderingLayerMaskNames
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual string[] prefixedRenderingLayerMaskNames
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader autodeskInteractiveShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader autodeskInteractiveTransparentShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader autodeskInteractiveMaskedShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader terrainDetailLitShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader terrainDetailGrassShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader terrainDetailGrassBillboardShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultParticleMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultLineMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultTerrainMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultUIMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultUIOverdrawMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material defaultUIETC1SupportedMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material default2DMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Material default2DMaskMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader defaultShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader defaultSpeedTree7Shader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00013C87 File Offset: 0x00011E87
		public virtual Shader defaultSpeedTree8Shader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x000152B4 File Offset: 0x000134B4
		public virtual string renderPipelineShaderTag
		{
			get
			{
				Debug.LogWarning("The property renderPipelineShaderTag has not been overridden. At build time, any shader variants that use any RenderPipeline tag will be stripped.");
				return string.Empty;
			}
		}

		// Token: 0x06000918 RID: 2328
		protected abstract RenderPipeline CreatePipeline();

		// Token: 0x06000919 RID: 2329 RVA: 0x000152D8 File Offset: 0x000134D8
		protected virtual void OnValidate()
		{
			bool flag = RenderPipelineManager.s_CurrentPipelineAsset == this;
			if (flag)
			{
				RenderPipelineManager.CleanupRenderPipeline();
				RenderPipelineManager.PrepareRenderPipeline(this);
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00015304 File Offset: 0x00013504
		protected virtual void OnDisable()
		{
			RenderPipelineManager.CleanupRenderPipeline();
		}
	}
}
