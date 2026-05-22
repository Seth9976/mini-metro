using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Metro;
using UnityEngine;

// Token: 0x0200018D RID: 397
public class FGeo
{
	// Token: 0x06001190 RID: 4496 RVA: 0x00064CBC File Offset: 0x00062EBC
	public FGeo(FFacetType facetType, bool isIndexed, FVertexType vertexType = FVertexType.POSITION)
	{
		this._id = FGeo.nextId;
		FGeo.nextId++;
		this._facetType = facetType;
		this._isIndexed = isIndexed;
		if (FGeo.scaffolds[0] == null)
		{
			for (int i = 0; i < FGeo.scaffolds.Length; i++)
			{
				FGeo.scaffolds[i] = new FGeo.FGeoScaffold();
			}
		}
		for (int j = 0; j < FGeo.scaffolds.Length; j++)
		{
			if (FGeo.scaffolds[j].Claim(this))
			{
				this.scaffold = FGeo.scaffolds[j];
				return;
			}
		}
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x00064D70 File Offset: 0x00062F70
	private FGeo(FFacetType facetType, int numFacets, int numIndices, FVertexType vertexType = FVertexType.POSITION)
	{
		this._id = FGeo.nextId;
		FGeo.nextId++;
		this._facetType = facetType;
		this._vertices = new Vector2[numFacets * this.numVerticesPerFacet];
		this._fringeNormals = new Vector2[numFacets * this.numVerticesPerFacet];
		this._alphas = new int[numFacets * this.numVerticesPerFacet];
		this._indices = new int[numIndices];
		this._isIndexed = true;
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x00064E14 File Offset: 0x00063014
	private FGeo(FGeo originalGeo, Vector2 translation, float scale, Color32 color, float rotationAngle = 0f)
	{
		this._id = FGeo.nextId;
		FGeo.nextId++;
		originalGeo.Build();
		this._facetType = originalGeo._facetType;
		this._vertices = new Vector2[originalGeo._vertices.Length];
		this._fringeNormals = new Vector2[originalGeo._fringeNormals.Length];
		this._alphas = new int[originalGeo._alphas.Length];
		float num = 0f;
		float num2 = 0f;
		if (rotationAngle != 0f)
		{
			num = Mathf.Cos(rotationAngle);
			num2 = Mathf.Sin(rotationAngle);
		}
		for (int i = 0; i < originalGeo._vertices.Length; i++)
		{
			this._vertices[i] = originalGeo._vertices[i] * scale + translation;
			this._fringeNormals[i] = originalGeo._fringeNormals[i];
			this._alphas[i] = originalGeo._alphas[i];
			if (rotationAngle != 0f)
			{
				Vector2 vector = this._vertices[i];
				Vector2 vector2 = this._fringeNormals[i];
				this._vertices[i] = new Vector2(vector.x * num - vector.y * num2, vector.x * num2 + vector.y * num);
				this._fringeNormals[i] = new Vector2(vector2.x * num - vector2.y * num2, vector2.x * num2 + vector2.y * num);
			}
		}
		this._indices = new int[originalGeo._indices.Length];
		for (int j = 0; j < originalGeo._indices.Length; j++)
		{
			this._indices[j] = originalGeo._indices[j];
		}
		this._isIndexed = originalGeo._isIndexed;
	}

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06001193 RID: 4499 RVA: 0x0006501B File Offset: 0x0006321B
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x00065023 File Offset: 0x00063223
	public FGeo Duplicate(Vector2 translation, float scale, Color32 color, float rotationAngle = 0f)
	{
		return new FGeo(this, translation, scale, color, rotationAngle);
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00065030 File Offset: 0x00063230
	public void HandleVerticesChanged()
	{
		this._isRectDirty = true;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x00065039 File Offset: 0x00063239
	public int AddVertex(Vector2 vertex, bool autoIndex = true)
	{
		return this.AddVertex(vertex, Vector2.zero, 255, autoIndex);
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x00065050 File Offset: 0x00063250
	public int AddVertex(Vector2 vertex, Vector2 fringeNormal, int alpha, bool autoIndex = true)
	{
		global::Metro.Debug.Assert(this.scaffold != null);
		global::Metro.Debug.Assert(alpha >= 0 && alpha <= 255);
		if (this.scaffold == null)
		{
			this.scaffold = new FGeo.FGeoScaffold();
		}
		int num = -1;
		if (this._isIndexed && autoIndex)
		{
			for (int i = this.scaffold.vertexCount - 1; i >= 0; i--)
			{
				if (!(this.scaffold.vertices[i] != vertex) && !(this.scaffold.fringeNormals[i] != fringeNormal) && this.scaffold.alphas[i] == alpha)
				{
					num = i;
					break;
				}
			}
		}
		if (num == -1)
		{
			if (autoIndex)
			{
				num = this.scaffold.vertexCount;
				this.scaffold.indices[this.scaffold.indexCount] = num;
				this.scaffold.indexCount++;
			}
			int vertexCount = this.scaffold.vertexCount;
			this.scaffold.vertices[vertexCount] = vertex;
			this.scaffold.fringeNormals[vertexCount] = fringeNormal;
			this.scaffold.alphas[vertexCount] = alpha;
			this.scaffold.vertexCount++;
			this._isRectDirty = true;
		}
		else
		{
			this.scaffold.indices[this.scaffold.indexCount] = num;
			this.scaffold.indexCount++;
		}
		return num;
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x000651C8 File Offset: 0x000633C8
	public void AddIndex(int index)
	{
		this.scaffold.indices[this.scaffold.indexCount] = index;
		this.scaffold.indexCount++;
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x000651F8 File Offset: 0x000633F8
	public void AddFace(int index0, int index1, int index2)
	{
		int indexCount = this.scaffold.indexCount;
		this.scaffold.indices[indexCount] = index0;
		this.scaffold.indices[indexCount + 1] = index1;
		this.scaffold.indices[indexCount + 2] = index2;
		this.scaffold.indexCount += 3;
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x00065254 File Offset: 0x00063454
	public void AddGeo(FGeo geo)
	{
		if (this.scaffold != null)
		{
			global::Metro.Debug.Assert(geo.scaffold != null);
			int indexCount = this.scaffold.indexCount;
			int vertexCount = this.scaffold.vertexCount;
			for (int i = 0; i < geo.scaffold.indexCount; i++)
			{
				this.scaffold.indices[indexCount + i] = vertexCount + geo.scaffold.indices[i];
			}
			this.scaffold.indexCount += geo.scaffold.indexCount;
			Array.Copy(geo.scaffold.vertices, 0, this.scaffold.vertices, this.scaffold.vertexCount, geo.scaffold.vertexCount);
			Array.Copy(geo.scaffold.fringeNormals, 0, this.scaffold.fringeNormals, this.scaffold.vertexCount, geo.scaffold.vertexCount);
			Array.Copy(geo.scaffold.alphas, 0, this.scaffold.alphas, this.scaffold.vertexCount, geo.scaffold.vertexCount);
			this.scaffold.vertexCount += geo.scaffold.vertexCount;
			geo.scaffold.Release();
			geo.scaffold = null;
		}
		else
		{
			global::Metro.Debug.Assert(geo.scaffold == null);
			int num = this.vertices.Length;
			int num2 = this.vertices.Length + geo.vertices.Length;
			Vector2[] array = new Vector2[num2];
			Vector2[] array2 = new Vector2[num2];
			int[] array3 = new int[num2];
			this._vertices.CopyTo(array, 0);
			geo._vertices.CopyTo(array, this._vertices.Length);
			this._fringeNormals.CopyTo(array2, 0);
			geo._fringeNormals.CopyTo(array2, this._fringeNormals.Length);
			this._alphas.CopyTo(array3, 0);
			geo._alphas.CopyTo(array3, this._alphas.Length);
			int num3 = this.indices.Length;
			int num4 = geo.indices.Length;
			int[] array4 = new int[num3 + num4];
			this._indices.CopyTo(array4, 0);
			for (int j = 0; j < num4; j++)
			{
				array4[num3 + j] = geo.indices[j] + num;
			}
			this._vertices = array;
			this._fringeNormals = array2;
			this._alphas = array3;
			this._indices = array4;
		}
		this._isRectDirty = true;
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x000654CE File Offset: 0x000636CE
	public bool CanAddGeo(FGeo geo)
	{
		return this.scaffold != null && geo.scaffold != null && this.scaffold.indexCount + geo.scaffold.indexCount < this.scaffold.indices.Length;
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00065508 File Offset: 0x00063708
	public void AddAlphaFringe(FPath path, bool matchAlpha = false)
	{
		global::Metro.Debug.Assert(this._facetType == FFacetType.Triangle);
		global::Metro.Debug.Assert(this.scaffold != null);
		global::Metro.Debug.Assert(this.scaffold.fringeNormals != null);
		global::Metro.Debug.Assert(this.scaffold.alphas != null);
		if (path.count > FGeo.pathPoints.Length)
		{
			Array.Resize<Vector2>(ref FGeo.pathPoints, Mathf.Max(FGeo.pathPoints.Length * 2, path.count));
		}
		for (int i = 0; i < path.count; i++)
		{
			FGeo.pathPoints[i] = path.GetPoint(i);
		}
		GCHandle gchandle = GCHandle.Alloc(this.scaffold.vertices, GCHandleType.Pinned);
		GCHandle gchandle2 = GCHandle.Alloc(this.scaffold.fringeNormals, GCHandleType.Pinned);
		GCHandle gchandle3 = GCHandle.Alloc(this.scaffold.alphas, GCHandleType.Pinned);
		GCHandle gchandle4 = GCHandle.Alloc(this.scaffold.indices, GCHandleType.Pinned);
		GCHandle gchandle5 = GCHandle.Alloc(FGeo.pathPoints, GCHandleType.Pinned);
		NativeExtensions.addAlphaFringe(gchandle.AddrOfPinnedObject(), gchandle2.AddrOfPinnedObject(), gchandle3.AddrOfPinnedObject(), ref this.scaffold.vertexCount, gchandle4.AddrOfPinnedObject(), ref this.scaffold.indexCount, gchandle5.AddrOfPinnedObject(), path.count, path.isLooping ? 1 : 0, matchAlpha ? 1 : 0);
		gchandle.Free();
		gchandle2.Free();
		gchandle3.Free();
		gchandle4.Free();
		gchandle5.Free();
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x00065680 File Offset: 0x00063880
	public void AddAlphaFringe()
	{
		global::Metro.Debug.Assert(this._facetType == FFacetType.Triangle);
		Dictionary<FGeo.Edge, int> dictionary = new Dictionary<FGeo.Edge, int>();
		int numFacets = this.numFacets;
		for (int i = 0; i < numFacets; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				FGeo.Edge edge = new FGeo.Edge(this.scaffold.vertices[this.scaffold.indices[i * 3 + j]], this.scaffold.vertices[this.scaffold.indices[i * 3 + ((j == 2) ? 0 : (j + 1))]]);
				if (dictionary.ContainsKey(edge))
				{
					Dictionary<FGeo.Edge, int> dictionary2 = dictionary;
					FGeo.Edge edge2 = edge;
					dictionary2[edge2]++;
				}
				else
				{
					dictionary[edge] = 1;
				}
			}
		}
		List<FGeo.Edge> list = new List<FGeo.Edge>();
		using (Dictionary<FGeo.Edge, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<FGeo.Edge, int> keyValuePair = enumerator.Current;
				if (keyValuePair.Value == 1)
				{
					list.Add(keyValuePair.Key);
				}
			}
			goto IL_0216;
		}
		IL_0118:
		FGeo.Edge edge3 = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		FPath fpath = new FPath(true);
		fpath.AddPoint(edge3.start);
		fpath.AddPoint(edge3.end);
		for (;;)
		{
			Vector2 point = fpath.GetPoint(fpath.count - 1);
			Vector2 vector = Vector2.zero;
			bool flag = false;
			for (int k = 0; k < list.Count; k++)
			{
				FGeo.Edge edge4 = list[k];
				if (edge4.start == point)
				{
					vector = edge4.end;
					list.RemoveAt(k);
					flag = true;
					break;
				}
				if (edge4.end == point)
				{
					vector = edge4.start;
					list.RemoveAt(k);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			if (vector == fpath.GetPoint(0))
			{
				goto IL_0209;
			}
			fpath.AddPoint(vector);
		}
		fpath = null;
		IL_0209:
		if (fpath != null)
		{
			this.AddAlphaFringe(fpath, false);
		}
		IL_0216:
		if (list.Count <= 0)
		{
			return;
		}
		goto IL_0118;
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x000658C0 File Offset: 0x00063AC0
	public void Clip(Rect clipRect)
	{
		global::Metro.Debug.Assert(this._facetType == FFacetType.Triangle);
		global::Metro.Debug.Assert(this.scaffold != null);
		List<Vector2> list = new List<Vector2>();
		int numFacets = this.numFacets;
		for (int i = 0; i < numFacets; i++)
		{
			Geometry.ClipTriangle(this.scaffold.vertices[this.scaffold.indices[i * this.numVerticesPerFacet]], this.scaffold.vertices[this.scaffold.indices[i * this.numVerticesPerFacet + 1]], this.scaffold.vertices[this.scaffold.indices[i * this.numVerticesPerFacet + 2]], clipRect, list);
		}
		this.scaffold.vertexCount = 0;
		this.scaffold.indexCount = 0;
		for (int j = 0; j < list.Count; j++)
		{
			this.AddVertex(list[j], true);
		}
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x000659B8 File Offset: 0x00063BB8
	public void Build()
	{
		if (this.scaffold != null)
		{
			if (this.scaffold.vertexCount > 50000 || this.scaffold.indexCount > 50000)
			{
				global::Metro.Debug.LogWarning("Attempted to build an FGeo with {0} vertices and {1} indices. This geo will not be rendered.", new object[]
				{
					this.scaffold.vertexCount,
					this.scaffold.indexCount
				});
				this._vertices = new Vector2[] { Vector2.zero };
				this._fringeNormals = new Vector2[] { Vector2.zero };
				this._alphas = new int[1];
				this._indices = new int[3];
			}
			else
			{
				this._vertices = new Vector2[this.scaffold.vertexCount];
				Array.Copy(this.scaffold.vertices, this._vertices, this.scaffold.vertexCount);
				this._fringeNormals = new Vector2[this.scaffold.vertexCount];
				Array.Copy(this.scaffold.fringeNormals, this._fringeNormals, this.scaffold.vertexCount);
				this._alphas = new int[this.scaffold.vertexCount];
				Array.Copy(this.scaffold.alphas, this._alphas, this.scaffold.vertexCount);
				this._indices = new int[this.scaffold.indexCount];
				Array.Copy(this.scaffold.indices, this._indices, this.scaffold.indexCount);
			}
			this.scaffold.Release();
			this.scaffold = null;
		}
	}

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x060011A0 RID: 4512 RVA: 0x00065B68 File Offset: 0x00063D68
	public Rect rect
	{
		get
		{
			if (this._isRectDirty)
			{
				global::Metro.Debug.Assert(this.scaffold == null);
				this._isRectDirty = false;
				Vector2 vector = this._vertices[0];
				Vector2 vector2 = this._vertices[0];
				foreach (Vector2 vector3 in this._vertices)
				{
					vector.x = Math.Min(vector.x, vector3.x);
					vector.y = Math.Min(vector.y, vector3.y);
					vector2.x = Math.Max(vector2.x, vector3.x);
					vector2.y = Math.Max(vector2.y, vector3.y);
				}
				this._rect.x = vector.x;
				this._rect.y = vector2.y;
				this._rect.width = vector2.x - vector.x;
				this._rect.height = vector2.y - vector.y;
			}
			return this._rect;
		}
	}

	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00065C89 File Offset: 0x00063E89
	public Vector2[] vertices
	{
		get
		{
			return this._vertices;
		}
	}

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00065C91 File Offset: 0x00063E91
	public Vector2[] fringeNormals
	{
		get
		{
			return this._fringeNormals;
		}
	}

	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00065C99 File Offset: 0x00063E99
	public int[] alphas
	{
		get
		{
			return this._alphas;
		}
	}

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00065CA1 File Offset: 0x00063EA1
	public int[] indices
	{
		get
		{
			return this._indices;
		}
	}

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00065CA9 File Offset: 0x00063EA9
	public FFacetType facetType
	{
		get
		{
			return this._facetType;
		}
	}

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x060011A6 RID: 4518 RVA: 0x00065CB4 File Offset: 0x00063EB4
	public int numFacets
	{
		get
		{
			if (this.scaffold == null)
			{
				global::Metro.Debug.Assert(this._indices.Length % this.numVerticesPerFacet == 0);
				return this._indices.Length / this.numVerticesPerFacet;
			}
			return this.scaffold.indexCount / this.numVerticesPerFacet;
		}
	}

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00065D02 File Offset: 0x00063F02
	public int numVerticesPerFacet
	{
		get
		{
			if (this._facetType == FFacetType.Triangle)
			{
				return 3;
			}
			if (this._facetType == FFacetType.Quad)
			{
				return 4;
			}
			global::Metro.Debug.Assert(false);
			return -1;
		}
	}

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00065D2C File Offset: 0x00063F2C
	public Mesh Mesh
	{
		get
		{
			if (this.mesh == null)
			{
				this.Build();
				this.mesh = new Mesh();
				Vector3[] array = new Vector3[this._vertices.Length];
				Vector3[] array2 = new Vector3[this._vertices.Length];
				Color32[] array3 = new Color32[this._vertices.Length];
				for (int i = 0; i < this._vertices.Length; i++)
				{
					array[i] = new Vector3(this._vertices[i].x, this._vertices[i].y, 0f);
					array2[i] = new Vector3(this._fringeNormals[i].x, this._fringeNormals[i].y, 0f);
					array3[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)this._alphas[i]);
				}
				this.mesh.vertices = array;
				this.mesh.normals = array2;
				this.mesh.colors32 = array3;
				this.mesh.triangles = this._indices;
			}
			return this.mesh;
		}
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x00065E64 File Offset: 0x00064064
	public static FGeo FromStream(BinaryReader reader)
	{
		FVertexType fvertexType = (FVertexType)reader.ReadInt32();
		if ((fvertexType & FVertexType.POSITION) == (FVertexType)0)
		{
			return null;
		}
		if ((fvertexType & ~(FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA)) != (FVertexType)0)
		{
			return null;
		}
		int num = reader.ReadInt32();
		FFacetType ffacetType;
		if (num == 3)
		{
			ffacetType = FFacetType.Triangle;
		}
		else
		{
			if (num != 4)
			{
				return null;
			}
			ffacetType = FFacetType.Quad;
		}
		int num2 = reader.ReadInt32();
		int num3 = num2 / num;
		if (num3 * num != num2)
		{
			return null;
		}
		FGeo fgeo = new FGeo(ffacetType, num3, num2, fvertexType);
		for (int i = 0; i < num2; i++)
		{
			fgeo._indices[i] = reader.ReadInt32();
		}
		int num4 = reader.ReadInt32();
		for (int j = 0; j < num4; j++)
		{
			float num5 = reader.ReadSingle();
			float num6 = reader.ReadSingle();
			fgeo._vertices[j] = new Vector2(num5, num6);
			num5 = reader.ReadSingle();
			num6 = reader.ReadSingle();
			fgeo._fringeNormals[j] = new Vector2(num5, num6);
			fgeo._alphas[j] = reader.ReadInt32();
		}
		return fgeo;
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x00065F64 File Offset: 0x00064164
	public bool ToStream(BinaryWriter writer)
	{
		this.Build();
		FVertexType fvertexType = FVertexType.POSITION;
		if (this._fringeNormals != null)
		{
			fvertexType |= FVertexType.NORMAL;
		}
		if (this._alphas != null)
		{
			fvertexType |= FVertexType.ALPHA;
		}
		writer.Write((int)fvertexType);
		writer.Write(this.numVerticesPerFacet);
		writer.Write(this._indices.Length);
		for (int i = 0; i < this._indices.Length; i++)
		{
			writer.Write(this._indices[i]);
		}
		writer.Write(this._vertices.Length);
		for (int j = 0; j < this._vertices.Length; j++)
		{
			writer.Write(this._vertices[j].x);
			writer.Write(this._vertices[j].y);
			if (this._fringeNormals != null)
			{
				writer.Write(this._fringeNormals[j].x);
				writer.Write(this._fringeNormals[j].y);
			}
			if (this._alphas != null)
			{
				writer.Write(this._alphas[j]);
			}
		}
		return true;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x00066074 File Offset: 0x00064274
	private bool TryEdgeIntersection(LineSegment a, LineSegment b, out Vector2 intersection)
	{
		if (Vector2.Dot(a.Direction, -b.Normal) < 0f && Geometry.TryLineSegmentIntersection(new LineSegment(a.Start - a.Normal, a.End - a.Normal), new LineSegment(b.Start - b.Normal, b.End - b.Normal), out intersection, true))
		{
			if ((a.End - intersection).magnitude > 10f)
			{
				intersection = a.End - (a.End - intersection).normalized * 10f;
			}
			return true;
		}
		intersection = Vector2.zero;
		return false;
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x0006616C File Offset: 0x0006436C
	private int FindAlpha(Vector2 vertexPosition)
	{
		for (int i = 0; i < this.scaffold.vertexCount; i++)
		{
			if (this.scaffold.vertices[i] == vertexPosition)
			{
				return this.scaffold.alphas[i];
			}
		}
		return 255;
	}

	// Token: 0x04000A26 RID: 2598
	private int _id;

	// Token: 0x04000A27 RID: 2599
	private static int nextId;

	// Token: 0x04000A28 RID: 2600
	private FFacetType _facetType;

	// Token: 0x04000A29 RID: 2601
	private Vector2[] _vertices;

	// Token: 0x04000A2A RID: 2602
	private Vector2[] _fringeNormals;

	// Token: 0x04000A2B RID: 2603
	private int[] _alphas;

	// Token: 0x04000A2C RID: 2604
	private int[] _indices;

	// Token: 0x04000A2D RID: 2605
	private bool _isIndexed;

	// Token: 0x04000A2E RID: 2606
	private Mesh mesh;

	// Token: 0x04000A2F RID: 2607
	private FGeo.FGeoScaffold scaffold;

	// Token: 0x04000A30 RID: 2608
	private static FGeo.FGeoScaffold[] scaffolds = new FGeo.FGeoScaffold[3];

	// Token: 0x04000A31 RID: 2609
	private Rect _rect = new Rect(0f, 0f, 0f, 0f);

	// Token: 0x04000A32 RID: 2610
	private bool _isRectDirty = true;

	// Token: 0x04000A33 RID: 2611
	private static Vector2[] pathPoints = new Vector2[1024];

	// Token: 0x0200018E RID: 398
	private class FGeoScaffold
	{
		// Token: 0x060011AE RID: 4526 RVA: 0x000661D7 File Offset: 0x000643D7
		public bool Claim(FGeo geo)
		{
			if (this.geo == null)
			{
				this.geo = geo;
				return true;
			}
			return false;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000661EB File Offset: 0x000643EB
		public void Release()
		{
			this.geo = null;
			this.vertexCount = 0;
			this.indexCount = 0;
		}

		// Token: 0x04000A34 RID: 2612
		public Vector2[] vertices = new Vector2[65535];

		// Token: 0x04000A35 RID: 2613
		public Vector2[] fringeNormals = new Vector2[65535];

		// Token: 0x04000A36 RID: 2614
		public int[] alphas = new int[65535];

		// Token: 0x04000A37 RID: 2615
		public int vertexCount;

		// Token: 0x04000A38 RID: 2616
		public int[] indices = new int[65535];

		// Token: 0x04000A39 RID: 2617
		public int indexCount;

		// Token: 0x04000A3A RID: 2618
		public FGeo geo;
	}

	// Token: 0x0200018F RID: 399
	private struct Edge
	{
		// Token: 0x060011B1 RID: 4529 RVA: 0x00066257 File Offset: 0x00064457
		public Edge(Vector2 start, Vector2 end)
		{
			this.start = start;
			this.end = end;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00066267 File Offset: 0x00064467
		public override bool Equals(object obj)
		{
			return obj is FGeo.Edge && this == (FGeo.Edge)obj;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00066284 File Offset: 0x00064484
		public override int GetHashCode()
		{
			return this.start.GetHashCode() ^ this.end.GetHashCode();
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000662AC File Offset: 0x000644AC
		public static bool operator ==(FGeo.Edge x, FGeo.Edge y)
		{
			return (x.start == y.start && x.end == y.end) || (x.start == y.end && x.end == y.start);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00066307 File Offset: 0x00064507
		public static bool operator !=(FGeo.Edge x, FGeo.Edge y)
		{
			return !(x == y);
		}

		// Token: 0x04000A3B RID: 2619
		public Vector2 start;

		// Token: 0x04000A3C RID: 2620
		public Vector2 end;
	}
}
