using System;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class FStage : FContainer
{
	// Token: 0x060001F9 RID: 505 RVA: 0x0000B194 File Offset: 0x00009394
	public FStage(string name)
	{
		this._name = name;
		this._stage = this;
		this._renderer = new FRenderer(this);
		this._identityMatrix = new FMatrix();
		this._identityMatrix.ResetToIdentity();
		this._inverseConcatenatedMatrix = new FMatrix();
		this._screenConcatenatedMatrix = new FMatrix();
		this._screenInverseConcatenatedMatrix = new FMatrix();
		GameObject gameObject = new GameObject();
		this._transforms[0] = gameObject.transform;
		this._transforms[0].parent = Futile.instance.gameObject.transform;
		gameObject = new GameObject();
		this._transforms[1] = gameObject.transform;
		this._transforms[1].parent = this._transforms[0];
		gameObject = new GameObject();
		this._transforms[2] = gameObject.transform;
		this._transforms[2].parent = this._transforms[1];
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000B286 File Offset: 0x00009486
	public void HandleAddedToFutile()
	{
		this.HandleAddedToStage();
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000B28E File Offset: 0x0000948E
	public void HandleRemovedFromFutile()
	{
		this._renderer.Clear();
		this.HandleRemovedFromStage();
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000B2A1 File Offset: 0x000094A1
	public void HandleFacetsChanged(int partitionId, FFacetRenderContext context)
	{
		this._renderer.RebuildPartition(partitionId, context);
		this._needsDepthUpdate = true;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000B2B8 File Offset: 0x000094B8
	protected override void UpdateDepthMatrixAlpha(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (shouldUpdateDepth)
		{
			int num = this.nextNodeDepth;
			this.nextNodeDepth = num + 1;
			this._depth = num;
		}
		if (this._isMatrixDirty || shouldForceDirty)
		{
			this._isMatrixDirty = false;
			this._matrix.SetScaleThenRotate(this._x, this._y, this._scaleX, this._scaleY, 0f);
			FMatrix.tempMatrix.SetScaleThenRotate(this._rotationOrigin.x, this._rotationOrigin.y, 1f, 1f, this._rotation * -0.017453292f);
			this._matrix.ConcatOther(FMatrix.tempMatrix);
			FMatrix.tempMatrix.SetScaleThenRotate(-this._rotationOrigin.x, -this._rotationOrigin.y, 1f, 1f, 0f);
			this._matrix.ConcatOther(FMatrix.tempMatrix);
			this._concatenatedMatrix.CopyValues(this._matrix);
			this._inverseConcatenatedMatrix.InvertAndCopyValues(this._concatenatedMatrix);
			this._transforms[0].position = new Vector3(this._x, this._y, 0f);
			this._transforms[0].rotation = Quaternion.identity;
			this._transforms[0].localScale = new Vector3(this._scaleX, this._scaleX, this._scaleX);
			this._transforms[1].localPosition = this._rotationOrigin;
			this._transforms[1].localRotation = Quaternion.AngleAxis(this._rotation, Vector3.back);
			this._transforms[2].localPosition = this._rotationOrigin * -1f;
		}
		if (this._isAlphaDirty || shouldForceDirty || shouldUpdateAlpha)
		{
			this._isAlphaDirty = false;
			this._concatenatedAlpha = this._alpha * this._visibleAlpha / 255;
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000B4A0 File Offset: 0x000096A0
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		bool flag = this._needsDepthUpdate || shouldUpdateDepth;
		this._needsDepthUpdate = false;
		if (flag)
		{
			shouldUpdateDepth = true;
			this.nextNodeDepth = this.index * 10000;
			this._renderer.StartRender();
		}
		bool flag2 = this._isAlphaDirty || shouldUpdateAlpha;
		this.UpdateDepthMatrixAlpha(flag, shouldUpdateDepth, shouldUpdateAlpha);
		if (flag)
		{
			for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
			{
				fnode.ReserveFacets();
			}
			this._renderer.AllocateFacets();
		}
		for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
		{
			fnode.Redraw(shouldForceDirty, shouldUpdateDepth, flag2);
		}
		if (flag)
		{
			this._renderer.EndRender();
			Futile.touchManager.HandleDepthChange();
		}
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00004B87 File Offset: 0x00002D87
	public void LogStatistics()
	{
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000B54D File Offset: 0x0000974D
	public void ResetPosition()
	{
		this._x = 0f;
		this._y = 0f;
		this._scaleX = 1f;
		this._scaleY = 1f;
		this._rotation = 0f;
		this._isMatrixDirty = true;
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000201 RID: 513 RVA: 0x0000B58D File Offset: 0x0000978D
	// (set) Token: 0x06000202 RID: 514 RVA: 0x0000B595 File Offset: 0x00009795
	public int layer
	{
		get
		{
			return this._layer;
		}
		set
		{
			if (this._layer != value)
			{
				this._layer = value;
			}
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000203 RID: 515 RVA: 0x0000B5A7 File Offset: 0x000097A7
	public override FMatrix matrix
	{
		get
		{
			return this._identityMatrix;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000204 RID: 516 RVA: 0x0000B5A7 File Offset: 0x000097A7
	public override FMatrix concatenatedMatrix
	{
		get
		{
			return this._identityMatrix;
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000205 RID: 517 RVA: 0x0000B5A7 File Offset: 0x000097A7
	public override FMatrix inverseConcatenatedMatrix
	{
		get
		{
			return this._identityMatrix;
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000206 RID: 518 RVA: 0x0000A7EE File Offset: 0x000089EE
	public FMatrix screenMatrix
	{
		get
		{
			return this._matrix;
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000207 RID: 519 RVA: 0x0000A7F6 File Offset: 0x000089F6
	public override FMatrix screenConcatenatedMatrix
	{
		get
		{
			return this._concatenatedMatrix;
		}
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000208 RID: 520 RVA: 0x0000B5AF File Offset: 0x000097AF
	public override FMatrix screenInverseConcatenatedMatrix
	{
		get
		{
			return this._inverseConcatenatedMatrix;
		}
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000B5B7 File Offset: 0x000097B7
	public void LateUpdate()
	{
		this._renderer.Update(this.index * 10000);
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x0600020A RID: 522 RVA: 0x0000B5D0 File Offset: 0x000097D0
	public FRenderer renderer
	{
		get
		{
			return this._renderer;
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600020B RID: 523 RVA: 0x0000B5D8 File Offset: 0x000097D8
	public string name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x0600020C RID: 524 RVA: 0x0000B5E0 File Offset: 0x000097E0
	public Transform transform
	{
		get
		{
			return this._transforms[2];
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x0600020D RID: 525 RVA: 0x0000A6E8 File Offset: 0x000088E8
	// (set) Token: 0x0600020E RID: 526 RVA: 0x0000B5EA File Offset: 0x000097EA
	public new float scaleX
	{
		get
		{
			return this._scaleX;
		}
		set
		{
			throw new NotSupportedException("Stage scale must be uniform! Use stage.scale instead");
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x0600020F RID: 527 RVA: 0x0000A711 File Offset: 0x00008911
	// (set) Token: 0x06000210 RID: 528 RVA: 0x0000B5EA File Offset: 0x000097EA
	public new float scaleY
	{
		get
		{
			return this._scaleY;
		}
		set
		{
			throw new NotSupportedException("Stage scale must be uniform! Use stage.scale instead");
		}
	}

	// Token: 0x0400014C RID: 332
	public int nextNodeDepth;

	// Token: 0x0400014D RID: 333
	public int index;

	// Token: 0x0400014E RID: 334
	private bool _needsDepthUpdate;

	// Token: 0x0400014F RID: 335
	private FRenderer _renderer;

	// Token: 0x04000150 RID: 336
	private string _name;

	// Token: 0x04000151 RID: 337
	private FMatrix _identityMatrix;

	// Token: 0x04000152 RID: 338
	private Transform[] _transforms = new Transform[3];

	// Token: 0x04000153 RID: 339
	private int _layer;
}
