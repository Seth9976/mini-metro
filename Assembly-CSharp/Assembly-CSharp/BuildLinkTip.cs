using System;
using System.Collections.Generic;

// Token: 0x020001F4 RID: 500
public class BuildLinkTip : TouchTip
{
	// Token: 0x060016D1 RID: 5841 RVA: 0x0008A01F File Offset: 0x0008821F
	public BuildLinkTip(TipSystem tipSystem, Station start, Station end)
		: base(tipSystem)
	{
		base.DoDrag(start.Position, end.Position, null, false, null, null, null);
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x0008A040 File Offset: 0x00088240
	public BuildLinkTip(TipSystem tipSystem, Station start, Station end, Pair<AnchoredMessage, AnchoredMessage> textTips)
		: base(tipSystem)
	{
		BuildLinkTip <>4__this = this;
		if (!RXMath.Approximately(textTips.First.GetPosition(), start.Position))
		{
			textTips.First.Hide(0.3f, null);
		}
		if (!RXMath.Approximately(textTips.Second.GetPosition(), end.Position))
		{
			textTips.Second.Hide(0.3f, null);
		}
		Action action = null;
		Action action2 = null;
		CardinalDirection firstDirection = tipSystem.OptimalDirection(start.Position, textTips.First.TextDirection, CardinalDirection.NONE, textTips.First);
		CardinalDirection secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), CardinalDirection.NONE, textTips.Second);
		bool flag = tipSystem.TipPairIsValid(textTips.First, start.Position, firstDirection, textTips.Second, end.Position, secondDirection);
		if (!flag)
		{
			textTips.First.ReduceFontSize();
			textTips.Second.ReduceFontSize();
			firstDirection = tipSystem.OptimalDirection(start.Position, textTips.First.TextDirection, CardinalDirection.NONE, textTips.First);
			secondDirection = tipSystem.OptimalDirection(end.Position, Direction.Opposite(firstDirection), CardinalDirection.NONE, textTips.Second);
			flag = tipSystem.TipPairIsValid(textTips.First, start.Position, firstDirection, textTips.Second, end.Position, secondDirection);
		}
		if (!flag)
		{
			textTips.First.Hide(0.3f, null);
			textTips.Second.Hide(0.3f, null);
		}
		else
		{
			action = delegate
			{
				<>4__this.container.AddChild(textTips.First);
				textTips.First.Anchor = start;
				textTips.First.Show(start.Position, firstDirection, false);
			};
			action2 = delegate
			{
				<>4__this.container.AddChild(textTips.Second);
				textTips.Second.Anchor = end;
				textTips.Second.Show(end.Position, secondDirection, false);
			};
		}
		base.DoDrag(start.Position, end.Position, null, false, action, action2, null);
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x0008A2BD File Offset: 0x000884BD
	public override void HandleLineAdded(Line line)
	{
		this.Release();
	}

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x060016D4 RID: 5844 RVA: 0x0008A2C5 File Offset: 0x000884C5
	public static Type Type
	{
		get
		{
			return typeof(BuildLinkTip);
		}
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x0008A2D4 File Offset: 0x000884D4
	public static BuildLinkTip Create(TipSystem tipSystem, City city, Pair<AnchoredMessage, AnchoredMessage> textTips = null)
	{
		for (int i = 0; i < city.StationCount; i++)
		{
			Station station = city.GetStation(i);
			if (station.PeepCount > 0)
			{
				foreach (StationType stationType in station.PeepTypes)
				{
					List<Station> stationsOfType = city.GetStationsOfType(stationType);
					if (stationsOfType != null && stationsOfType.Count != 0)
					{
						if (textTips == null)
						{
							return new BuildLinkTip(tipSystem, station, stationsOfType[0]);
						}
						return new BuildLinkTip(tipSystem, station, stationsOfType[0], textTips);
					}
				}
			}
		}
		if (textTips != null)
		{
			textTips.First.Hide(0.45f, null);
			textTips.Second.Hide(0.45f, null);
		}
		return null;
	}
}
