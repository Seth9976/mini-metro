using System;

// Token: 0x0200021F RID: 543
public class UnconnectedStationTip : TouchTip
{
	// Token: 0x17000685 RID: 1669
	// (get) Token: 0x060017CB RID: 6091 RVA: 0x0008F9B0 File Offset: 0x0008DBB0
	// (set) Token: 0x060017CC RID: 6092 RVA: 0x0008F9B8 File Offset: 0x0008DBB8
	public Station Station { get; private set; }

	// Token: 0x060017CD RID: 6093 RVA: 0x0008F9C4 File Offset: 0x0008DBC4
	public UnconnectedStationTip(TipSystem tipSystem, Station station, AnchoredMessage message)
		: base(tipSystem)
	{
		this.Station = station;
		this.message = message;
		base.container.AddChild(this.message);
		message.Anchor = station;
		CardinalDirection cardinalDirection = tipSystem.OptimalDirection(this.Station.Position, message.TextDirection, CardinalDirection.NONE, message);
		message.Show(this.Station.Position, cardinalDirection, false);
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x0008FA2B File Offset: 0x0008DC2B
	public void Hide()
	{
		this.message.Hide(0.5f, null);
	}

	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x060017CF RID: 6095 RVA: 0x0008FA3E File Offset: 0x0008DC3E
	public static Type Type
	{
		get
		{
			return typeof(UnconnectedStationTip);
		}
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x0008FA4C File Offset: 0x0008DC4C
	public static UnconnectedStationTip Create(TipSystem tipSystem, City city, AnchoredMessage message)
	{
		for (int i = 0; i < city.StationCount; i++)
		{
			Station station = city.GetStation(i);
			if (station.LineCount == 0)
			{
				return new UnconnectedStationTip(tipSystem, station, message);
			}
		}
		return null;
	}

	// Token: 0x04000E2E RID: 3630
	private AnchoredMessage message;
}
