using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class FNode
{
	// Token: 0x0600017F RID: 383 RVA: 0x00009E88 File Offset: 0x00008088
	public FNode()
	{
		this._matrix = new FMatrix();
		this._concatenatedMatrix = new FMatrix();
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00009EEF File Offset: 0x000080EF
	protected void AddEnabler(FNodeEnabler enabler)
	{
		if (this._enablers == null)
		{
			this._enablers = new List<FNodeEnabler>();
		}
		this._enablers.Add(enabler);
		if (this._isOnStage)
		{
			enabler.Connect();
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00009F1E File Offset: 0x0000811E
	protected void RemoveEnabler(FNodeEnabler enabler)
	{
		if (this._enablers == null)
		{
			return;
		}
		if (this._isOnStage)
		{
			enabler.Disconnect();
		}
		this._enablers.Remove(enabler);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00009F44 File Offset: 0x00008144
	protected void RemoveEnablerOfType(Type enablerType)
	{
		if (this._enablers == null)
		{
			return;
		}
		for (int i = this._enablers.Count - 1; i >= 0; i--)
		{
			if (this._enablers[i].GetType() == enablerType)
			{
				if (this._isOnStage)
				{
					this._enablers[i].Disconnect();
				}
				this._enablers.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00009FB0 File Offset: 0x000081B0
	public void ListenForResize(FScreen.ScreenResizeDelegate handleResizeCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForResize));
		this.AddEnabler(new FNodeEnablerForResize(handleResizeCallback));
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00009FCE File Offset: 0x000081CE
	public void RemoveListenForResize()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForResize));
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00009FE0 File Offset: 0x000081E0
	public void ListenForOrientationChange(FScreen.ScreenOrientationChangeDelegate handleOrientationChangeCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForOrientationChange));
		this.AddEnabler(new FNodeEnablerForOrientationChange(handleOrientationChangeCallback));
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00009FFE File Offset: 0x000081FE
	public void RemoveListenForOrientationChange()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForOrientationChange));
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000A010 File Offset: 0x00008210
	public void ListenForEarlyUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForEarlyUpdate));
		this.AddEnabler(new FNodeEnablerForEarlyUpdate(handleUpdateCallback));
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000A02E File Offset: 0x0000822E
	public void RemoveListenForEarlyUpdate()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForEarlyUpdate));
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000A040 File Offset: 0x00008240
	public void ListenForUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForUpdate));
		this.AddEnabler(new FNodeEnablerForUpdate(handleUpdateCallback));
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000A05E File Offset: 0x0000825E
	public void RemoveListenForUpdate()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForUpdate));
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000A070 File Offset: 0x00008270
	public void ListenForLateUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForLateUpdate));
		this.AddEnabler(new FNodeEnablerForLateUpdate(handleUpdateCallback));
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000A08E File Offset: 0x0000828E
	public void RemoveListenForLateUpdate()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForLateUpdate));
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000A0A0 File Offset: 0x000082A0
	public void ListenForFixedUpdate(Futile.FutileUpdateDelegate handleUpdateCallback)
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForFixedUpdate));
		this.AddEnabler(new FNodeEnablerForFixedUpdate(handleUpdateCallback));
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000A0BE File Offset: 0x000082BE
	public void RemoveListenForFixedUpdate()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForFixedUpdate));
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000A0D0 File Offset: 0x000082D0
	public void EnableSingleTouch()
	{
		this.DisableSingleTouch();
		this.AddEnabler(new FNodeEnablerForSingleTouch(this));
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000A0E4 File Offset: 0x000082E4
	public void DisableSingleTouch()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForSingleTouch));
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000A0F6 File Offset: 0x000082F6
	public void EnableMultiTouch()
	{
		this.DisableMultiTouch();
		this.AddEnabler(new FNodeEnablerForMultiTouch(this));
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000A10A File Offset: 0x0000830A
	public void DisableMultiTouch()
	{
		this.RemoveEnablerOfType(typeof(FNodeEnablerForMultiTouch));
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000A11C File Offset: 0x0000831C
	public virtual void HandleAddedToStage()
	{
		this._isOnStage = true;
		if (this._enablers != null)
		{
			int count = this._enablers.Count;
			for (int i = 0; i < count; i++)
			{
				this._enablers[i].Connect();
			}
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000A164 File Offset: 0x00008364
	public virtual void HandleRemovedFromStage()
	{
		this._isOnStage = false;
		if (this._enablers != null)
		{
			int count = this._enablers.Count;
			for (int i = 0; i < count; i++)
			{
				this._enablers[i].Disconnect();
			}
		}
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000A1AC File Offset: 0x000083AC
	public Vector2 LocalToScreen(Vector2 localVector)
	{
		this.UpdateMatrix();
		float num = -Futile.screen.originX * Futile.screen.pixelWidth;
		float num2 = -Futile.screen.originY * Futile.screen.pixelHeight;
		localVector = this.screenConcatenatedMatrix.GetNewTransformedVector(localVector);
		return new Vector2(localVector.x / Futile.displayScaleInverse - num, localVector.y / Futile.displayScaleInverse - num2);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000A21C File Offset: 0x0000841C
	public Vector2 ScreenToLocal(Vector2 screenVector)
	{
		this.UpdateMatrix();
		float num = -Futile.screen.originX * Futile.screen.pixelWidth;
		float num2 = -Futile.screen.originY * Futile.screen.pixelHeight;
		screenVector = new Vector2((screenVector.x + num) * Futile.displayScaleInverse, (screenVector.y + num2) * Futile.displayScaleInverse);
		return this.screenInverseConcatenatedMatrix.GetNewTransformedVector(screenVector);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000A28C File Offset: 0x0000848C
	public Vector2 LocalToStage(Vector2 localVector)
	{
		this.UpdateMatrix();
		return this._concatenatedMatrix.GetNewTransformedVector(localVector);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000A2A0 File Offset: 0x000084A0
	public Vector2 StageToLocal(Vector2 globalVector)
	{
		this.UpdateMatrix();
		return this.inverseConcatenatedMatrix.GetNewTransformedVector(globalVector);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000A2B4 File Offset: 0x000084B4
	public Vector2 LocalToGlobal(Vector2 localVector)
	{
		this.UpdateMatrix();
		return this.screenConcatenatedMatrix.GetNewTransformedVector(localVector);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000A2C8 File Offset: 0x000084C8
	public Vector2 GlobalToLocal(Vector2 globalVector)
	{
		this.UpdateMatrix();
		return this.screenInverseConcatenatedMatrix.GetNewTransformedVector(globalVector);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000A2DC File Offset: 0x000084DC
	public Vector2 OtherToLocal(FNode otherNode, Vector2 otherVector)
	{
		return this.GlobalToLocal(otherNode.LocalToGlobal(otherVector));
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000A2EB File Offset: 0x000084EB
	public Vector2 LocalToOther(Vector2 localVector, FNode otherNode)
	{
		return otherNode.GlobalToLocal(this.LocalToGlobal(localVector));
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000A2FA File Offset: 0x000084FA
	public Vector2 GetLocalMousePosition()
	{
		return this.ScreenToLocal(Input.mousePosition);
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000A30C File Offset: 0x0000850C
	public Vector2 GetLocalTouchPosition(FTouch touch)
	{
		return this.GlobalToLocal(touch.position);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000A31C File Offset: 0x0000851C
	public void UpdateMatrix()
	{
		if (!this._isMatrixDirty)
		{
			return;
		}
		this._matrix.SetScaleThenRotate(this._x, this._y, this._scaleX, this._scaleY, this._rotation * -0.01745329f);
		if (this._container != null)
		{
			this._container.UpdateMatrix();
			this._concatenatedMatrix.ConcatAndCopyValues(this._matrix, this._container.concatenatedMatrix);
		}
		else
		{
			this._concatenatedMatrix.CopyValues(this._matrix);
		}
		if (this._needsSpecialMatrices)
		{
			this._inverseConcatenatedMatrix.InvertAndCopyValues(this._concatenatedMatrix);
			if (this._isOnStage)
			{
				this._screenConcatenatedMatrix.ConcatAndCopyValues(this._concatenatedMatrix, this._stage.screenConcatenatedMatrix);
			}
			else
			{
				this._screenConcatenatedMatrix.CopyValues(this._concatenatedMatrix);
			}
			this._screenInverseConcatenatedMatrix.InvertAndCopyValues(this._screenConcatenatedMatrix);
		}
		this.HandleMatrixUpdated();
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000A40C File Offset: 0x0000860C
	protected virtual void UpdateDepthMatrixAlpha(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (shouldUpdateDepth)
		{
			FStage stage = this._stage;
			int nextNodeDepth = stage.nextNodeDepth;
			stage.nextNodeDepth = nextNodeDepth + 1;
			this._depth = nextNodeDepth;
		}
		if (this._isMatrixDirty || shouldForceDirty)
		{
			this._isMatrixDirty = false;
			this._matrix.SetScaleThenRotate(this._x, this._y, this._scaleX, this._scaleY, this._rotation * -0.01745329f);
			if (this._container != null)
			{
				this._concatenatedMatrix.ConcatAndCopyValues(this._matrix, this._container.concatenatedMatrix);
			}
			else
			{
				this._concatenatedMatrix.CopyValues(this._matrix);
			}
			this.HandleMatrixUpdated();
		}
		if (this._needsSpecialMatrices)
		{
			this._inverseConcatenatedMatrix.InvertAndCopyValues(this._concatenatedMatrix);
			this._screenConcatenatedMatrix.ConcatAndCopyValues(this._concatenatedMatrix, this._stage.screenConcatenatedMatrix);
			this._screenInverseConcatenatedMatrix.InvertAndCopyValues(this._screenConcatenatedMatrix);
		}
		if (this._isAlphaDirty || shouldForceDirty || shouldUpdateAlpha)
		{
			this._isAlphaDirty = false;
			if (this._container != null)
			{
				this._concatenatedAlpha = this._container.concatenatedAlpha * this._alpha * this._visibleAlpha / 65025;
				return;
			}
			this._concatenatedAlpha = this._alpha * this._visibleAlpha / 255;
		}
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000A555 File Offset: 0x00008755
	public virtual void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		this._needsRedraw = false;
		this.UpdateDepthMatrixAlpha(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000A570 File Offset: 0x00008770
	// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000A578 File Offset: 0x00008778
	public virtual bool NeedsRedraw
	{
		get
		{
			return this._needsRedraw;
		}
		set
		{
			if (value)
			{
				this._needsRedraw = true;
				FNode fnode = this.container;
				while (fnode != null && !fnode._needsRedraw)
				{
					fnode._needsRedraw = true;
					fnode = fnode.container;
				}
			}
		}
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void ReserveFacets()
	{
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000A5B1 File Offset: 0x000087B1
	public virtual void HandleAddedToContainer(FContainer container)
	{
		if (this._container != container)
		{
			if (this._container != null)
			{
				this._container.RemoveChild(this);
			}
			this._container = container;
			this._isMatrixDirty = true;
			this._isAlphaDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000A5EC File Offset: 0x000087EC
	public virtual void HandleRemovedFromContainer()
	{
		this._container = null;
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000A5F5 File Offset: 0x000087F5
	public void RemoveFromContainer()
	{
		if (this._container != null)
		{
			this._container.RemoveChild(this);
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000A60B File Offset: 0x0000880B
	public void MoveToFront()
	{
		if (this._container != null)
		{
			this._container.AddChild(this);
		}
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000A621 File Offset: 0x00008821
	public void MoveToBack()
	{
		if (this._container != null)
		{
			this._container.AddChildAtStart(this);
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060001AA RID: 426 RVA: 0x0000A637 File Offset: 0x00008837
	// (set) Token: 0x060001AB RID: 427 RVA: 0x0000A63F File Offset: 0x0000883F
	public bool isVisible
	{
		get
		{
			return this._isVisible;
		}
		set
		{
			if (this._isVisible != value)
			{
				this._isVisible = value;
				this._visibleAlpha = (this._isVisible ? 255 : 0);
				this._isAlphaDirty = true;
				this.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000A675 File Offset: 0x00008875
	public bool IsAncestryVisible()
	{
		return this._isVisible && (this.container == null || this.container.IsAncestryVisible());
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060001AD RID: 429 RVA: 0x0000A696 File Offset: 0x00008896
	// (set) Token: 0x060001AE RID: 430 RVA: 0x0000A69E File Offset: 0x0000889E
	public float x
	{
		get
		{
			return this._x;
		}
		set
		{
			if (this._x == value)
			{
				return;
			}
			this._x = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060001AF RID: 431 RVA: 0x0000A6BF File Offset: 0x000088BF
	// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000A6C7 File Offset: 0x000088C7
	public float y
	{
		get
		{
			return this._y;
		}
		set
		{
			if (this._y == value)
			{
				return;
			}
			this._y = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000A6E8 File Offset: 0x000088E8
	// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000A6F0 File Offset: 0x000088F0
	public float scaleX
	{
		get
		{
			return this._scaleX;
		}
		set
		{
			if (this._scaleX == value)
			{
				return;
			}
			this._scaleX = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000A711 File Offset: 0x00008911
	// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000A719 File Offset: 0x00008919
	public float scaleY
	{
		get
		{
			return this._scaleY;
		}
		set
		{
			if (this._scaleY == value)
			{
				return;
			}
			this._scaleY = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000A73A File Offset: 0x0000893A
	// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000A742 File Offset: 0x00008942
	public float scale
	{
		get
		{
			return this.scaleX;
		}
		set
		{
			this.scaleX = value;
			this.scaleY = value;
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000A754 File Offset: 0x00008954
	public float worldScale
	{
		get
		{
			float num = 1f;
			for (FNode fnode = this; fnode != null; fnode = fnode.container)
			{
				num *= fnode.scale;
			}
			return num;
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000A77F File Offset: 0x0000897F
	// (set) Token: 0x060001B9 RID: 441 RVA: 0x0000A787 File Offset: 0x00008987
	public float rotation
	{
		get
		{
			return this._rotation;
		}
		set
		{
			if (this._rotation == value)
			{
				return;
			}
			this._rotation = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060001BA RID: 442 RVA: 0x0000A7A8 File Offset: 0x000089A8
	// (set) Token: 0x060001BB RID: 443 RVA: 0x0000A7B0 File Offset: 0x000089B0
	public Vector2 rotationOrigin
	{
		get
		{
			return this._rotationOrigin;
		}
		set
		{
			if (this._rotationOrigin == value)
			{
				return;
			}
			this._rotationOrigin = value;
			this._isMatrixDirty = true;
			this.NeedsRedraw = true;
		}
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060001BC RID: 444 RVA: 0x0000A7D6 File Offset: 0x000089D6
	public bool isMatrixDirty
	{
		get
		{
			return this._isMatrixDirty;
		}
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060001BD RID: 445 RVA: 0x0000A7DE File Offset: 0x000089DE
	public FContainer container
	{
		get
		{
			return this._container;
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060001BE RID: 446 RVA: 0x0000A7E6 File Offset: 0x000089E6
	public int depth
	{
		get
		{
			return this._depth;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060001BF RID: 447 RVA: 0x0000A7E6 File Offset: 0x000089E6
	public virtual int touchPriority
	{
		get
		{
			return this._depth;
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000A7EE File Offset: 0x000089EE
	public virtual FMatrix matrix
	{
		get
		{
			return this._matrix;
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000A7F6 File Offset: 0x000089F6
	public virtual FMatrix concatenatedMatrix
	{
		get
		{
			return this._concatenatedMatrix;
		}
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void HandleMatrixUpdated()
	{
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000A800 File Offset: 0x00008A00
	protected void CreateSpecialMatrices()
	{
		this._needsSpecialMatrices = true;
		this._inverseConcatenatedMatrix = new FMatrix();
		this._screenConcatenatedMatrix = new FMatrix();
		this._screenInverseConcatenatedMatrix = new FMatrix();
		if (this._isOnStage)
		{
			this._inverseConcatenatedMatrix.InvertAndCopyValues(this._concatenatedMatrix);
			this._screenConcatenatedMatrix.ConcatAndCopyValues(this._concatenatedMatrix, this._stage.screenConcatenatedMatrix);
			this._screenInverseConcatenatedMatrix.InvertAndCopyValues(this._screenConcatenatedMatrix);
			return;
		}
		global::Metro.Debug.LogWarning("Futile: Warning! You're probably trying to use GlobalToLocal/LocalToLocal with an object that isn't currently part of the display list", Array.Empty<object>());
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000A88B File Offset: 0x00008A8B
	public virtual FMatrix inverseConcatenatedMatrix
	{
		get
		{
			if (!this._needsSpecialMatrices)
			{
				this.CreateSpecialMatrices();
			}
			return this._inverseConcatenatedMatrix;
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000A8A1 File Offset: 0x00008AA1
	public virtual FMatrix screenConcatenatedMatrix
	{
		get
		{
			if (!this._needsSpecialMatrices)
			{
				this.CreateSpecialMatrices();
			}
			return this._screenConcatenatedMatrix;
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000A8B7 File Offset: 0x00008AB7
	public virtual FMatrix screenInverseConcatenatedMatrix
	{
		get
		{
			if (!this._needsSpecialMatrices)
			{
				this.CreateSpecialMatrices();
			}
			return this._screenInverseConcatenatedMatrix;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000A8CD File Offset: 0x00008ACD
	// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000A8D8 File Offset: 0x00008AD8
	public int alpha
	{
		get
		{
			return this._alpha;
		}
		set
		{
			int num = Math.Max(0, Math.Min(255, value));
			if (this._alpha != num)
			{
				this._alpha = num;
				this._isAlphaDirty = true;
				this.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000A915 File Offset: 0x00008B15
	public int concatenatedAlpha
	{
		get
		{
			return this._concatenatedAlpha;
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060001CA RID: 458 RVA: 0x0000A91D File Offset: 0x00008B1D
	// (set) Token: 0x060001CB RID: 459 RVA: 0x0000A925 File Offset: 0x00008B25
	public FStage stage
	{
		get
		{
			return this._stage;
		}
		set
		{
			this._stage = value;
		}
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000A930 File Offset: 0x00008B30
	public void RotateAroundPointRelative(Vector2 localPoint, float relativeDegrees)
	{
		FMatrix tempMatrix = FMatrix.tempMatrix;
		tempMatrix.ResetToIdentity();
		tempMatrix.SetScaleThenRotate(0f, 0f, this._scaleX, this._scaleY, this._rotation * -0.017453292f);
		Vector2 newTransformedVector = tempMatrix.GetNewTransformedVector(new Vector2(-localPoint.x, -localPoint.y));
		this._rotation += relativeDegrees;
		tempMatrix.ResetToIdentity();
		tempMatrix.SetScaleThenRotate(0f, 0f, this._scaleX, this._scaleY, this._rotation * -0.017453292f);
		Vector2 newTransformedVector2 = tempMatrix.GetNewTransformedVector(new Vector2(-localPoint.x, -localPoint.y));
		this._x += newTransformedVector2.x - newTransformedVector.x;
		this._y += newTransformedVector2.y - newTransformedVector.y;
		this._isMatrixDirty = true;
		this.NeedsRedraw = true;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000AA21 File Offset: 0x00008C21
	public void RotateAroundPointAbsolute(Vector2 localPoint, float absoluteDegrees)
	{
		this.RotateAroundPointRelative(localPoint, absoluteDegrees - this._rotation);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000AA34 File Offset: 0x00008C34
	public void ScaleAroundPointRelative(Vector2 localPoint, float relativeScaleX, float relativeScaleY)
	{
		FMatrix tempMatrix = FMatrix.tempMatrix;
		tempMatrix.ResetToIdentity();
		tempMatrix.SetScaleThenRotate(0f, 0f, relativeScaleX - 1f, relativeScaleY - 1f, this._rotation * -0.017453292f);
		Vector2 newTransformedVector = tempMatrix.GetNewTransformedVector(new Vector2(localPoint.x * this._scaleX, localPoint.y * this._scaleY));
		this._x += -newTransformedVector.x;
		this._y += -newTransformedVector.y;
		this._scaleX *= relativeScaleX;
		this._scaleY *= relativeScaleY;
		this._isMatrixDirty = true;
		this.NeedsRedraw = true;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000AAED File Offset: 0x00008CED
	public void ScaleAroundPointAbsolute(Vector2 localPoint, float absoluteScaleX, float absoluteScaleY)
	{
		this.ScaleAroundPointRelative(localPoint, absoluteScaleX / this._scaleX, absoluteScaleX / this._scaleY);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000AB06 File Offset: 0x00008D06
	public void SetPosition(float newX, float newY)
	{
		this.x = newX;
		this.y = newY;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000AB16 File Offset: 0x00008D16
	public void SetPosition(Vector2 newPosition)
	{
		this.x = newPosition.x;
		this.y = newPosition.y;
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000AB30 File Offset: 0x00008D30
	public Vector2 GetPosition()
	{
		return new Vector2(this._x, this._y);
	}

	// Token: 0x04000124 RID: 292
	public FNode previous;

	// Token: 0x04000125 RID: 293
	public FNode next;

	// Token: 0x04000126 RID: 294
	protected float _x;

	// Token: 0x04000127 RID: 295
	protected float _y;

	// Token: 0x04000128 RID: 296
	protected float _scaleX = 1f;

	// Token: 0x04000129 RID: 297
	protected float _scaleY = 1f;

	// Token: 0x0400012A RID: 298
	protected float _rotation;

	// Token: 0x0400012B RID: 299
	protected Vector2 _rotationOrigin;

	// Token: 0x0400012C RID: 300
	protected bool _isMatrixDirty;

	// Token: 0x0400012D RID: 301
	public bool _needsRedraw;

	// Token: 0x0400012E RID: 302
	protected FContainer _container;

	// Token: 0x0400012F RID: 303
	protected FMatrix _matrix;

	// Token: 0x04000130 RID: 304
	protected FMatrix _concatenatedMatrix;

	// Token: 0x04000131 RID: 305
	protected FMatrix _inverseConcatenatedMatrix;

	// Token: 0x04000132 RID: 306
	protected FMatrix _screenConcatenatedMatrix;

	// Token: 0x04000133 RID: 307
	protected FMatrix _screenInverseConcatenatedMatrix;

	// Token: 0x04000134 RID: 308
	protected bool _needsSpecialMatrices;

	// Token: 0x04000135 RID: 309
	protected int _alpha = 255;

	// Token: 0x04000136 RID: 310
	protected int _concatenatedAlpha = 255;

	// Token: 0x04000137 RID: 311
	protected bool _isAlphaDirty;

	// Token: 0x04000138 RID: 312
	protected bool _isOnStage;

	// Token: 0x04000139 RID: 313
	protected int _depth;

	// Token: 0x0400013A RID: 314
	protected FStage _stage;

	// Token: 0x0400013B RID: 315
	protected bool _isVisible = true;

	// Token: 0x0400013C RID: 316
	protected int _visibleAlpha = 255;

	// Token: 0x0400013D RID: 317
	public object data;

	// Token: 0x0400013E RID: 318
	private List<FNodeEnabler> _enablers;
}
