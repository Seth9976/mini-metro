using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000192 RID: 402
public class FInstancedGeoSprite : FNode
{
	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000667C4 File Offset: 0x000649C4
	public FInstancedGeoShader ShaderType
	{
		get
		{
			return this._shaderType;
		}
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x000667CC File Offset: 0x000649CC
	public FInstancedGeoSprite(FGeo geo, int partitionId, int layer, FInstancedGeoShader shader = FInstancedGeoShader.Standard)
	{
		this._shaderType = shader;
		this._partitionId = partitionId;
		this._layer = layer;
		this.geo = geo;
		this.geo.Build();
		this._color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this._secondaryColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0006684C File Offset: 0x00064A4C
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		base.Redraw(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		this.geoLayer.IsVisible = base.isVisible;
		if (base.isVisible)
		{
			if (this.updateTransform)
			{
				this.geoLayer.UpdateTransform(this);
				this.updateTransform = false;
			}
			Color32 color = new Color32(this.color.r, this.color.g, this.color.b, (byte)((int)this.color.a * this._concatenatedAlpha / 255));
			this.geoLayer.Color = color;
			if (this._shaderType == FInstancedGeoShader.SecondaryColor)
			{
				this.geoLayer.SecondaryColor = new Color32(this.secondaryColor.r, this.secondaryColor.g, this.secondaryColor.b, (byte)((int)this.secondaryColor.a * this._concatenatedAlpha / 255));
			}
			float num = 1f;
			for (FNode fnode = this; fnode != null; fnode = fnode.container)
			{
				num *= fnode.scale;
			}
			this.geoLayer.FringeScale = 1f / num;
			this.geoLayer.UpdateMaterialProperties();
		}
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0006697C File Offset: 0x00064B7C
	public override void HandleAddedToStage()
	{
		if (!this._isOnStage)
		{
			base.HandleAddedToStage();
			this.updateTransform = true;
			List<FInstancedGeoSprite.FInstancedGeoLayer> list;
			if (FInstancedGeoSprite.geoLayers.TryGetValue(this._shaderType, out list) && list.Count > 0)
			{
				this.geoLayer = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
			}
			if (this.geoLayer == null)
			{
				this.geoLayer = new FInstancedGeoSprite.FInstancedGeoLayer(this._shaderType);
			}
			this.geoLayer.Initialise(this.geo, this._stage);
			this.geoLayer.Layer = this.layer;
			this.geoLayer.SortOrder = this.SortOrder;
			this._stage.renderer.AddRenderableLayer(this._partitionId, this.geoLayer);
		}
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00066A50 File Offset: 0x00064C50
	public override void HandleRemovedFromStage()
	{
		if (this._isOnStage)
		{
			base.HandleRemovedFromStage();
			this._stage.renderer.RemoveRenderableLayer(this._partitionId, this.geoLayer);
			this.geoLayer.Reset();
			List<FInstancedGeoSprite.FInstancedGeoLayer> list;
			if (FInstancedGeoSprite.geoLayers.TryGetValue(this._shaderType, out list))
			{
				list.Add(this.geoLayer);
			}
			else
			{
				FInstancedGeoSprite.geoLayers.Add(this._shaderType, new List<FInstancedGeoSprite.FInstancedGeoLayer> { this.geoLayer });
			}
			this.geoLayer.IsVisible = false;
			this.geoLayer = null;
		}
	}

	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00066AEC File Offset: 0x00064CEC
	// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00066AF4 File Offset: 0x00064CF4
	public FGeo Geo
	{
		get
		{
			return this.geo;
		}
		set
		{
			if (this.geoLayer != null)
			{
				this.geoLayer.Initialise(value, this._stage);
			}
			this.geo = value;
		}
	}

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x060011CA RID: 4554 RVA: 0x00066B17 File Offset: 0x00064D17
	// (set) Token: 0x060011CB RID: 4555 RVA: 0x00066B1F File Offset: 0x00064D1F
	public int SortOrder
	{
		get
		{
			return this.sortOrder;
		}
		set
		{
			this.sortOrder = value;
			if (this.geoLayer != null)
			{
				this.geoLayer.SortOrder = value;
			}
		}
	}

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x060011CC RID: 4556 RVA: 0x00066B3C File Offset: 0x00064D3C
	// (set) Token: 0x060011CD RID: 4557 RVA: 0x00066B44 File Offset: 0x00064D44
	public int partitionId
	{
		get
		{
			return this._partitionId;
		}
		set
		{
			if (this._partitionId == value)
			{
				return;
			}
			if (this.geoLayer != null)
			{
				this._stage.renderer.RemoveRenderableLayer(this._partitionId, this.geoLayer);
				this._stage.renderer.AddRenderableLayer(value, this.geoLayer);
			}
			this._partitionId = value;
		}
	}

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x060011CE RID: 4558 RVA: 0x00066B9F File Offset: 0x00064D9F
	// (set) Token: 0x060011CF RID: 4559 RVA: 0x00066BA8 File Offset: 0x00064DA8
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

	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x060011D0 RID: 4560 RVA: 0x00066C10 File Offset: 0x00064E10
	// (set) Token: 0x060011D1 RID: 4561 RVA: 0x00066C18 File Offset: 0x00064E18
	public Color32 secondaryColor
	{
		get
		{
			return this._secondaryColor;
		}
		set
		{
			if (this._secondaryColor.r == value.r && this._secondaryColor.g == value.g && this._secondaryColor.b == value.b && this._secondaryColor.a == value.a)
			{
				return;
			}
			this._secondaryColor = value;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x060011D2 RID: 4562 RVA: 0x00066C80 File Offset: 0x00064E80
	// (set) Token: 0x060011D3 RID: 4563 RVA: 0x00066C88 File Offset: 0x00064E88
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
			if (this.geoLayer != null)
			{
				this.geoLayer.Layer = value;
			}
		}
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00066CAF File Offset: 0x00064EAF
	protected override void HandleMatrixUpdated()
	{
		this.updateTransform = true;
	}

	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00066CB8 File Offset: 0x00064EB8
	public Renderer Renderer
	{
		get
		{
			if (this.geoLayer == null)
			{
				return null;
			}
			return this.geoLayer.Renderer;
		}
	}

	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x060011D6 RID: 4566 RVA: 0x00066CCF File Offset: 0x00064ECF
	public bool HasGeoLayer
	{
		get
		{
			return this.geoLayer != null;
		}
	}

	// Token: 0x04000A45 RID: 2629
	private FInstancedGeoShader _shaderType;

	// Token: 0x04000A46 RID: 2630
	private int _partitionId;

	// Token: 0x04000A47 RID: 2631
	private int _layer;

	// Token: 0x04000A48 RID: 2632
	private FGeo geo;

	// Token: 0x04000A49 RID: 2633
	private FInstancedGeoSprite.FInstancedGeoLayer geoLayer;

	// Token: 0x04000A4A RID: 2634
	private Color32 _color;

	// Token: 0x04000A4B RID: 2635
	private Color32 _secondaryColor;

	// Token: 0x04000A4C RID: 2636
	private bool updateTransform = true;

	// Token: 0x04000A4D RID: 2637
	private static Dictionary<FInstancedGeoShader, List<FInstancedGeoSprite.FInstancedGeoLayer>> geoLayers = new Dictionary<FInstancedGeoShader, List<FInstancedGeoSprite.FInstancedGeoLayer>>();

	// Token: 0x04000A4E RID: 2638
	private int sortOrder;

	// Token: 0x02000193 RID: 403
	private class FInstancedGeoLayer : FRenderableLayerInterface
	{
		// Token: 0x060011D8 RID: 4568 RVA: 0x00066CE8 File Offset: 0x00064EE8
		public FInstancedGeoLayer(FInstancedGeoShader shaderType)
		{
			this.gameObject = new GameObject();
			this.transform = this.gameObject.transform;
			this.transform.parent = Futile.instance.gameObject.transform;
			this.gameObject.SetActive(false);
			this.meshFilter = this.gameObject.AddComponent<MeshFilter>();
			this.meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
			this.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			this.meshRenderer.receiveShadows = false;
			this.meshRenderer.enabled = false;
			this.renderer = this.meshRenderer.GetComponent<Renderer>();
			if (FInstancedGeoSprite.FInstancedGeoLayer.SharedMaterials == null)
			{
				FInstancedGeoSprite.FInstancedGeoLayer.SharedMaterials = new List<Material>(3);
				string[] array = new string[] { "AlphaFringeInstanced", "AlphaFringeInstancedSecondary", "StationTimer" };
				for (int i = 0; i < array.Length; i++)
				{
					Material material = new Material(Shader.Find(array[i]));
					FInstancedGeoSprite.FInstancedGeoLayer.SharedMaterials.Add(material);
				}
			}
			this.shaderType = shaderType;
			this.renderer.material = FInstancedGeoSprite.FInstancedGeoLayer.SharedMaterials[(int)shaderType];
			if (FInstancedGeoSprite.FInstancedGeoLayer.fringeScaleId == -1)
			{
				FInstancedGeoSprite.FInstancedGeoLayer.fringeScaleId = Shader.PropertyToID("_fringeScale");
				FInstancedGeoSprite.FInstancedGeoLayer.colorId = Shader.PropertyToID("_Color");
				FInstancedGeoSprite.FInstancedGeoLayer.secondaryColorId = Shader.PropertyToID("_SecondaryColor");
			}
			this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.secondaryColor = this.Color;
			this.UpdateMaterialProperties();
			this.isVisible = true;
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00066E81 File Offset: 0x00065081
		public void Reset()
		{
			this.gameObject.SetActive(false);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00066E90 File Offset: 0x00065090
		public void Initialise(FGeo geo, FStage stage)
		{
			this.meshFilter.sharedMesh = geo.Mesh;
			this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.secondaryColor = this.color;
			this._fringeScale = 1f;
			this.UpdateMaterialProperties();
			this.transform.parent = stage.transform;
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00066EFB File Offset: 0x000650FB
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

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00066F37 File Offset: 0x00065137
		// (set) Token: 0x060011DD RID: 4573 RVA: 0x00066F3F File Offset: 0x0006513F
		public int SortOrder { get; set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x00066F48 File Offset: 0x00065148
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x00066F50 File Offset: 0x00065150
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

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x00066F5F File Offset: 0x0006515F
		public Renderer Renderer
		{
			get
			{
				return this.renderer;
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00066F68 File Offset: 0x00065168
		public void UpdateTransform(FNode transformNode)
		{
			float num = transformNode.stage.rotation;
			for (FNode fnode = transformNode; fnode != null; fnode = fnode.container)
			{
				num -= fnode.rotation;
			}
			Vector3 vector3FromLocalVector = transformNode.concatenatedMatrix.GetVector3FromLocalVector2(Vector2.zero, 0f);
			Vector3 vector = new Vector3(transformNode.concatenatedMatrix.GetScaleX(), transformNode.concatenatedMatrix.GetScaleY(), 1f);
			this.transform.localPosition = vector3FromLocalVector;
			this.transform.localEulerAngles = new Vector3(0f, 0f, num);
			this.transform.localScale = vector;
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x00067003 File Offset: 0x00065203
		// (set) Token: 0x060011E3 RID: 4579 RVA: 0x0006700B File Offset: 0x0006520B
		public float FringeScale
		{
			get
			{
				return this._fringeScale;
			}
			set
			{
				this._fringeScale = value;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x00067014 File Offset: 0x00065214
		// (set) Token: 0x060011E5 RID: 4581 RVA: 0x0006701C File Offset: 0x0006521C
		public Color32 Color
		{
			get
			{
				return this.color;
			}
			set
			{
				this.color = value;
				this.UpdateVisibility();
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x0006702B File Offset: 0x0006522B
		// (set) Token: 0x060011E7 RID: 4583 RVA: 0x00067033 File Offset: 0x00065233
		public Color32 SecondaryColor
		{
			get
			{
				return this.secondaryColor;
			}
			set
			{
				this.secondaryColor = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0006703C File Offset: 0x0006523C
		// (set) Token: 0x060011E9 RID: 4585 RVA: 0x00067049 File Offset: 0x00065249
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

		// Token: 0x060011EA RID: 4586 RVA: 0x00067058 File Offset: 0x00065258
		public void UpdateMaterialProperties()
		{
			this.renderer.material.SetColor(FInstancedGeoSprite.FInstancedGeoLayer.colorId, this.color);
			this.renderer.material.SetFloat(FInstancedGeoSprite.FInstancedGeoLayer.fringeScaleId, this._fringeScale * Futile.displayScaleInverse);
			if (this.shaderType == FInstancedGeoShader.SecondaryColor)
			{
				this.renderer.material.SetColor(FInstancedGeoSprite.FInstancedGeoLayer.secondaryColorId, this.secondaryColor);
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000670D0 File Offset: 0x000652D0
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

		// Token: 0x04000A4F RID: 2639
		private FInstancedGeoShader shaderType;

		// Token: 0x04000A50 RID: 2640
		private int depth;

		// Token: 0x04000A51 RID: 2641
		private float _fringeScale = 1f;

		// Token: 0x04000A52 RID: 2642
		private Color32 color;

		// Token: 0x04000A53 RID: 2643
		private Color32 secondaryColor;

		// Token: 0x04000A54 RID: 2644
		private GameObject gameObject;

		// Token: 0x04000A55 RID: 2645
		private Transform transform;

		// Token: 0x04000A56 RID: 2646
		private MeshFilter meshFilter;

		// Token: 0x04000A57 RID: 2647
		private MeshRenderer meshRenderer;

		// Token: 0x04000A58 RID: 2648
		private Renderer renderer;

		// Token: 0x04000A59 RID: 2649
		private Mesh mesh;

		// Token: 0x04000A5A RID: 2650
		private bool isVisible;

		// Token: 0x04000A5B RID: 2651
		private static List<Material> SharedMaterials;

		// Token: 0x04000A5C RID: 2652
		private static int colorId = -1;

		// Token: 0x04000A5D RID: 2653
		private static int fringeScaleId = -1;

		// Token: 0x04000A5E RID: 2654
		private static int secondaryColorId = -1;
	}
}
