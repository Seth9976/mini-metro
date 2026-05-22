using System;
using Metro;

// Token: 0x02000033 RID: 51
public class FContainer : FNode
{
	// Token: 0x0600013E RID: 318 RVA: 0x00008C44 File Offset: 0x00006E44
	public override void ReserveFacets()
	{
		for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
		{
			fnode.ReserveFacets();
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00008C6C File Offset: 0x00006E6C
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		this._needsRedraw = false;
		bool isMatrixDirty = this._isMatrixDirty;
		bool isAlphaDirty = this._isAlphaDirty;
		this.UpdateDepthMatrixAlpha(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
		{
			fnode.Redraw(shouldForceDirty || isMatrixDirty, shouldUpdateDepth, shouldUpdateAlpha || isAlphaDirty);
		}
	}

	// Token: 0x1700002F RID: 47
	// (set) Token: 0x06000140 RID: 320 RVA: 0x00008CC0 File Offset: 0x00006EC0
	public override bool NeedsRedraw
	{
		set
		{
			if (value)
			{
				this._needsRedraw = true;
				FNode fnode = base.container;
				while (fnode != null && !fnode._needsRedraw)
				{
					fnode._needsRedraw = true;
					fnode = fnode.container;
				}
				for (FNode fnode2 = this._firstChild; fnode2 != null; fnode2 = fnode2.next)
				{
					fnode2.NeedsRedraw = true;
				}
			}
		}
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00008D14 File Offset: 0x00006F14
	public override void HandleAddedToStage()
	{
		if (!this._isOnStage)
		{
			base.HandleAddedToStage();
			for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
			{
				fnode.stage = this._stage;
				fnode.HandleAddedToStage();
			}
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00008D54 File Offset: 0x00006F54
	public override void HandleRemovedFromStage()
	{
		if (this._isOnStage)
		{
			base.HandleRemovedFromStage();
			for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
			{
				fnode.HandleRemovedFromStage();
				fnode.stage = null;
			}
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00008D90 File Offset: 0x00006F90
	public virtual void AddChild(FNode node)
	{
		if (node.container == this)
		{
			if (this._lastChild == node)
			{
				return;
			}
			FNode previous = node.previous;
			FNode next = node.next;
			if (previous != null)
			{
				previous.next = next;
			}
			if (next != null)
			{
				next.previous = previous;
			}
			if (this._firstChild == node)
			{
				Debug.Assert(previous == null);
				this._firstChild = next;
			}
		}
		else
		{
			node.HandleAddedToContainer(this);
		}
		if (this._lastChild != null)
		{
			this._lastChild.next = node;
			node.previous = this._lastChild;
			this._lastChild = node;
		}
		else
		{
			node.previous = null;
			this._firstChild = node;
			this._lastChild = node;
		}
		node.next = null;
		if (this._isOnStage && node.stage != this._stage)
		{
			node.stage = this._stage;
			node.HandleAddedToStage();
		}
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00008E64 File Offset: 0x00007064
	public void AddChildAtStart(FNode node)
	{
		if (node.container == this)
		{
			if (this._firstChild == node)
			{
				return;
			}
			FNode previous = node.previous;
			FNode next = node.next;
			if (previous != null)
			{
				previous.next = next;
			}
			if (next != null)
			{
				next.previous = previous;
			}
			if (this._lastChild == node)
			{
				Debug.Assert(next == null);
				this._lastChild = previous;
			}
		}
		else
		{
			node.HandleAddedToContainer(this);
		}
		if (this._firstChild != null)
		{
			this._firstChild.previous = node;
			node.next = this._firstChild;
			this._firstChild = node;
		}
		else
		{
			node.next = null;
			this._firstChild = node;
			this._lastChild = node;
		}
		node.previous = null;
		if (this._isOnStage && node.stage != this._stage)
		{
			node.stage = this._stage;
			node.HandleAddedToStage();
		}
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00008F38 File Offset: 0x00007138
	public void RemoveChild(FNode node)
	{
		if (node.container != this)
		{
			return;
		}
		node.HandleRemovedFromContainer();
		if (this._isOnStage)
		{
			node.HandleRemovedFromStage();
			node.stage = null;
		}
		FNode previous = node.previous;
		FNode next = node.next;
		if (previous != null)
		{
			previous.next = next;
		}
		if (next != null)
		{
			next.previous = previous;
		}
		if (this._firstChild == node)
		{
			this._firstChild = next;
		}
		if (this._lastChild == node)
		{
			this._lastChild = previous;
		}
		node.previous = null;
		node.next = null;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00008FBC File Offset: 0x000071BC
	public void RemoveAllChildren()
	{
		FNode next;
		for (FNode fnode = this._firstChild; fnode != null; fnode = next)
		{
			next = fnode.next;
			fnode.HandleRemovedFromContainer();
			if (this._isOnStage)
			{
				fnode.HandleRemovedFromStage();
				fnode.stage = null;
			}
			fnode.previous = null;
			fnode.next = null;
		}
		this._firstChild = null;
		this._lastChild = null;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00009018 File Offset: 0x00007218
	public int GetChildCount()
	{
		int num = 0;
		for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
		{
			num++;
		}
		return num;
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00009040 File Offset: 0x00007240
	public FNode GetChildAt(int childIndex)
	{
		for (FNode fnode = this._firstChild; fnode != null; fnode = fnode.next)
		{
			if (childIndex == 0)
			{
				return fnode;
			}
			childIndex--;
		}
		return null;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000906C File Offset: 0x0000726C
	public void DirtyHierarchy()
	{
		for (FContainer fcontainer = this; fcontainer != null; fcontainer = fcontainer.container)
		{
			fcontainer._isMatrixDirty = true;
		}
	}

	// Token: 0x04000101 RID: 257
	protected FNode _firstChild;

	// Token: 0x04000102 RID: 258
	protected FNode _lastChild;
}
