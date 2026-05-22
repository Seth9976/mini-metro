using System;
using UnityEngine;

// Token: 0x02000183 RID: 387
public class FBatchedGeoHandle
{
	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x06001155 RID: 4437 RVA: 0x000637B9 File Offset: 0x000619B9
	public bool IsValid
	{
		get
		{
			return this._index >= 0;
		}
	}

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x06001156 RID: 4438 RVA: 0x000637C7 File Offset: 0x000619C7
	public int Index
	{
		get
		{
			return this._index;
		}
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x000637CF File Offset: 0x000619CF
	public FBatchedGeoHandle(FBatchedGeoProvider provider, int index)
	{
		this._provider = provider;
		this._index = index;
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x000637E5 File Offset: 0x000619E5
	public void Reset()
	{
		this._index = -1;
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x000637EE File Offset: 0x000619EE
	public void SetColor(Color32 col)
	{
		this._provider.SetSlotColor(this._index, col);
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x00063802 File Offset: 0x00061A02
	public void SetMatrix(float a, float b, float c, float d, float tx, float ty)
	{
		this._provider.SetSlotMatrix(this._index, a, b, c, d, tx, ty);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0006381E File Offset: 0x00061A1E
	public void SetMatrix(FMatrix matrix)
	{
		this._provider.SetSlotMatrix(this._index, matrix);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x00063832 File Offset: 0x00061A32
	public void SetCustomParams(float param1)
	{
		this._provider.SetSlotCustomParam1(this._index, param1);
	}

	// Token: 0x040009FE RID: 2558
	private FBatchedGeoProvider _provider;

	// Token: 0x040009FF RID: 2559
	private int _index;
}
