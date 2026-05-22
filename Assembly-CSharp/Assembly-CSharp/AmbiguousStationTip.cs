using System;
using UnityEngine;

// Token: 0x020001F0 RID: 496
public class AmbiguousStationTip : TouchTip
{
	// Token: 0x060016BF RID: 5823 RVA: 0x00089C9C File Offset: 0x00087E9C
	public AmbiguousStationTip(TipSystem tipSystem, Vector2 position, AnchoredMessage message)
		: base(tipSystem)
	{
		this.message = message;
		base.container.AddChild(message);
		CardinalDirection cardinalDirection = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(position), message.TextDirection, CardinalDirection.NONE, message);
		if (cardinalDirection == CardinalDirection.NONE)
		{
			message.ReduceFontSize();
			cardinalDirection = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(position), message.TextDirection, CardinalDirection.NONE, message);
		}
		message.Show(position, cardinalDirection, false);
		message.Update(tipSystem.Game);
		Profile.Instance.SetTipRequired(AmbiguousStationTip.Type, false);
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x00089D3C File Offset: 0x00087F3C
	public void Hide()
	{
		this.message.Hide(0.5f, null);
	}

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x060016C1 RID: 5825 RVA: 0x00089D4F File Offset: 0x00087F4F
	public static Type Type
	{
		get
		{
			return typeof(AmbiguousStationTip);
		}
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x00089D5B File Offset: 0x00087F5B
	public static AmbiguousStationTip Create(TipSystem tipSystem, Station ambiguousStation, AnchoredMessage message)
	{
		return new AmbiguousStationTip(tipSystem, ambiguousStation.Position, message);
	}

	// Token: 0x04000D8D RID: 3469
	private AnchoredMessage message;
}
