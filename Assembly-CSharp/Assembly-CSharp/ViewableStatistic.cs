using System;
using UI;
using UnityEngine;

// Token: 0x020001DB RID: 475
public class ViewableStatistic
{
	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x0600161A RID: 5658 RVA: 0x000864F3 File Offset: 0x000846F3
	// (set) Token: 0x0600161B RID: 5659 RVA: 0x000864FB File Offset: 0x000846FB
	public Statistic Statistic { get; private set; }

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x0600161C RID: 5660 RVA: 0x00086504 File Offset: 0x00084704
	// (set) Token: 0x0600161D RID: 5661 RVA: 0x0008650C File Offset: 0x0008470C
	public StatisticsCheckbox Checkbox { get; set; }

	// Token: 0x0600161E RID: 5662 RVA: 0x00086515 File Offset: 0x00084715
	public ViewableStatistic(Game game, StatisticsScreen screen, Statistic statistic)
	{
		this.game = game;
		this.screen = screen;
		this.Statistic = statistic;
		this.lineIndex = 0;
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00086539 File Offset: 0x00084739
	public StatisticsGraph BuildGraph(ButtonContext context, Rect dimensions)
	{
		this.graph = new StatisticsGraph(this.game, this.Statistic, context, dimensions);
		this.graph.isVisible = false;
		return this.graph;
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00086566 File Offset: 0x00084766
	public void ReleaseGraph()
	{
		if (this.graph != null)
		{
			this.graph.RemoveFromContainer();
			this.graph = null;
		}
	}

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x06001621 RID: 5665 RVA: 0x00086582 File Offset: 0x00084782
	// (set) Token: 0x06001622 RID: 5666 RVA: 0x00086599 File Offset: 0x00084799
	public bool Visible
	{
		get
		{
			return this.graph != null && this.graph.isVisible;
		}
		set
		{
			if (this.graph != null)
			{
				this.graph.isVisible = value;
				if (value)
				{
					this.graph.Show();
					return;
				}
				if (this.graph.IsSelected)
				{
					this.graph.IsSelected = false;
				}
			}
		}
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x000865D7 File Offset: 0x000847D7
	public void UpdateInput()
	{
		if (this.graph != null)
		{
			this.graph.UpdateInput();
		}
	}

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x06001624 RID: 5668 RVA: 0x000865EC File Offset: 0x000847EC
	// (set) Token: 0x06001625 RID: 5669 RVA: 0x000865F4 File Offset: 0x000847F4
	public int LineIndex
	{
		get
		{
			return this.lineIndex;
		}
		set
		{
			this.lineIndex = value;
			this.Checkbox.SetSelectedColor(this.Color);
			if (this.graph != null)
			{
				this.graph.Color = this.Color;
			}
		}
	}

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x06001626 RID: 5670 RVA: 0x00086627 File Offset: 0x00084827
	// (set) Token: 0x06001627 RID: 5671 RVA: 0x0008663E File Offset: 0x0008483E
	public bool IsSelected
	{
		get
		{
			return this.graph != null && this.graph.IsSelected;
		}
		set
		{
			if (this.graph != null)
			{
				this.graph.IsSelected = value;
			}
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00086654 File Offset: 0x00084854
	public void Toggle(Checkbox checkbox)
	{
		this.screen.SetStatisticVisibility(this.Statistic, checkbox.IsChecked);
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x0008666D File Offset: 0x0008486D
	public void HandleThemeChanged(Theme theme)
	{
		if (this.graph != null)
		{
			this.graph.HandleThemeChanged(theme);
		}
	}

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x0600162A RID: 5674 RVA: 0x00086683 File Offset: 0x00084883
	private Color32 Color
	{
		get
		{
			return this.screen.Theme.GetLineColor(this.lineIndex, false);
		}
	}

	// Token: 0x04000D27 RID: 3367
	private int lineIndex;

	// Token: 0x04000D28 RID: 3368
	private Game game;

	// Token: 0x04000D29 RID: 3369
	private StatisticsScreen screen;

	// Token: 0x04000D2A RID: 3370
	private StatisticsGraph graph;
}
