using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000266 RID: 614
public class FAQBook : ILocalized
{
	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x06001ADB RID: 6875 RVA: 0x000B776D File Offset: 0x000B596D
	// (set) Token: 0x06001ADC RID: 6876 RVA: 0x000B7775 File Offset: 0x000B5975
	public int currentPageIndex { get; private set; }

	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x06001ADD RID: 6877 RVA: 0x000B777E File Offset: 0x000B597E
	// (set) Token: 0x06001ADE RID: 6878 RVA: 0x000B7786 File Offset: 0x000B5986
	public Panel CurrentPagePanel { get; private set; }

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x06001ADF RID: 6879 RVA: 0x000B778F File Offset: 0x000B598F
	public int TotalPageCount
	{
		get
		{
			return this.infoPages.Count;
		}
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000B779C File Offset: 0x000B599C
	public FAQBook(Game game, Theme theme)
	{
		this.game = game;
		this.theme = theme;
		this.exampler = new ExampleSystem(this.game);
		this.currentPageIndex = 0;
		this.exampler.LineBuilder.AllocateLines(new List<int> { 0 });
		this.game.LineBuilder.AllocateLines(new List<int> { 1, 2 });
		this.game.CanStationsOvercrowd = false;
		this.infoPages = new List<FAQBook.Page>
		{
			this.FAQIntroductionPageA(),
			this.FAQIntroductionPageB(),
			this.FAQBuildLinePage(),
			this.FAQExtendLinePage(),
			this.FAQMiddleEditPage(),
			this.FAQLoopPage(),
			this.FAQAssetsPage(),
			this.FAQOvercrowdingPage()
		};
		this.SetPagePanel(0);
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x000B78A0 File Offset: 0x000B5AA0
	public void ResetFAQ()
	{
		this.exampler.StopExample();
		this.game.LineBuilder.RemoveAllocatedLines(this.game.City, true);
		this.exampler.LineBuilder.RemoveAllocatedLines(this.game.City, true);
		this.game.CanStationsOvercrowd = false;
		this.game.City.GetStation(0).StopExpiryTimer();
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000B7912 File Offset: 0x000B5B12
	public Panel NextPage()
	{
		this.SetPagePanel((this.currentPageIndex + 1) % this.infoPages.Count);
		return this.CurrentPagePanel;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000B7934 File Offset: 0x000B5B34
	public Panel PreviousPage()
	{
		int num = ((this.currentPageIndex - 1 < 0) ? (this.infoPages.Count - 1) : (this.currentPageIndex - 1));
		this.SetPagePanel(num);
		return this.CurrentPagePanel;
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000B7971 File Offset: 0x000B5B71
	public Panel GetPanel(int i)
	{
		return this.infoPages[i].informationPanel;
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000B7984 File Offset: 0x000B5B84
	public void Update(TimeInterval time)
	{
		if (!this.exampler.Update(time) && !this.game.LineBuilder.IsBuilding)
		{
			if (this.hasNextAction)
			{
				this.nextAction.action();
				this.currentPageTimer = this.nextAction.delay;
				this.hasNextAction = false;
			}
			else if (this.currentPageTimer > 0f && !this.exampler.IsAnimating)
			{
				this.currentPageTimer -= time.Delta;
				FAQBook.Page page = this.infoPages[this.currentPageIndex];
				if (this.currentPageTimer < 0f && page.HasRepeatedActions())
				{
					FAQBook.PageAction pageAction = page.repeatPageActions[this.currentPageActionIndex];
					pageAction.action();
					this.currentPageTimer = pageAction.delay;
					this.currentPageActionIndex = (this.currentPageActionIndex + 1) % page.Count;
				}
			}
		}
		if (this.arrow != null && this.game.City.GetStation(0).PeepCount == 0)
		{
			this.arrow.Hide(0.45f, false);
		}
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000B7AB4 File Offset: 0x000B5CB4
	public void SetPagePanel(int index)
	{
		this.exampler.StopExample();
		this.infoPages[this.currentPageIndex].InvokePostAction();
		this.currentPageIndex = index;
		FAQBook.Page page = this.infoPages[this.currentPageIndex];
		this.nextAction = page.prerequisitePageAction;
		this.hasNextAction = true;
		this.currentPageTimer = page.prerequisitePageAction.delay;
		this.currentPageActionIndex = 0;
		if (this.CurrentPagePanel != null)
		{
			this.CurrentPagePanel.RemoveFromContainer();
		}
		this.CurrentPagePanel = page.informationPanel;
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000B7B48 File Offset: 0x000B5D48
	public void HandleThemeChanged(Theme theme)
	{
		this.theme = theme;
		this.exampler.HandleThemeChanged(theme);
		foreach (FAQBook.Page page in this.infoPages)
		{
			page.informationPanel.HandleThemeChanged(theme);
		}
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000B7BB4 File Offset: 0x000B5DB4
	public void HandleTransitionOut()
	{
		this.infoPages[this.currentPageIndex].InvokePostAction();
		this.game.LineBuilder.HandleTouchCanceled();
		for (int i = 0; i < this.game.City.StationCount; i++)
		{
			this.game.City.GetStation(i).HideHighlight(null, false);
		}
		if (this.arrow != null)
		{
			this.arrow.Hide(0.45f, true);
		}
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000B7C38 File Offset: 0x000B5E38
	public void HandleLocaleChanged(Locale newLocale)
	{
		this.infoPages = new List<FAQBook.Page>
		{
			this.FAQIntroductionPageA(),
			this.FAQIntroductionPageB(),
			this.FAQBuildLinePage(),
			this.FAQExtendLinePage(),
			this.FAQMiddleEditPage(),
			this.FAQLoopPage(),
			this.FAQAssetsPage(),
			this.FAQOvercrowdingPage()
		};
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000B7CB0 File Offset: 0x000B5EB0
	private Panel FAQIntroductionPanelA()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_INTRO_A, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_INTRO_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_INTRO_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000B7D48 File Offset: 0x000B5F48
	private Panel FAQIntroductionPanelB()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_INTRO_B, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_INTRO_C, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_INTRO_D, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000B7DE0 File Offset: 0x000B5FE0
	private FAQBook.Page FAQIntroductionPageA()
	{
		Station startStation = this.game.City.GetStation(0);
		Station endStation = this.game.City.GetStation(2);
		this.arrow = new AnchoredArrow(this.theme, 1);
		Main.Instance.Scene.OverlayStage.AddChild(this.arrow);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				if (startStation.PeepCount == 0)
				{
					PeepSpawn peepSpawn = new PeepSpawn(this.game.City, endStation.Type, Mathf.CeilToInt(this.game.City.Clock.GetAbsoluteHour(0f)) + 2);
					peepSpawn.IsForced = true;
					peepSpawn.IsComplaintForced = false;
					startStation.AddPeepSpawn(peepSpawn);
					this.arrow.Enable();
				}
			}, 3f),
			new FAQBook.PageAction(delegate
			{
				Peep peep = startStation.GetPeep(0);
				if (peep != null && peep.Type == endStation.Type)
				{
					Vector2 vector = this.game.City.CityLayer.LocalToGlobal(startStation.PeepContainerPosition);
					Vector2 vector2 = this.game.City.CityLayer.LocalToGlobal(endStation.Position);
					this.arrow.Show(vector, vector2);
				}
			}, 5f),
			new FAQBook.PageAction(delegate
			{
				this.arrow.Hide(0.45f, false);
			}, 2f)
		};
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.game.IsAutoPassengerSpawningEnabled = false;
			this.RemoveExamplerLines();
			this.RemoveAllPeeps();
		}, 0.1f);
		Action action = delegate
		{
			float num = (Profile.Instance.IsSkippingTransitions ? 0f : 0.1f);
			this.arrow.Hide(num, false);
			this.game.IsAutoPassengerSpawningEnabled = true;
		};
		return new FAQBook.Page(this.FAQIntroductionPanelA(), pageAction, list, action);
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x000B7EE4 File Offset: 0x000B60E4
	private FAQBook.Page FAQIntroductionPageB()
	{
		Station startStation = this.game.City.GetStation(0);
		Station endStation = this.game.City.GetStation(2);
		List<Vector2> path = new List<Vector2> { startStation.Position + Vector2.down * 20f + Vector2.right * 10f };
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
			this.exampler.ShowLineCreationExample(startStation, endStation, false, path);
		}, 1f);
		return new FAQBook.Page(this.FAQIntroductionPanelB(), pageAction, new List<FAQBook.PageAction>(), null);
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000B7F9C File Offset: 0x000B619C
	private Panel FAQBuildLinePanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_BUILD_LINE, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_BUILD_LINE_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_BUILD_LINE_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000B8034 File Offset: 0x000B6234
	private FAQBook.Page FAQBuildLinePage()
	{
		Station startStation = this.game.City.GetStation(0);
		Station endStation = this.game.City.GetStation(1);
		Spline spline = new Spline(Spline.Type.Casteljau, false);
		spline.AddControlPoint(startStation.Position);
		spline.AddControlPoint(startStation.Position + Vector2.down * 5f);
		Vector2 vector = (endStation.Position - startStation.Position) * 0.5f;
		Vector2 vector2 = vector + startStation.Position;
		vector2 += new Vector2(vector.y, -vector.x);
		spline.AddControlPoint(vector2);
		spline.AddControlPoint(endStation.Position);
		spline.AddControlPoint(endStation.Position + Vector2.down * 5f);
		List<Vector2> path = new List<Vector2>
		{
			spline.GetPointAt(0.1f),
			spline.GetPointAt(0.2f),
			spline.GetPointAt(0.3f),
			spline.GetPointAt(0.4f),
			spline.GetPointAt(0.5f),
			spline.GetPointAt(0.6f),
			spline.GetPointAt(0.7f),
			spline.GetPointAt(0.8f),
			spline.GetPointAt(0.9f)
		};
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				this.exampler.ShowLineCreationExample(startStation, endStation, true, path);
			}, 6f),
			new FAQBook.PageAction(delegate
			{
				this.exampler.ShowStationRemoveExample(null, true);
			}, 2f)
		};
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
		}, 1f);
		return new FAQBook.Page(this.FAQBuildLinePanel(), pageAction, list, null);
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000B8254 File Offset: 0x000B6454
	private Panel FAQExtendLinePanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_EXTEND_LINE, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_EXTEND_LINE_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_EXTEND_LINE_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000B82EC File Offset: 0x000B64EC
	private FAQBook.Page FAQExtendLinePage()
	{
		Station startStation = this.game.City.GetStation(0);
		Station endStation = this.game.City.GetStation(1);
		Station extendStation = this.game.City.GetStation(2);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				Line firstValidLine = this.exampler.GetFirstValidLine();
				this.exampler.ShowLineExtendExample(firstValidLine.GetTerminator(1), extendStation, true);
			}, 1f),
			new FAQBook.PageAction(delegate
			{
				this.exampler.ShowStationRemoveExample(null, true);
			}, 1f)
		};
		List<Vector2> path = this.BendPathForStations(startStation, endStation);
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
			this.exampler.ShowLineCreationExample(startStation, endStation, false, path);
		}, 1f);
		return new FAQBook.Page(this.FAQExtendLinePanel(), pageAction, list, null);
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000B83C8 File Offset: 0x000B65C8
	private Panel FAQMiddleEditPanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_MIDDLE_EDIT, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_MIDDLE_EDIT_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_MIDDLE_EDIT_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000B8460 File Offset: 0x000B6660
	private FAQBook.Page FAQMiddleEditPage()
	{
		Station startStation = this.game.City.GetStation(2);
		Station endStation = this.game.City.GetStation(1);
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
			this.exampler.ShowLineCreationExample(startStation, endStation, false, null);
		}, 1f);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				Line firstValidLine = this.exampler.GetFirstValidLine();
				this.exampler.ShowMiddleEditRemoveExample(firstValidLine, true);
			}, 4f),
			new FAQBook.PageAction(delegate
			{
				this.exampler.ShowMiddleEditExample(true);
			}, 4f)
		};
		return new FAQBook.Page(this.FAQMiddleEditPanel(), pageAction, list, null);
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000B850C File Offset: 0x000B670C
	private Panel FAQLoopPanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_LOOP, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_LOOP_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_LOOP_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000B85A4 File Offset: 0x000B67A4
	private FAQBook.Page FAQLoopPage()
	{
		Station stationOne = this.game.City.GetStation(0);
		Station stationTwo = this.game.City.GetStation(1);
		Station stationThree = this.game.City.GetStation(2);
		List<Vector2> path = this.BendPathForStations(stationOne, stationTwo);
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
			this.exampler.ConnectStations(new List<Station> { stationOne, stationTwo, stationThree }, new List<List<Vector2>>
			{
				path,
				new List<Vector2>()
			});
		}, 1f);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				Line firstValidLine = this.exampler.GetFirstValidLine();
				this.exampler.ShowLineExtendExample(firstValidLine.GetTerminator(0), stationThree, true);
			}, 4f),
			new FAQBook.PageAction(delegate
			{
				Line firstValidLine2 = this.exampler.GetFirstValidLine();
				this.exampler.ShowLoopUndoExample(firstValidLine2, true);
			}, 5f)
		};
		return new FAQBook.Page(this.FAQLoopPanel(), pageAction, list, null);
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000B8680 File Offset: 0x000B6880
	private Panel FAQAssetsPanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_ASSETS, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_CROSSING_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_CROSSING_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000B8718 File Offset: 0x000B6918
	private FAQBook.Page FAQAssetsPage()
	{
		Station stationOne = this.game.City.GetStation(0);
		Station stationTwo = this.game.City.GetStation(1);
		Station stationThree = this.game.City.GetStation(3);
		List<Vector2> path = this.BendPathForStations(stationOne, stationTwo);
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.RemoveExamplerLines();
			this.exampler.ShowLineCreationExample(stationOne, stationTwo, false, path);
		}, 1f);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				Line firstValidLine = this.exampler.GetFirstValidLine();
				this.exampler.ShowLineExtendExample(firstValidLine.GetTerminator(1), stationThree, true);
			}, 4f),
			new FAQBook.PageAction(delegate
			{
				this.exampler.ShowStationRemoveExample(null, true);
			}, 1f)
		};
		return new FAQBook.Page(this.FAQAssetsPanel(), pageAction, list, null);
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000B87F4 File Offset: 0x000B69F4
	private Panel FAQOvercrowdingPanel()
	{
		Panel panel = new Panel(this.theme, 430f, false, null);
		this.AddParagraph(panel, StringId.FAQ_TITLE_OVERCROWDING, FAQBook.TitleFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_OVERCROWDING_A, FAQBook.MessageFont);
		panel.AddWhitespace(20f);
		this.AddParagraph(panel, StringId.FAQ_OVERCROWDING_B, FAQBook.MessageFont);
		panel.Build(0.5f, 0.5f);
		return panel;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000B888C File Offset: 0x000B6A8C
	private FAQBook.Page FAQOvercrowdingPage()
	{
		Station gameOverStation = this.game.City.GetStation(0);
		FAQBook.PageAction pageAction = new FAQBook.PageAction(delegate
		{
			this.game.CanStationsOvercrowd = true;
			for (int i = 1; i < this.game.City.StationCount; i++)
			{
				this.game.City.GetStation(i).AreSpawnsSuppressed = true;
			}
		}, 1f);
		List<FAQBook.PageAction> list = new List<FAQBook.PageAction>
		{
			new FAQBook.PageAction(delegate
			{
				gameOverStation.AddRandomPeep(false);
			}, 0.5f)
		};
		Action action = delegate
		{
			this.game.CanStationsOvercrowd = false;
			this.RemoveAllPeeps();
		};
		return new FAQBook.Page(this.FAQOvercrowdingPanel(), pageAction, list, action);
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000B8914 File Offset: 0x000B6B14
	private void AddParagraph(Panel panel, StringKey stringId, global::Font font)
	{
		Label label = panel.AddParagraph(stringId, font, TextJustification.Left, 4f, 4f, 1);
		if (label.GetDirection() == TextDirection.LEFT_TO_RIGHT)
		{
			label.anchorX = 0f;
			return;
		}
		label.anchorX = 1f;
		label.SetPosition(new Vector2(panel.Dimensions.width, label.GetPosition().y));
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000B8979 File Offset: 0x000B6B79
	private void MothballExamplerLines()
	{
		this.exampler.LineBuilder.RemoveAllocatedLines(this.game.City, false);
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000B8997 File Offset: 0x000B6B97
	private void RemoveExamplerLines()
	{
		this.exampler.LineBuilder.RemoveAllocatedLines(this.game.City, true);
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000B89B8 File Offset: 0x000B6BB8
	private void RemoveAllPeeps()
	{
		for (int i = 0; i < this.game.City.StationCount; i++)
		{
			Station station = this.game.City.GetStation(i);
			station.AreSpawnsSuppressed = false;
			while (station.PeepCount > 0)
			{
				station.RemovePeep(station.GetPeep(0));
			}
		}
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x000B8A14 File Offset: 0x000B6C14
	private List<Vector2> BendPathForStations(Station start, Station end)
	{
		Vector2 position = start.Position;
		Vector2 position2 = end.Position;
		return new List<Vector2>
		{
			new Vector2(position2.x, position.y - 50f),
			new Vector2(position2.x, position.y)
		};
	}

	// Token: 0x04001275 RID: 4725
	private List<FAQBook.Page> infoPages;

	// Token: 0x04001276 RID: 4726
	private float currentPageTimer;

	// Token: 0x04001278 RID: 4728
	private int currentPageActionIndex;

	// Token: 0x04001279 RID: 4729
	private FAQBook.PageAction nextAction;

	// Token: 0x0400127A RID: 4730
	private bool hasNextAction;

	// Token: 0x0400127B RID: 4731
	private ExampleSystem exampler;

	// Token: 0x0400127C RID: 4732
	private Game game;

	// Token: 0x0400127D RID: 4733
	private Theme theme;

	// Token: 0x0400127E RID: 4734
	private AnchoredArrow arrow;

	// Token: 0x0400127F RID: 4735
	public const float PANEL_WIDTH = 430f;

	// Token: 0x04001281 RID: 4737
	private static DeviceVariable<global::Font> MessageFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica22
	});

	// Token: 0x04001282 RID: 4738
	private static DeviceVariable<global::Font> TitleFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18Bold,
		FontDatabase.Helvetica24Bold
	});

	// Token: 0x02000267 RID: 615
	private struct Page
	{
		// Token: 0x06001B00 RID: 6912 RVA: 0x000B8AB5 File Offset: 0x000B6CB5
		public Page(Panel p, FAQBook.PageAction ppr, List<FAQBook.PageAction> rpas, Action postAction = null)
		{
			this.informationPanel = p;
			this.prerequisitePageAction = ppr;
			this.repeatPageActions = rpas;
			this.postAction = postAction;
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x000B8AD4 File Offset: 0x000B6CD4
		public bool HasRepeatedActions()
		{
			return this.repeatPageActions != null && this.repeatPageActions.Count > 0;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000B8AEE File Offset: 0x000B6CEE
		public void InvokePostAction()
		{
			if (this.postAction != null)
			{
				this.postAction();
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000B8B03 File Offset: 0x000B6D03
		public int Count
		{
			get
			{
				return this.repeatPageActions.Count;
			}
		}

		// Token: 0x04001283 RID: 4739
		public Panel informationPanel;

		// Token: 0x04001284 RID: 4740
		public FAQBook.PageAction prerequisitePageAction;

		// Token: 0x04001285 RID: 4741
		public List<FAQBook.PageAction> repeatPageActions;

		// Token: 0x04001286 RID: 4742
		public Action postAction;
	}

	// Token: 0x02000268 RID: 616
	private struct PageAction
	{
		// Token: 0x06001B04 RID: 6916 RVA: 0x000B8B10 File Offset: 0x000B6D10
		public PageAction(Action a, float d)
		{
			this.action = a;
			this.delay = d;
		}

		// Token: 0x04001287 RID: 4743
		public Action action;

		// Token: 0x04001288 RID: 4744
		public float delay;
	}
}
