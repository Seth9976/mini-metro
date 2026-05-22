using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000007 RID: 7
public abstract class FFacetRenderLayer : FRenderableLayerInterface
{
	// Token: 0x06000036 RID: 54 RVA: 0x00003A04 File Offset: 0x00001C04
	public FFacetRenderLayer(FRenderPartition partition, FFacetRenderContext context, bool isDynamic)
	{
		this._partition = partition;
		this._context = context;
		this._expansionAmount = this._context.facetType.expansionAmount;
		this._maxEmptyFacets = this._context.facetType.maxEmptyAmount;
		this._gameObject = new GameObject();
		this._gameObject.layer = context.layer;
		this._transform = this._gameObject.transform;
		this._transform.parent = partition.Stage.transform;
		this._transform.localPosition = Vector3.zero;
		this._transform.localRotation = Quaternion.identity;
		this._transform.localScale = new Vector3(1f, 1f, 1f);
		this._meshFilter = this._gameObject.AddComponent<MeshFilter>();
		this._meshRenderer = this._gameObject.AddComponent<MeshRenderer>();
		this._meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		this._meshRenderer.receiveShadows = false;
		this._mesh = this._meshFilter.mesh;
		this._material = new Material(this._context.shader.shader);
		this._material.mainTexture = this._context.atlas.texture;
		this._meshRenderer.GetComponent<Renderer>().material = this._material;
		this._gameObject.SetActive(false);
		if (isDynamic)
		{
			this._mesh.MarkDynamic();
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003B8B File Offset: 0x00001D8B
	public void Destroy()
	{
		global::UnityEngine.Object.Destroy(this._gameObject);
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000038 RID: 56 RVA: 0x00003B98 File Offset: 0x00001D98
	public FFacetRenderContext Context
	{
		get
		{
			return this._context;
		}
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00003BA0 File Offset: 0x00001DA0
	public void AddToWorld()
	{
		this._gameObject.SetActive(true);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00003BAE File Offset: 0x00001DAE
	public void RemoveFromWorld()
	{
		this._gameObject.SetActive(false);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00003BBC File Offset: 0x00001DBC
	public void Open()
	{
		this._nextAvailableFacetIndex = 0;
		this._maxFacetCount = 0;
		this._hasNormals = false;
		this._hasUVs = false;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00003BDA File Offset: 0x00001DDA
	public int GetNextFacetIndex(int numberOfFacetsNeeded)
	{
		int nextAvailableFacetIndex = this._nextAvailableFacetIndex;
		this._nextAvailableFacetIndex += numberOfFacetsNeeded;
		this._maxFacetCount += numberOfFacetsNeeded;
		return nextAvailableFacetIndex;
	}

	// Token: 0x0600003D RID: 61
	public abstract void AllocateFacets();

	// Token: 0x0600003E RID: 62
	public abstract void FreeFacets();

	// Token: 0x0600003F RID: 63 RVA: 0x00003BFE File Offset: 0x00001DFE
	public void Close()
	{
		this.FillUnusedFacetsWithZeroes();
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00003C06 File Offset: 0x00001E06
	public bool CanFitFacets(int facetCount)
	{
		return (this._nextAvailableFacetIndex + facetCount) * this._context.facetType.vertexCount <= 65000;
	}

	// Token: 0x06000041 RID: 65
	protected abstract void FillUnusedFacetsWithZeroes();

	// Token: 0x06000042 RID: 66 RVA: 0x00003C2C File Offset: 0x00001E2C
	public void Update(FRenderPartition partition, int depth)
	{
		if (this._depth != depth)
		{
			this._depth = depth;
			this._material.renderQueue = Futile.baseRenderQueueDepth + this._depth;
		}
		if (this._isMeshDirty)
		{
			this.UpdateMeshProperties();
		}
		this._context.shader.Update(this);
		if (this._context.transform != null)
		{
			FMatrix concatenatedMatrix = this._context.transform.concatenatedMatrix;
			Vector3 vector3FromLocalVector = concatenatedMatrix.GetVector3FromLocalVector2(Vector2.zero, 0f);
			float num = concatenatedMatrix.GetRotation() * 57.29578f;
			Vector3 vector = new Vector3(concatenatedMatrix.GetScaleX(), concatenatedMatrix.GetScaleY(), 1f);
			this._gameObject.transform.localPosition = vector3FromLocalVector;
			this._gameObject.transform.eulerAngles = new Vector3(0f, 0f, num);
			this._gameObject.transform.localScale = vector;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000043 RID: 67 RVA: 0x00003D18 File Offset: 0x00001F18
	public int SortOrder
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00003D1C File Offset: 0x00001F1C
	protected void UpdateMeshProperties()
	{
		this._isMeshDirty = false;
		if (this._didVertCountChange)
		{
			this._didVertCountChange = false;
			this._didColorsChange = false;
			this._didVertsChange = false;
			this._didUVsChange = false;
			this._mesh.Clear();
			this._mesh.vertices = this._localMesh._vertices;
			this._mesh.triangles = this._localMesh._indices;
			if (this._hasUVs)
			{
				this._mesh.uv = this._localMesh._uvs;
			}
			if (this._hasNormals)
			{
				this._mesh.normals = this._localMesh._normals;
			}
			this._mesh.bounds = new Bounds(Vector3.zero, new Vector3(1E+10f, 1E+10f, 1E+10f));
			this._mesh.colors32 = this._localMesh._colors;
		}
		else
		{
			if (this._didVertsChange)
			{
				this._didVertsChange = false;
				this._mesh.vertices = this._localMesh._vertices;
				if (this._hasNormals)
				{
					this._mesh.normals = this._localMesh._normals;
				}
			}
			if (this._didColorsChange)
			{
				this._didColorsChange = false;
				this._mesh.colors32 = this._localMesh._colors;
			}
			if (this._didUVsChange)
			{
				this._didUVsChange = false;
				if (this._hasUVs)
				{
					this._mesh.uv = this._localMesh._uvs;
				}
			}
		}
		this._mesh.UploadMeshData(false);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00003EAF File Offset: 0x000020AF
	public void HandleVertsChange()
	{
		this._didVertsChange = true;
		this._didUVsChange = true;
		this._didColorsChange = true;
		this._isMeshDirty = true;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00003ECD File Offset: 0x000020CD
	public void HandleColorsChange()
	{
		this._didColorsChange = true;
		this._isMeshDirty = true;
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000048 RID: 72 RVA: 0x00003EE6 File Offset: 0x000020E6
	// (set) Token: 0x06000047 RID: 71 RVA: 0x00003EDD File Offset: 0x000020DD
	public int expansionAmount
	{
		get
		{
			return this._expansionAmount;
		}
		set
		{
			this._expansionAmount = value;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000049 RID: 73 RVA: 0x00003EEE File Offset: 0x000020EE
	public Vector3[] vertices
	{
		get
		{
			return this._localMesh._vertices;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600004A RID: 74 RVA: 0x00003EFB File Offset: 0x000020FB
	public Vector3[] normals
	{
		get
		{
			this._hasNormals = true;
			return this._localMesh._normals;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600004B RID: 75 RVA: 0x00003F0F File Offset: 0x0000210F
	public Vector2[] uvs
	{
		get
		{
			this._hasUVs = true;
			return this._localMesh._uvs;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x0600004C RID: 76 RVA: 0x00003F23 File Offset: 0x00002123
	public Color32[] colors
	{
		get
		{
			return this._localMesh._colors;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x0600004D RID: 77 RVA: 0x00003F30 File Offset: 0x00002130
	public FRenderPartition partition
	{
		get
		{
			return this._partition;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x0600004E RID: 78 RVA: 0x00003F38 File Offset: 0x00002138
	public FStage stage
	{
		get
		{
			return this._partition.Stage;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x0600004F RID: 79 RVA: 0x00003F45 File Offset: 0x00002145
	public Material material
	{
		get
		{
			return this._material;
		}
	}

	// Token: 0x04000028 RID: 40
	protected FRenderPartition _partition;

	// Token: 0x04000029 RID: 41
	protected FFacetRenderContext _context;

	// Token: 0x0400002A RID: 42
	protected GameObject _gameObject;

	// Token: 0x0400002B RID: 43
	protected Transform _transform;

	// Token: 0x0400002C RID: 44
	protected Material _material;

	// Token: 0x0400002D RID: 45
	protected MeshFilter _meshFilter;

	// Token: 0x0400002E RID: 46
	protected MeshRenderer _meshRenderer;

	// Token: 0x0400002F RID: 47
	protected Mesh _mesh;

	// Token: 0x04000030 RID: 48
	protected FFacetRenderLayer.FFacetMesh _localMesh;

	// Token: 0x04000031 RID: 49
	protected bool _hasNormals;

	// Token: 0x04000032 RID: 50
	protected bool _hasUVs;

	// Token: 0x04000033 RID: 51
	protected bool _isMeshDirty;

	// Token: 0x04000034 RID: 52
	protected bool _didVertsChange;

	// Token: 0x04000035 RID: 53
	protected bool _didUVsChange;

	// Token: 0x04000036 RID: 54
	protected bool _didColorsChange;

	// Token: 0x04000037 RID: 55
	protected bool _didVertCountChange;

	// Token: 0x04000038 RID: 56
	protected int _expansionAmount;

	// Token: 0x04000039 RID: 57
	protected int _maxEmptyFacets;

	// Token: 0x0400003A RID: 58
	protected int _maxFacetCount;

	// Token: 0x0400003B RID: 59
	protected int _depth = -1;

	// Token: 0x0400003C RID: 60
	protected int _nextAvailableFacetIndex;

	// Token: 0x02000008 RID: 8
	protected class FFacetMesh
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00003F50 File Offset: 0x00002150
		public FFacetMesh(int vertexCount, int triangleCount)
		{
			this._vertices = new Vector3[vertexCount];
			this._normals = new Vector3[vertexCount];
			this._uvs = new Vector2[vertexCount];
			this._colors = new Color32[vertexCount];
			this._indices = new int[triangleCount * 3];
			this.LastUsedFrame = Time.frameCount;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003FAC File Offset: 0x000021AC
		public void Release()
		{
			this._vertices = null;
			this._normals = null;
			this._uvs = null;
			this._colors = null;
			this._indices = null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003FD4 File Offset: 0x000021D4
		public void DegenerateFacets(int firstDegenerateVertex)
		{
			for (int i = firstDegenerateVertex; i < this._vertices.Length; i++)
			{
				this._vertices[i].Set(50f, 0f, 10000f);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00004014 File Offset: 0x00002214
		public int VertexCount
		{
			get
			{
				return this._vertices.Length;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000401E File Offset: 0x0000221E
		public int TriangleCount
		{
			get
			{
				return this._indices.Length / 3;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000402A File Offset: 0x0000222A
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00004032 File Offset: 0x00002232
		public int LastUsedFrame { get; set; }

		// Token: 0x0400003D RID: 61
		public Vector3[] _vertices;

		// Token: 0x0400003E RID: 62
		public Vector3[] _normals;

		// Token: 0x0400003F RID: 63
		public Vector2[] _uvs;

		// Token: 0x04000040 RID: 64
		public Color32[] _colors;

		// Token: 0x04000041 RID: 65
		public int[] _indices;

		// Token: 0x04000042 RID: 66
		public const int MaxAge = 3600;
	}
}
