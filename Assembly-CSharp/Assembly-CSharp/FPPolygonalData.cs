using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class FPPolygonalData
{
	// Token: 0x0600027C RID: 636 RVA: 0x0000CFE0 File Offset: 0x0000B1E0
	public FPPolygonalData(Vector2[] vertices, bool shouldDecomposeIntoConvexPolygons)
	{
		this.sourceVertices = vertices;
		this.shouldDecomposeIntoConvexPolygons = shouldDecomposeIntoConvexPolygons;
		if (shouldDecomposeIntoConvexPolygons)
		{
			List<Vector2> list = new List<Vector2>(this.sourceVertices);
			list.Reverse();
			this.vertexPolygons = FPDecomposer.Decompose(list);
			int count = this.vertexPolygons.Count;
			this.meshes = new Mesh[count];
			this.trianglePolygons = new List<int[]>(count);
			for (int i = 0; i < count; i++)
			{
				Array.Reverse<Vector2>(this.vertexPolygons[i]);
				this.trianglePolygons.Add(null);
				this.meshes[i] = this.CreateMeshFromPolygon(i);
			}
			return;
		}
		this.meshes = new Mesh[1];
		this.vertexPolygons = new List<Vector2[]>(1);
		this.vertexPolygons.Add(this.sourceVertices);
		this.trianglePolygons = new List<int[]>(1);
		this.trianglePolygons.Add(null);
		this.meshes[0] = this.CreateMeshFromPolygon(0);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
	private Mesh CreateMeshFromPolygon(int polygonIndex)
	{
		Vector2[] array = this.vertexPolygons[polygonIndex];
		int[] array2 = this.trianglePolygons[polygonIndex];
		int num = array.Length;
		if (array2 == null)
		{
			array2 = (this.trianglePolygons[polygonIndex] = FPUtils.Triangulate(array));
		}
		int num2 = array2.Length;
		Mesh mesh = new Mesh();
		Vector3[] array3 = new Vector3[num * 2];
		int[] array4 = new int[num2 * 2 + num * 6];
		for (int i = 0; i < num2; i += 3)
		{
			array4[i] = array2[i];
			array4[i + 1] = array2[i + 1];
			array4[i + 2] = array2[i + 2];
			int num3 = num2 + i;
			array4[num3] = num + array2[i];
			array4[num3 + 2] = num + array2[i + 1];
			array4[num3 + 1] = num + array2[i + 2];
		}
		int num4 = num2 * 2;
		for (int j = 0; j < num; j++)
		{
			Vector2 vector = array[j];
			Vector3 vector2 = (array3[j] = new Vector3(vector.x * FPhysics.POINTS_TO_METERS, vector.y * FPhysics.POINTS_TO_METERS, 0f));
			vector2.z = 1f;
			array3[j + num] = vector2;
			int num5 = j * 6;
			array4[num4 + num5] = j;
			array4[num4 + num5 + 1] = j + num;
			array4[num4 + num5 + 2] = (j + 1) % num + num;
			array4[num4 + num5 + 3] = j;
			array4[num4 + num5 + 4] = (j + 1) % num + num;
			array4[num4 + num5 + 5] = (j + 1) % num;
		}
		mesh.vertices = array3;
		mesh.triangles = array4;
		return mesh;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0000D280 File Offset: 0x0000B480
	public FPPolygonalData(List<Vector2[]> vertexPolygons, List<int[]> trianglePolygons)
	{
		this.vertexPolygons = vertexPolygons;
		this.trianglePolygons = trianglePolygons;
		int count = vertexPolygons.Count;
		this.meshes = new Mesh[count];
		for (int i = 0; i < count; i++)
		{
			this.meshes[i] = this.CreateMeshFromPolygon(i);
		}
	}

	// Token: 0x04000183 RID: 387
	public bool shouldDecomposeIntoConvexPolygons;

	// Token: 0x04000184 RID: 388
	public bool shouldUseSmoothSphereCollisions;

	// Token: 0x04000185 RID: 389
	public Vector2[] sourceVertices;

	// Token: 0x04000186 RID: 390
	public List<Vector2[]> vertexPolygons;

	// Token: 0x04000187 RID: 391
	public List<int[]> trianglePolygons;

	// Token: 0x04000188 RID: 392
	public Mesh[] meshes;
}
