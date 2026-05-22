using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001DC RID: 476
public class StatisticsScreen : PostGameScreen
{
	// Token: 0x0600162B RID: 5675 RVA: 0x0008669C File Offset: 0x0008489C
	public StatisticsScreen(Game game)
		: base(game)
	{
		float num = -(Futile.screen.halfWidth / Main.Instance.AspectScale);
		for (int i = 0; i < 11; i++)
		{
			this.statistics.Add(new ViewableStatistic(game, this, (Statistic)i));
		}
		for (int j = 0; j < 3; j++)
		{
			this.visibleStatistics[j] = -1;
		}
		Panel panel = new Panel(this.theme, -1f, true, null);
		for (int k = 0; k < this.statistics.Count; k++)
		{
			StatisticDefinition statisticDefinition = game.Statistics.GetStatisticDefinition((Statistic)k);
			if (statisticDefinition.IsVisible)
			{
				this.statistics[k].Checkbox = panel.AddStatisticsCheckbox(statisticDefinition.Label, false, new Checkbox.SignalDelegate(this.statistics[k].Toggle));
			}
		}
		panel.Build(1f, 0.5f);
		for (int l = 0; l < this.statistics.Count; l++)
		{
			if (game.Statistics.GetStatisticDefinition((Statistic)l).IsVisible)
			{
				StatisticsCheckbox checkbox = this.statistics[l].Checkbox;
				float xMax = checkbox.Dimensions.xMax;
				checkbox.SetPosition(panel.Dimensions.width - xMax, checkbox.GetPosition().y);
			}
		}
		float width = panel.Dimensions.width;
		float num2 = panel.Dimensions.width * AnimButton.MaximumScale - panel.Dimensions.width;
		num += width + num2;
		base.Frame.AddPanel(panel, new Vector2(num, 0f));
		num += num2;
		FPath fpath = new FPath(4, true);
		fpath.SetPoint(0, new Vector2(num - StatisticsScreen.dividerWidth * 0.5f, StatisticsScreen.dividerYMax));
		fpath.SetPoint(1, new Vector2(num + StatisticsScreen.dividerWidth * 0.5f, StatisticsScreen.dividerYMax));
		fpath.SetPoint(2, new Vector2(num + StatisticsScreen.dividerWidth * 0.5f, StatisticsScreen.dividerYMin));
		fpath.SetPoint(3, new Vector2(num - StatisticsScreen.dividerWidth * 0.5f, StatisticsScreen.dividerYMin));
		FGeo fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		this.divider = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
		this.divider.color = global::UI.Constants.BLACK.GetColor(base.Theme);
		this.divider.alpha = 192;
		base.Frame.AddChild(this.divider);
		this.graphXMin = num + StatisticsScreen.dividerWidth + num2 * 2f;
		this.graphXMax = Futile.screen.halfWidth / Main.Instance.AspectScale - num2 * 2f;
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x000869A0 File Offset: 0x00084BA0
	private void LineButtonSelected(LineButton button, bool isSelected)
	{
		int lineIndex = button.LineIndex;
		int num = -1;
		for (int i = 0; i < 3; i++)
		{
			if (this.visibleStatistics[i] != -1 && this.statistics[this.visibleStatistics[i]].LineIndex == lineIndex)
			{
				num = this.visibleStatistics[i];
				break;
			}
		}
		if (num != -1)
		{
			this.statistics[num].IsSelected = isSelected;
		}
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00086A0C File Offset: 0x00084C0C
	private void LineButtonDelete(LineButton button)
	{
		int lineIndex = button.LineIndex;
		ViewableStatistic viewableStatistic = this.statistics[0];
		for (int i = 0; i < 3; i++)
		{
			if (this.visibleStatistics[i] != -1 && this.statistics[this.visibleStatistics[i]].LineIndex == lineIndex)
			{
				viewableStatistic = this.statistics[this.visibleStatistics[i]];
				break;
			}
		}
		viewableStatistic.Checkbox.IsChecked = false;
		this.SetStatisticVisibility(viewableStatistic.Statistic, false);
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00086A90 File Offset: 0x00084C90
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.graphContext != null)
		{
			this.graphContext.Update();
		}
		for (int i = 0; i < 3; i++)
		{
			if (this.visibleStatistics[i] != -1 && this.statistics[this.visibleStatistics[i]].IsSelected)
			{
				this.statistics[this.visibleStatistics[i]].UpdateInput();
			}
		}
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x00086B00 File Offset: 0x00084D00
	public void SetStatisticVisibility(Statistic statistic, bool visible)
	{
		if (visible)
		{
			ViewableStatistic selectedStatistic = this.SelectedStatistic;
			if (selectedStatistic != null)
			{
				selectedStatistic.IsSelected = false;
			}
			int num = -1;
			for (int i = 0; i < this.statistics.Count; i++)
			{
				if (this.statistics[i].Statistic == statistic)
				{
					num = i;
					break;
				}
			}
			bool[] array = new bool[3];
			int num2 = -1;
			for (int j = 0; j < 3; j++)
			{
				if (this.visibleStatistics[j] == -1)
				{
					if (num2 == -1)
					{
						num2 = j;
					}
				}
				else
				{
					array[this.statistics[this.visibleStatistics[j]].LineIndex] = true;
				}
			}
			int num3 = 0;
			if (num2 == -1)
			{
				num3 = this.statistics[this.visibleStatistics[0]].LineIndex;
				this.statistics[this.visibleStatistics[0]].Visible = false;
				this.statistics[this.visibleStatistics[0]].Checkbox.IsChecked = false;
				for (int k = 0; k < 2; k++)
				{
					this.visibleStatistics[k] = this.visibleStatistics[k + 1];
				}
				num2 = 2;
			}
			else
			{
				for (int l = 0; l < 3; l++)
				{
					if (!array[l])
					{
						num3 = l;
						break;
					}
				}
			}
			this.visibleStatistics[num2] = num;
			this.statistics[num].Visible = true;
			this.statistics[num].LineIndex = num3;
			this.statistics[num].IsSelected = true;
			return;
		}
		for (int m = 0; m < 3; m++)
		{
			if (this.visibleStatistics[m] != -1 && this.statistics[this.visibleStatistics[m]].Statistic == statistic)
			{
				this.statistics[this.visibleStatistics[m]].Visible = false;
				this.visibleStatistics[m] = -1;
				return;
			}
		}
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x00086CE0 File Offset: 0x00084EE0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		for (int i = 0; i < this.visibleStatistics.Length; i++)
		{
			if (this.visibleStatistics[i] != -1)
			{
				ViewableStatistic viewableStatistic = this.statistics[this.visibleStatistics[i]];
				this.SetStatisticVisibility(viewableStatistic.Statistic, false);
				viewableStatistic.Checkbox.IsChecked = false;
				this.visibleStatistics[i] = -1;
			}
		}
		if (!this.areGraphsBuilt)
		{
			this.areGraphsBuilt = true;
			this.graphContext = new ButtonContext();
			Rect rect = Rect.MinMaxRect(0f, 0f, this.graphXMax - this.graphXMin, StatisticsScreen.graphYMax - StatisticsScreen.graphYMin);
			for (int j = 0; j < this.statistics.Count; j++)
			{
				StatisticsGraph statisticsGraph = this.statistics[j].BuildGraph(this.graphContext, rect);
				statisticsGraph.SetPosition(new Vector2(this.graphXMin, StatisticsScreen.graphYMin));
				base.Frame.AddChild(statisticsGraph);
			}
		}
		this.SetStatisticVisibility(this.statistics[0].Statistic, true);
		this.statistics[0].Checkbox.IsChecked = true;
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("Statistics", "Enter", "", -1);
		}
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x00086E38 File Offset: 0x00085038
	public void RebuildGraphs()
	{
		this.areGraphsBuilt = false;
		for (int i = 0; i < this.statistics.Count; i++)
		{
			this.statistics[i].ReleaseGraph();
		}
	}

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x06001632 RID: 5682 RVA: 0x00086E74 File Offset: 0x00085074
	private ViewableStatistic SelectedStatistic
	{
		get
		{
			for (int i = 0; i < 3; i++)
			{
				if (this.visibleStatistics[i] != -1)
				{
					ViewableStatistic viewableStatistic = this.statistics[this.visibleStatistics[i]];
					if (viewableStatistic.IsSelected)
					{
						return viewableStatistic;
					}
				}
			}
			return null;
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x00086EB8 File Offset: 0x000850B8
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.divider.color = global::UI.Constants.BLACK.GetColor(theme);
		for (int i = 0; i < this.statistics.Count; i++)
		{
			this.statistics[i].HandleThemeChanged(theme);
		}
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x00086F0A File Offset: 0x0008510A
	public override void HandleGameRestarted()
	{
		this.RebuildGraphs();
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x00086F0A File Offset: 0x0008510A
	public override void HandleGameModeChanged()
	{
		this.RebuildGraphs();
	}

	// Token: 0x04000D2B RID: 3371
	private ButtonContext graphContext;

	// Token: 0x04000D2C RID: 3372
	private List<ViewableStatistic> statistics = new List<ViewableStatistic>();

	// Token: 0x04000D2D RID: 3373
	private bool areGraphsBuilt;

	// Token: 0x04000D2E RID: 3374
	private const int NUM_VISIBLE_STATISTICS = 3;

	// Token: 0x04000D2F RID: 3375
	private int[] visibleStatistics = new int[3];

	// Token: 0x04000D30 RID: 3376
	private FGeoSprite divider;

	// Token: 0x04000D31 RID: 3377
	private static float dividerWidth = 2f;

	// Token: 0x04000D32 RID: 3378
	private static float dividerYMin = Futile.screen.height * 0.25f - Futile.screen.halfHeight;

	// Token: 0x04000D33 RID: 3379
	private static float dividerYMax = Futile.screen.height * 0.75f - Futile.screen.halfHeight;

	// Token: 0x04000D34 RID: 3380
	private float graphXMin;

	// Token: 0x04000D35 RID: 3381
	private float graphXMax;

	// Token: 0x04000D36 RID: 3382
	private static float graphYMin = Futile.screen.height * 0.225f - Futile.screen.halfHeight;

	// Token: 0x04000D37 RID: 3383
	private static float graphYMax = Futile.screen.height * 0.775f - Futile.screen.halfHeight;

	// Token: 0x04000D38 RID: 3384
	private const float ButtonHeight = -346f;
}
