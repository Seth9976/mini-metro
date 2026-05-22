using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000184 RID: 388
public class FBatchedGeoProvider
{
	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x0600115D RID: 4445 RVA: 0x00063846 File Offset: 0x00061A46
	public Mesh Mesh
	{
		get
		{
			return this._mesh;
		}
	}

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x0600115E RID: 4446 RVA: 0x0006384E File Offset: 0x00061A4E
	public Vector4[] PerInstanceData
	{
		get
		{
			return this._instanceData;
		}
	}

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x0600115F RID: 4447 RVA: 0x00063856 File Offset: 0x00061A56
	public int AllocatedInstances
	{
		get
		{
			return this._allocated;
		}
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x06001160 RID: 4448 RVA: 0x0006385E File Offset: 0x00061A5E
	public int MaxInstances
	{
		get
		{
			return this._numInstances;
		}
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x00063868 File Offset: 0x00061A68
	public void Initialise(int maxInstances, float quadExtent)
	{
		if (maxInstances > 20)
		{
			global::Metro.Debug.Log("Warning, number of instances specified could cause issues with some devices");
		}
		this._allocated = 0;
		this._numInstances = maxInstances;
		this._instanceData = new Vector4[this._numInstances * this._vectorsPerInstance];
		this._quadExtent = quadExtent;
		this.InitialiseFreeList();
		if (!FBatchedGeoProvider.MeshIndex.TryGetValue(this._numInstances, out this._mesh))
		{
			this.BuildUnityMeshSquare();
			FBatchedGeoProvider.MeshIndex.Add(this._numInstances, this._mesh);
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x000638EB File Offset: 0x00061AEB
	public void Deinitialise()
	{
		this._instanceData = null;
		this._mesh = null;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x000638FC File Offset: 0x00061AFC
	public FBatchedGeoHandle Allocate()
	{
		int num = this.AllocateInstance();
		if (num < 0)
		{
			return null;
		}
		return new FBatchedGeoHandle(this, num);
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0006391D File Offset: 0x00061B1D
	public void Deallocate(FBatchedGeoHandle handle)
	{
		if (handle == null)
		{
			return;
		}
		this.DeallocateInstance(handle.Index);
		handle.Reset();
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x00063938 File Offset: 0x00061B38
	private int AllocateInstance()
	{
		if (this._freeList.Length == 0)
		{
			throw new UnityException("BatchedGeoProvider was not initialised before calling AllocateInstance()");
		}
		for (int i = 0; i < this._freeList.Length; i++)
		{
			if (this._freeList[i])
			{
				this._freeList[i] = false;
				this._allocated++;
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x00063990 File Offset: 0x00061B90
	public void UpdateInstanceParameters(Material mat)
	{
		mat.SetVectorArray("_InstanceData", this._instanceData);
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x000639A4 File Offset: 0x00061BA4
	public void SetSlotColor(int index, Color32 col)
	{
		this._instanceData[index * this._vectorsPerInstance + 2] = new Vector4((float)col.r / 255f, (float)col.g / 255f, (float)col.b / 255f, (float)col.a / 255f);
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x00063A00 File Offset: 0x00061C00
	public void SetSlotMatrix(int index, float a, float b, float c, float d, float tx, float ty)
	{
		this._instanceData[index * this._vectorsPerInstance] = new Vector4(a, b, c, d);
		this._instanceData[index * this._vectorsPerInstance + 1].x = tx;
		this._instanceData[index * this._vectorsPerInstance + 1].y = ty;
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x00063A64 File Offset: 0x00061C64
	public void SetSlotMatrix(int index, FMatrix mat)
	{
		this._instanceData[index * this._vectorsPerInstance] = new Vector4(mat.a, mat.b, mat.c, mat.d);
		this._instanceData[index * this._vectorsPerInstance + 1].x = mat.tx;
		this._instanceData[index * this._vectorsPerInstance + 1].y = mat.ty;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00063AE1 File Offset: 0x00061CE1
	public void SetSlotCustomParam1(int index, float data)
	{
		this._instanceData[index * this._vectorsPerInstance + 1].z = data;
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x00063AFE File Offset: 0x00061CFE
	private void DeallocateInstance(int index)
	{
		if (index < 0 || index > this._freeList.Length)
		{
			return;
		}
		this._freeList[index] = true;
		this._allocated--;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x00063B28 File Offset: 0x00061D28
	private void InitialiseFreeList()
	{
		this._freeList = new bool[this._numInstances];
		for (int i = 0; i < this._numInstances; i++)
		{
			this._freeList[i] = true;
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00063B60 File Offset: 0x00061D60
	private void BuildUnityMeshSquare()
	{
		this._mesh = new Mesh();
		this._mesh.name = "BatchedGeoMesh_Square";
		int num = 4 * this._numInstances;
		int num2 = 6 * this._numInstances;
		float quadExtent = this._quadExtent;
		List<Vector3> list = new List<Vector3>(num);
		List<Vector3> list2 = new List<Vector3>(num);
		List<int> list3 = new List<int>(num2);
		List<Vector2> list4 = new List<Vector2>(num);
		List<Vector2> list5 = new List<Vector2>(num);
		for (int i = 0; i < this._numInstances; i++)
		{
			list.Add(new Vector3(-quadExtent, -quadExtent, 0f));
			list.Add(new Vector3(-quadExtent, quadExtent, 0f));
			list.Add(new Vector3(quadExtent, quadExtent, 0f));
			list.Add(new Vector3(quadExtent, -quadExtent, 0f));
			list4.Add(new Vector2(0f, 0f));
			list4.Add(new Vector2(0f, 1f));
			list4.Add(new Vector2(1f, 1f));
			list4.Add(new Vector2(1f, 0f));
			list5.Add(new Vector2((float)i, 0f));
			list5.Add(new Vector2((float)i, 0f));
			list5.Add(new Vector2((float)i, 0f));
			list5.Add(new Vector2((float)i, 0f));
			int num3 = i * 4;
			list3.Add(num3);
			list3.Add(num3 + 1);
			list3.Add(num3 + 2);
			list3.Add(num3 + 2);
			list3.Add(num3 + 3);
			list3.Add(num3);
		}
		this._mesh.vertices = list.ToArray();
		this._mesh.normals = list2.ToArray();
		this._mesh.uv = list4.ToArray();
		this._mesh.uv2 = list5.ToArray();
		this._mesh.SetIndices(list3.ToArray(), MeshTopology.Triangles, 0);
		this._mesh.bounds = new Bounds(Vector3.zero, new Vector3(1E+10f, 1E+10f, 1E+10f));
		this._mesh.UploadMeshData(true);
	}

	// Token: 0x04000A00 RID: 2560
	private Mesh _mesh;

	// Token: 0x04000A01 RID: 2561
	private Vector4[] _instanceData;

	// Token: 0x04000A02 RID: 2562
	private int _vectorsPerInstance = 3;

	// Token: 0x04000A03 RID: 2563
	private int _numInstances;

	// Token: 0x04000A04 RID: 2564
	private const int _instancesWarning = 20;

	// Token: 0x04000A05 RID: 2565
	private int _allocated;

	// Token: 0x04000A06 RID: 2566
	private float _quadExtent;

	// Token: 0x04000A07 RID: 2567
	private bool[] _freeList;

	// Token: 0x04000A08 RID: 2568
	private static Dictionary<int, Mesh> MeshIndex = new Dictionary<int, Mesh>();
}
