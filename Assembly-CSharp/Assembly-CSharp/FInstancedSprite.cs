using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000174 RID: 372
public class FInstancedSprite : FNode
{
	// Token: 0x060010E9 RID: 4329 RVA: 0x00061B44 File Offset: 0x0005FD44
	public FInstancedSprite(FSpriteMesh sprite, int partitionId, int layer, FShader shaderOverride = null)
	{
		this.partitionId = partitionId;
		this.layer = this._layer;
		this.sprite = sprite;
		this._shader = ((shaderOverride != null) ? shaderOverride.shader : null);
		this._color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x060010EA RID: 4330 RVA: 0x00061BAB File Offset: 0x0005FDAB
	// (set) Token: 0x060010EB RID: 4331 RVA: 0x00061BB3 File Offset: 0x0005FDB3
	public FSpriteMesh SpriteMesh
	{
		get
		{
			return this.sprite;
		}
		set
		{
			if (this.sprite != value)
			{
				if (!this._isOnStage)
				{
					this.sprite = value;
					return;
				}
				this.HandleRemovedFromStage();
				this.sprite = value;
				this.HandleAddedToStage();
			}
		}
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00061BE4 File Offset: 0x0005FDE4
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		base.Redraw(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		this.spriteLayer.IsVisible = base.isVisible;
		if (base.isVisible)
		{
			if (this.updateTransform)
			{
				this.spriteLayer.UpdateTransform(this);
				this.updateTransform = false;
			}
			this.spriteLayer.Color = new Color32(this._color.r, this._color.g, this._color.b, (byte)((int)this._color.a * this._concatenatedAlpha / 255));
		}
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x00061C84 File Offset: 0x0005FE84
	public override void HandleAddedToStage()
	{
		if (!this._isOnStage)
		{
			base.HandleAddedToStage();
			this.updateTransform = true;
			if (FInstancedSprite.spriteLayers.Count > 0)
			{
				this.spriteLayer = FInstancedSprite.spriteLayers[FInstancedSprite.spriteLayers.Count - 1];
				FInstancedSprite.spriteLayers.RemoveAt(FInstancedSprite.spriteLayers.Count - 1);
			}
			else
			{
				this.spriteLayer = new FInstancedSprite.FInstancedSpriteLayer();
			}
			this.spriteLayer.Initialise(this.sprite, this._stage, this._shader);
			this.spriteLayer.Layer = this.layer;
			this._stage.renderer.AddRenderableLayer(this.partitionId, this.spriteLayer);
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x00061D40 File Offset: 0x0005FF40
	public override void HandleRemovedFromStage()
	{
		if (this._isOnStage)
		{
			base.HandleRemovedFromStage();
			this._stage.renderer.RemoveRenderableLayer(this.partitionId, this.spriteLayer);
			FInstancedSprite.spriteLayers.Add(this.spriteLayer);
			this.spriteLayer.IsVisible = false;
			this.spriteLayer = null;
		}
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x060010EF RID: 4335 RVA: 0x00061D9B File Offset: 0x0005FF9B
	public float width
	{
		get
		{
			return this.sprite.Width;
		}
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x060010F0 RID: 4336 RVA: 0x00061DA8 File Offset: 0x0005FFA8
	// (set) Token: 0x060010F1 RID: 4337 RVA: 0x00061DB0 File Offset: 0x0005FFB0
	public Color32 color
	{
		get
		{
			return this._color;
		}
		set
		{
			if (this._color.r == value.r && this._color.g == value.g && this._color.b == value.b && this._color.a == value.a)
			{
				return;
			}
			this._color = value;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00061E18 File Offset: 0x00060018
	// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00061E20 File Offset: 0x00060020
	public int layer
	{
		get
		{
			return this._layer;
		}
		set
		{
			if (this._layer == value)
			{
				return;
			}
			this._layer = value;
			if (this.spriteLayer != null)
			{
				this.spriteLayer.Layer = value;
			}
		}
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x00061E47 File Offset: 0x00060047
	protected override void HandleMatrixUpdated()
	{
		this.updateTransform = true;
	}

	// Token: 0x040009AB RID: 2475
	private int partitionId;

	// Token: 0x040009AC RID: 2476
	private int _layer;

	// Token: 0x040009AD RID: 2477
	private FSpriteMesh sprite;

	// Token: 0x040009AE RID: 2478
	private FInstancedSprite.FInstancedSpriteLayer spriteLayer;

	// Token: 0x040009AF RID: 2479
	private Color32 _color;

	// Token: 0x040009B0 RID: 2480
	private Shader _shader;

	// Token: 0x040009B1 RID: 2481
	private bool updateTransform = true;

	// Token: 0x040009B2 RID: 2482
	private static List<FInstancedSprite.FInstancedSpriteLayer> spriteLayers = new List<FInstancedSprite.FInstancedSpriteLayer>();

	// Token: 0x02000175 RID: 373
	private class FInstancedSpriteLayer : FRenderableLayerInterface
	{
		// Token: 0x060010F6 RID: 4342 RVA: 0x00061E5C File Offset: 0x0006005C
		public FInstancedSpriteLayer()
		{
			this.gameObject = new GameObject();
			this.gameObject.transform.parent = Futile.instance.gameObject.transform;
			this.meshFilter = this.gameObject.AddComponent<MeshFilter>();
			this.meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
			this.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			this.meshRenderer.receiveShadows = false;
			this.meshRenderer.enabled = false;
			if (FInstancedSprite.FInstancedSpriteLayer.shader == null)
			{
				FInstancedSprite.FInstancedSpriteLayer.shader = FShader.InstancedSprite.shader;
			}
			this.renderer = this.meshRenderer.GetComponent<Renderer>();
			this.renderer.material = new Material(FInstancedSprite.FInstancedSpriteLayer.shader);
			this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.isVisible = true;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00061F48 File Offset: 0x00060148
		public void Initialise(FSpriteMesh mesh, FStage stage, Shader shaderOverride)
		{
			this.meshFilter.sharedMesh = mesh.Mesh;
			this.renderer.material.shader = ((shaderOverride == null) ? FInstancedSprite.FInstancedSpriteLayer.shader : shaderOverride);
			this.renderer.material.mainTexture = mesh.Texture;
			this.renderer.material.color = new Color(1f, 1f, 1f, 1f);
			this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.gameObject.transform.parent = stage.transform;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00061FFB File Offset: 0x000601FB
		public void Update(FRenderPartition partition, int depth)
		{
			if (this.depth != depth)
			{
				this.depth = depth;
				if (this.gameObject != null)
				{
					this.renderer.material.renderQueue = Futile.baseRenderQueueDepth + this.depth;
				}
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x00003D18 File Offset: 0x00001F18
		public int SortOrder
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x00062037 File Offset: 0x00060237
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0006203F File Offset: 0x0006023F
		public bool IsVisible
		{
			get
			{
				return this.isVisible;
			}
			set
			{
				this.isVisible = value;
				this.UpdateVisibility();
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x00062050 File Offset: 0x00060250
		public void UpdateTransform(FNode transformNode)
		{
			float num = transformNode.stage.rotation;
			for (FNode fnode = transformNode; fnode != null; fnode = fnode.container)
			{
				num -= fnode.rotation;
			}
			Vector3 vector3FromLocalVector = transformNode.concatenatedMatrix.GetVector3FromLocalVector2(Vector2.zero, 0f);
			Vector3 vector = new Vector3(transformNode.concatenatedMatrix.GetScaleX(), transformNode.concatenatedMatrix.GetScaleY(), 1f);
			this.gameObject.transform.localPosition = vector3FromLocalVector;
			this.gameObject.transform.localEulerAngles = new Vector3(0f, 0f, num);
			this.gameObject.transform.localScale = vector;
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x000620FA File Offset: 0x000602FA
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x00062114 File Offset: 0x00060314
		public Color32 Color
		{
			get
			{
				return this.renderer.material.color;
			}
			set
			{
				if (this.color.r == value.r && this.color.g == value.g && this.color.b == value.b && this.color.a == value.a)
				{
					return;
				}
				this.renderer.material.color = value;
				this.color = value;
				this.UpdateVisibility();
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x00062191 File Offset: 0x00060391
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x0006219E File Offset: 0x0006039E
		public int Layer
		{
			get
			{
				return this.gameObject.layer;
			}
			set
			{
				this.gameObject.layer = value;
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000621AC File Offset: 0x000603AC
		private void UpdateVisibility()
		{
			bool flag = this.isVisible && this.color.a > 0;
			if (this.meshRenderer.enabled == flag)
			{
				return;
			}
			this.meshRenderer.enabled = flag;
			this.gameObject.SetActive(flag);
		}

		// Token: 0x040009B3 RID: 2483
		private int depth;

		// Token: 0x040009B4 RID: 2484
		private Color32 color;

		// Token: 0x040009B5 RID: 2485
		private GameObject gameObject;

		// Token: 0x040009B6 RID: 2486
		private MeshFilter meshFilter;

		// Token: 0x040009B7 RID: 2487
		private MeshRenderer meshRenderer;

		// Token: 0x040009B8 RID: 2488
		private Renderer renderer;

		// Token: 0x040009B9 RID: 2489
		private Mesh mesh;

		// Token: 0x040009BA RID: 2490
		private bool isVisible;

		// Token: 0x040009BB RID: 2491
		private static Shader shader;
	}
}
