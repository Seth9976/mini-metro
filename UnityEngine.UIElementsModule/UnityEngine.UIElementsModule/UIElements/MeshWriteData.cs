using System;
using System.Runtime.CompilerServices;
using Unity.Collections;

namespace UnityEngine.UIElements
{
	// Token: 0x02000261 RID: 609
	public class MeshWriteData
	{
		// Token: 0x06000F5D RID: 3933 RVA: 0x0003C873 File Offset: 0x0003AA73
		internal MeshWriteData()
		{
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0003C880 File Offset: 0x0003AA80
		public int vertexCount
		{
			get
			{
				return this.m_Vertices.Length;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0003C8A0 File Offset: 0x0003AAA0
		public int indexCount
		{
			get
			{
				return this.m_Indices.Length;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0003C8C0 File Offset: 0x0003AAC0
		public Rect uvRegion
		{
			get
			{
				return this.m_UVRegion;
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0003C8D8 File Offset: 0x0003AAD8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetNextVertex(Vertex vertex)
		{
			int num = this.currentVertex;
			this.currentVertex = num + 1;
			this.m_Vertices[num] = vertex;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0003C904 File Offset: 0x0003AB04
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetNextIndex(ushort index)
		{
			int num = this.currentIndex;
			this.currentIndex = num + 1;
			this.m_Indices[num] = index;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x0003C930 File Offset: 0x0003AB30
		public void SetAllVertices(Vertex[] vertices)
		{
			bool flag = this.currentVertex == 0;
			if (flag)
			{
				this.m_Vertices.CopyFrom(vertices);
				this.currentVertex = this.m_Vertices.Length;
				return;
			}
			throw new InvalidOperationException("SetAllVertices may not be called after using SetNextVertex");
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0003C978 File Offset: 0x0003AB78
		public void SetAllIndices(ushort[] indices)
		{
			bool flag = this.currentIndex == 0;
			if (flag)
			{
				this.m_Indices.CopyFrom(indices);
				this.currentIndex = this.m_Indices.Length;
				return;
			}
			throw new InvalidOperationException("SetAllIndices may not be called after using SetNextIndex");
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x0003C9C0 File Offset: 0x0003ABC0
		internal void Reset(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices)
		{
			this.m_Vertices = vertices;
			this.m_Indices = indices;
			this.m_UVRegion = new Rect(0f, 0f, 1f, 1f);
			this.currentIndex = (this.currentVertex = 0);
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x0003CA0C File Offset: 0x0003AC0C
		internal void Reset(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices, Rect uvRegion)
		{
			this.m_Vertices = vertices;
			this.m_Indices = indices;
			this.m_UVRegion = uvRegion;
			this.currentIndex = (this.currentVertex = 0);
		}

		// Token: 0x040007EF RID: 2031
		internal NativeSlice<Vertex> m_Vertices;

		// Token: 0x040007F0 RID: 2032
		internal NativeSlice<ushort> m_Indices;

		// Token: 0x040007F1 RID: 2033
		internal Rect m_UVRegion;

		// Token: 0x040007F2 RID: 2034
		internal int currentIndex;

		// Token: 0x040007F3 RID: 2035
		internal int currentVertex;
	}
}
