using System;
using System.Collections.Generic;

// Token: 0x020001E9 RID: 489
public class StatisticDefinition
{
	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x0600167F RID: 5759 RVA: 0x00088B9F File Offset: 0x00086D9F
	// (set) Token: 0x06001680 RID: 5760 RVA: 0x00088BA7 File Offset: 0x00086DA7
	public bool IsVisible { get; private set; }

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06001681 RID: 5761 RVA: 0x00088BB0 File Offset: 0x00086DB0
	// (set) Token: 0x06001682 RID: 5762 RVA: 0x00088BB8 File Offset: 0x00086DB8
	public StringId Label { get; private set; }

	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06001683 RID: 5763 RVA: 0x00088BC1 File Offset: 0x00086DC1
	// (set) Token: 0x06001684 RID: 5764 RVA: 0x00088BC9 File Offset: 0x00086DC9
	public StringId Descriptor { get; private set; }

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06001685 RID: 5765 RVA: 0x00088BD2 File Offset: 0x00086DD2
	// (set) Token: 0x06001686 RID: 5766 RVA: 0x00088BDA File Offset: 0x00086DDA
	public int DecimalPlaces { get; private set; }

	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06001687 RID: 5767 RVA: 0x00088BE3 File Offset: 0x00086DE3
	// (set) Token: 0x06001688 RID: 5768 RVA: 0x00088BEB File Offset: 0x00086DEB
	public int SmoothingSize { get; private set; }

	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06001689 RID: 5769 RVA: 0x00088BF4 File Offset: 0x00086DF4
	// (set) Token: 0x0600168A RID: 5770 RVA: 0x00088BFC File Offset: 0x00086DFC
	public AggregationType AggregationType { get; private set; }

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x0600168B RID: 5771 RVA: 0x00088C05 File Offset: 0x00086E05
	// (set) Token: 0x0600168C RID: 5772 RVA: 0x00088C0D File Offset: 0x00086E0D
	public Unit Unit { get; private set; }

	// Token: 0x0600168D RID: 5773 RVA: 0x00088C18 File Offset: 0x00086E18
	public StatisticDefinition(bool visible, StringId label, StringId descriptor, int decimalPlaces = 2, int smoothingSize = 3, AggregationType aggregationType = AggregationType.AVERAGE, Unit unit = Unit.OTHER)
	{
		this.IsVisible = visible;
		this.Label = label;
		this.Descriptor = descriptor;
		this.DecimalPlaces = decimalPlaces;
		this.SmoothingSize = smoothingSize;
		this.AggregationType = aggregationType;
		this.Unit = unit;
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x00088C6B File Offset: 0x00086E6B
	public void ShareAxisWithStatistic(Statistic statistic)
	{
		this.sharedAxes.Add(statistic);
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x00088C79 File Offset: 0x00086E79
	public bool DoesShareAxisWithStatistic(Statistic statistic)
	{
		return this.sharedAxes.Contains(statistic);
	}

	// Token: 0x04000D70 RID: 3440
	private List<Statistic> sharedAxes = new List<Statistic>();
}
