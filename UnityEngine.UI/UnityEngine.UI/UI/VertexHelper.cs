using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UI
{
	// Token: 0x02000074 RID: 116
	public class VertexHelper : IDisposable
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x00003D04 File Offset: 0x00001F04
		public VertexHelper()
		{
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000151A4 File Offset: 0x000133A4
		public VertexHelper(Mesh m)
		{
			this.InitializeListIfRequired();
			this.m_Positions.AddRange(m.vertices);
			this.m_Colors.AddRange(m.colors32);
			List<Vector4> list = new List<Vector4>();
			m.GetUVs(0, list);
			this.m_Uv0S.AddRange(list);
			m.GetUVs(1, list);
			this.m_Uv1S.AddRange(list);
			m.GetUVs(2, list);
			this.m_Uv2S.AddRange(list);
			m.GetUVs(3, list);
			this.m_Uv3S.AddRange(list);
			this.m_Normals.AddRange(m.normals);
			this.m_Tangents.AddRange(m.tangents);
			this.m_Indices.AddRange(m.GetIndices(0));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001526C File Offset: 0x0001346C
		private void InitializeListIfRequired()
		{
			if (!this.m_ListsInitalized)
			{
				this.m_Positions = CollectionPool<List<Vector3>, Vector3>.Get();
				this.m_Colors = CollectionPool<List<Color32>, Color32>.Get();
				this.m_Uv0S = CollectionPool<List<Vector4>, Vector4>.Get();
				this.m_Uv1S = CollectionPool<List<Vector4>, Vector4>.Get();
				this.m_Uv2S = CollectionPool<List<Vector4>, Vector4>.Get();
				this.m_Uv3S = CollectionPool<List<Vector4>, Vector4>.Get();
				this.m_Normals = CollectionPool<List<Vector3>, Vector3>.Get();
				this.m_Tangents = CollectionPool<List<Vector4>, Vector4>.Get();
				this.m_Indices = CollectionPool<List<int>, int>.Get();
				this.m_ListsInitalized = true;
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000152EC File Offset: 0x000134EC
		public void Dispose()
		{
			if (this.m_ListsInitalized)
			{
				CollectionPool<List<Vector3>, Vector3>.Release(this.m_Positions);
				CollectionPool<List<Color32>, Color32>.Release(this.m_Colors);
				CollectionPool<List<Vector4>, Vector4>.Release(this.m_Uv0S);
				CollectionPool<List<Vector4>, Vector4>.Release(this.m_Uv1S);
				CollectionPool<List<Vector4>, Vector4>.Release(this.m_Uv2S);
				CollectionPool<List<Vector4>, Vector4>.Release(this.m_Uv3S);
				CollectionPool<List<Vector3>, Vector3>.Release(this.m_Normals);
				CollectionPool<List<Vector4>, Vector4>.Release(this.m_Tangents);
				CollectionPool<List<int>, int>.Release(this.m_Indices);
				this.m_Positions = null;
				this.m_Colors = null;
				this.m_Uv0S = null;
				this.m_Uv1S = null;
				this.m_Uv2S = null;
				this.m_Uv3S = null;
				this.m_Normals = null;
				this.m_Tangents = null;
				this.m_Indices = null;
				this.m_ListsInitalized = false;
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000153B0 File Offset: 0x000135B0
		public void Clear()
		{
			if (this.m_ListsInitalized)
			{
				this.m_Positions.Clear();
				this.m_Colors.Clear();
				this.m_Uv0S.Clear();
				this.m_Uv1S.Clear();
				this.m_Uv2S.Clear();
				this.m_Uv3S.Clear();
				this.m_Normals.Clear();
				this.m_Tangents.Clear();
				this.m_Indices.Clear();
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00015428 File Offset: 0x00013628
		public int currentVertCount
		{
			get
			{
				if (this.m_Positions == null)
				{
					return 0;
				}
				return this.m_Positions.Count;
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00015440 File Offset: 0x00013640
		public void PopulateUIVertex(ref UIVertex vertex, int i)
		{
			this.InitializeListIfRequired();
			vertex.position = this.m_Positions[i];
			vertex.color = this.m_Colors[i];
			vertex.uv0 = this.m_Uv0S[i];
			vertex.uv1 = this.m_Uv1S[i];
			vertex.uv2 = this.m_Uv2S[i];
			vertex.uv3 = this.m_Uv3S[i];
			vertex.normal = this.m_Normals[i];
			vertex.tangent = this.m_Tangents[i];
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000154E4 File Offset: 0x000136E4
		public void SetUIVertex(UIVertex vertex, int i)
		{
			this.InitializeListIfRequired();
			this.m_Positions[i] = vertex.position;
			this.m_Colors[i] = vertex.color;
			this.m_Uv0S[i] = vertex.uv0;
			this.m_Uv1S[i] = vertex.uv1;
			this.m_Uv2S[i] = vertex.uv2;
			this.m_Uv3S[i] = vertex.uv3;
			this.m_Normals[i] = vertex.normal;
			this.m_Tangents[i] = vertex.tangent;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00015588 File Offset: 0x00013788
		public void FillMesh(Mesh mesh)
		{
			this.InitializeListIfRequired();
			mesh.Clear();
			if (this.m_Positions.Count >= 65000)
			{
				throw new ArgumentException("Mesh can not have more than 65000 vertices");
			}
			mesh.SetVertices(this.m_Positions);
			mesh.SetColors(this.m_Colors);
			mesh.SetUVs(0, this.m_Uv0S);
			mesh.SetUVs(1, this.m_Uv1S);
			mesh.SetUVs(2, this.m_Uv2S);
			mesh.SetUVs(3, this.m_Uv3S);
			mesh.SetNormals(this.m_Normals);
			mesh.SetTangents(this.m_Tangents);
			mesh.SetTriangles(this.m_Indices, 0);
			mesh.RecalculateBounds();
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00015638 File Offset: 0x00013838
		public void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector4 uv2, Vector4 uv3, Vector3 normal, Vector4 tangent)
		{
			this.InitializeListIfRequired();
			this.m_Positions.Add(position);
			this.m_Colors.Add(color);
			this.m_Uv0S.Add(uv0);
			this.m_Uv1S.Add(uv1);
			this.m_Uv2S.Add(uv2);
			this.m_Uv3S.Add(uv3);
			this.m_Normals.Add(normal);
			this.m_Tangents.Add(tangent);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000156B0 File Offset: 0x000138B0
		public void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector3 normal, Vector4 tangent)
		{
			this.AddVert(position, color, uv0, uv1, Vector4.zero, Vector4.zero, normal, tangent);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000156D6 File Offset: 0x000138D6
		public void AddVert(Vector3 position, Color32 color, Vector4 uv0)
		{
			this.AddVert(position, color, uv0, Vector4.zero, VertexHelper.s_DefaultNormal, VertexHelper.s_DefaultTangent);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000156F0 File Offset: 0x000138F0
		public void AddVert(UIVertex v)
		{
			this.AddVert(v.position, v.color, v.uv0, v.uv1, v.uv2, v.uv3, v.normal, v.tangent);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00015733 File Offset: 0x00013933
		public void AddTriangle(int idx0, int idx1, int idx2)
		{
			this.InitializeListIfRequired();
			this.m_Indices.Add(idx0);
			this.m_Indices.Add(idx1);
			this.m_Indices.Add(idx2);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00015760 File Offset: 0x00013960
		public void AddUIVertexQuad(UIVertex[] verts)
		{
			int currentVertCount = this.currentVertCount;
			for (int i = 0; i < 4; i++)
			{
				this.AddVert(verts[i].position, verts[i].color, verts[i].uv0, verts[i].uv1, verts[i].normal, verts[i].tangent);
			}
			this.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			this.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000157E8 File Offset: 0x000139E8
		public void AddUIVertexTriangleStream(List<UIVertex> verts)
		{
			if (verts == null)
			{
				return;
			}
			this.InitializeListIfRequired();
			CanvasRenderer.SplitUIVertexStreams(verts, this.m_Positions, this.m_Colors, this.m_Uv0S, this.m_Uv1S, this.m_Uv2S, this.m_Uv3S, this.m_Normals, this.m_Tangents, this.m_Indices);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001583C File Offset: 0x00013A3C
		public void GetUIVertexStream(List<UIVertex> stream)
		{
			if (stream == null)
			{
				return;
			}
			this.InitializeListIfRequired();
			CanvasRenderer.CreateUIVertexStream(stream, this.m_Positions, this.m_Colors, this.m_Uv0S, this.m_Uv1S, this.m_Uv2S, this.m_Uv3S, this.m_Normals, this.m_Tangents, this.m_Indices);
		}

		// Token: 0x04000235 RID: 565
		private List<Vector3> m_Positions;

		// Token: 0x04000236 RID: 566
		private List<Color32> m_Colors;

		// Token: 0x04000237 RID: 567
		private List<Vector4> m_Uv0S;

		// Token: 0x04000238 RID: 568
		private List<Vector4> m_Uv1S;

		// Token: 0x04000239 RID: 569
		private List<Vector4> m_Uv2S;

		// Token: 0x0400023A RID: 570
		private List<Vector4> m_Uv3S;

		// Token: 0x0400023B RID: 571
		private List<Vector3> m_Normals;

		// Token: 0x0400023C RID: 572
		private List<Vector4> m_Tangents;

		// Token: 0x0400023D RID: 573
		private List<int> m_Indices;

		// Token: 0x0400023E RID: 574
		private static readonly Vector4 s_DefaultTangent = new Vector4(1f, 0f, 0f, -1f);

		// Token: 0x0400023F RID: 575
		private static readonly Vector3 s_DefaultNormal = Vector3.back;

		// Token: 0x04000240 RID: 576
		private bool m_ListsInitalized;
	}
}
