using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000182 RID: 386
public class FBatchedGeoLayer : FRenderableLayerInterface
{
	// Token: 0x06001143 RID: 4419 RVA: 0x000631E4 File Offset: 0x000613E4
	public void Initialise(int instances, float quadExtent, FStage stage)
	{
		this.CreateGameObject();
		this.provider = new FBatchedGeoProvider();
		this.provider.Initialise(instances, quadExtent);
		for (int i = 0; i < this.provider.MaxInstances; i++)
		{
			this.provider.SetSlotMatrix(i, 1f, 0f, 0f, 1f, -9999f, -9999f);
		}
		this.gameObject.GetComponent<MeshFilter>().sharedMesh = this.provider.Mesh;
		this.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.renderer.material.SetFloat(FBatchedGeoLayer.fringeScaleId, Futile.displayScaleInverse);
		this.stage = stage;
		this.gameObject.transform.parent = stage.transform;
		if (this._partitionId != -1)
		{
			this.stage.renderer.AddRenderableLayer(this._partitionId, this);
		}
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x0006330C File Offset: 0x0006150C
	public void Deinitialise()
	{
		if (this.gameObject != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.gameObject);
			this.gameObject = null;
		}
		if (this.stage != null && this._partitionId != -1)
		{
			this.stage.renderer.RemoveRenderableLayer(this._partitionId, this);
		}
		if (this.provider != null)
		{
			this.provider.Deinitialise();
			this.provider = null;
		}
		this.renderer = null;
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x00063383 File Offset: 0x00061583
	public FBatchedGeoHandle AllocateBatchSlot()
	{
		return this.provider.Allocate();
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x00063390 File Offset: 0x00061590
	public void DeallocateBatchSlot(FBatchedGeoHandle handle)
	{
		if (handle == null || !handle.IsValid)
		{
			return;
		}
		handle.SetMatrix(1f, 0f, 0f, 1f, -9999f, -9999f);
		this.provider.Deallocate(handle);
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x000633D0 File Offset: 0x000615D0
	public void Update(FRenderPartition partition, int depth)
	{
		if (this.depth != depth && this.gameObject != null)
		{
			this.depth = depth;
			this.renderer.material.renderQueue = Futile.baseRenderQueueDepth + this.depth;
		}
		this.provider.UpdateInstanceParameters(this.renderer.material);
		this.UpdateVisibility();
	}

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06001148 RID: 4424 RVA: 0x00063433 File Offset: 0x00061633
	// (set) Token: 0x06001149 RID: 4425 RVA: 0x0006343B File Offset: 0x0006163B
	public int SortOrder { get; set; }

	// Token: 0x0600114A RID: 4426 RVA: 0x00063444 File Offset: 0x00061644
	public void UpdateTransform(FNode transformNode)
	{
		float num = transformNode.stage.rotation;
		float num2 = 1f;
		for (FNode fnode = transformNode; fnode != null; fnode = fnode.container)
		{
			num2 *= fnode.scale;
			num -= fnode.rotation;
		}
		Vector3 vector3FromLocalVector = transformNode.concatenatedMatrix.GetVector3FromLocalVector2(Vector2.zero, 0f);
		Vector3 vector = new Vector3(transformNode.concatenatedMatrix.GetScaleX(), transformNode.concatenatedMatrix.GetScaleY(), 1f);
		this.gameObject.transform.localPosition = vector3FromLocalVector;
		this.gameObject.transform.localEulerAngles = new Vector3(0f, 0f, num);
		this.gameObject.transform.localScale = vector;
		this.renderer.material.SetFloat(FBatchedGeoLayer.fringeScaleId, Mathf.Min(1f / num2, 2f));
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x0600114B RID: 4427 RVA: 0x00063524 File Offset: 0x00061724
	// (set) Token: 0x0600114C RID: 4428 RVA: 0x0006353C File Offset: 0x0006173C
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

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x0600114D RID: 4429 RVA: 0x000635B9 File Offset: 0x000617B9
	// (set) Token: 0x0600114E RID: 4430 RVA: 0x000635C6 File Offset: 0x000617C6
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

	// Token: 0x0600114F RID: 4431 RVA: 0x000635D4 File Offset: 0x000617D4
	private void CreateGameObject()
	{
		this.gameObject = new GameObject();
		this.gameObject.transform.parent = Futile.instance.gameObject.transform;
		this.depth = -1;
		this.gameObject.AddComponent<MeshFilter>();
		this.gameObject.SetActive(false);
		MeshRenderer meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		meshRenderer.enabled = false;
		if (FBatchedGeoLayer.shader == null)
		{
			FBatchedGeoLayer.shader = Shader.Find("BatchedGeo");
			FBatchedGeoLayer.fringeScaleId = Shader.PropertyToID("_fringeScale");
		}
		if (FBatchedGeoLayer.material == null)
		{
			FBatchedGeoLayer.material = new Material(FBatchedGeoLayer.shader);
		}
		this.renderer = meshRenderer.GetComponent<Renderer>();
		this.renderer.material = FBatchedGeoLayer.material;
		this.renderer.material.mainTexture = Resources.Load("passengers") as Texture;
		this.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x000636EC File Offset: 0x000618EC
	private void UpdateVisibility()
	{
		bool flag = this.color.a > 0 && this.provider.AllocatedInstances > 0;
		if (this.renderer.enabled == flag)
		{
			return;
		}
		this.renderer.enabled = flag;
		this.gameObject.SetActive(flag);
	}

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x06001151 RID: 4433 RVA: 0x00063740 File Offset: 0x00061940
	// (set) Token: 0x06001152 RID: 4434 RVA: 0x00063748 File Offset: 0x00061948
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
			if (this.stage != null)
			{
				if (this._partitionId != -1)
				{
					this.stage.renderer.RemoveRenderableLayer(this._partitionId, this);
				}
				this.stage.renderer.AddRenderableLayer(value, this);
			}
			this._partitionId = value;
		}
	}

	// Token: 0x040009F2 RID: 2546
	private int _partitionId = -1;

	// Token: 0x040009F3 RID: 2547
	private int depth;

	// Token: 0x040009F4 RID: 2548
	private Color32 color;

	// Token: 0x040009F5 RID: 2549
	private FStage stage;

	// Token: 0x040009F6 RID: 2550
	private GameObject gameObject;

	// Token: 0x040009F7 RID: 2551
	private Renderer renderer;

	// Token: 0x040009F8 RID: 2552
	private FBatchedGeoProvider provider;

	// Token: 0x040009F9 RID: 2553
	private bool isVisible;

	// Token: 0x040009FA RID: 2554
	private static Material material;

	// Token: 0x040009FB RID: 2555
	private static Shader shader;

	// Token: 0x040009FC RID: 2556
	private static int fringeScaleId = -1;
}
