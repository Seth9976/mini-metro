using System;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class FPNodeLink : MonoBehaviour
{
	// Token: 0x06000274 RID: 628 RVA: 0x0000CE6B File Offset: 0x0000B06B
	public void Init(FNode node, bool shouldLinkRotation)
	{
		this._node = node;
		this._shouldLinkRotation = shouldLinkRotation;
		this.Update();
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000CE84 File Offset: 0x0000B084
	public void Update()
	{
		if (this._node == null)
		{
			Debug.Log("_node is null for GameObject: " + base.gameObject.name);
		}
		if (this._shouldUseLocalPosition)
		{
			this._node.x = base.gameObject.transform.localPosition.x * FPhysics.METERS_TO_POINTS;
			this._node.y = base.gameObject.transform.localPosition.y * FPhysics.METERS_TO_POINTS;
		}
		else
		{
			this._node.x = base.gameObject.transform.position.x * FPhysics.METERS_TO_POINTS;
			this._node.y = base.gameObject.transform.position.y * FPhysics.METERS_TO_POINTS;
		}
		if (this._shouldLinkRotation)
		{
			this._node.rotation = -base.gameObject.transform.rotation.eulerAngles.z;
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000276 RID: 630 RVA: 0x0000CF86 File Offset: 0x0000B186
	public FNode node
	{
		get
		{
			return this._node;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000277 RID: 631 RVA: 0x0000CF8E File Offset: 0x0000B18E
	// (set) Token: 0x06000278 RID: 632 RVA: 0x0000CF96 File Offset: 0x0000B196
	public bool shouldLinkRotation
	{
		get
		{
			return this._shouldLinkRotation;
		}
		set
		{
			if (this._shouldLinkRotation != value)
			{
				this._shouldLinkRotation = value;
				if (this._shouldLinkRotation)
				{
					this.Update();
				}
			}
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x06000279 RID: 633 RVA: 0x0000CFB6 File Offset: 0x0000B1B6
	// (set) Token: 0x0600027A RID: 634 RVA: 0x0000CFBE File Offset: 0x0000B1BE
	public bool shouldUseLocalPosition
	{
		get
		{
			return this._shouldUseLocalPosition;
		}
		set
		{
			if (this._shouldUseLocalPosition != value)
			{
				this._shouldUseLocalPosition = value;
				if (this._shouldUseLocalPosition)
				{
					this.Update();
				}
			}
		}
	}

	// Token: 0x04000180 RID: 384
	private FNode _node;

	// Token: 0x04000181 RID: 385
	private bool _shouldLinkRotation;

	// Token: 0x04000182 RID: 386
	private bool _shouldUseLocalPosition;
}
