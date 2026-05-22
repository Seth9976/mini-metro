using System;
using UnityEngine;

// Token: 0x02000216 RID: 534
public class SandboxEditButtonTip : TouchTip
{
	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x06001757 RID: 5975 RVA: 0x0008CB25 File Offset: 0x0008AD25
	// (set) Token: 0x06001758 RID: 5976 RVA: 0x0008CB2D File Offset: 0x0008AD2D
	public Station Station { get; private set; }

	// Token: 0x06001759 RID: 5977 RVA: 0x0008CB38 File Offset: 0x0008AD38
	public SandboxEditButtonTip(TipSystem tipSystem, Game game, AnchoredMessage message)
		: base(tipSystem)
	{
		this.message = message;
		base.container.AddChild(this.message);
		Vector2 sandboxEditButtonTipPosition = game.HudScreen.SandboxEditButtonTipPosition;
		this.message.Show(sandboxEditButtonTipPosition, CardinalDirection.NORTHEAST, true);
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x0008CB7E File Offset: 0x0008AD7E
	public void Hide()
	{
		this.message.Hide(0.5f, null);
	}

	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x0600175B RID: 5979 RVA: 0x0008CB91 File Offset: 0x0008AD91
	public static Type Type
	{
		get
		{
			return typeof(SandboxEditButtonTip);
		}
	}

	// Token: 0x04000DD2 RID: 3538
	private AnchoredMessage message;
}
