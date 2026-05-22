using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200021C RID: 540
public class TipSystem
{
	// Token: 0x1700067E RID: 1662
	// (get) Token: 0x06001779 RID: 6009 RVA: 0x0008CDCE File Offset: 0x0008AFCE
	// (set) Token: 0x0600177A RID: 6010 RVA: 0x0008CDD6 File Offset: 0x0008AFD6
	public FInstancedGeoSprite SelectionSprite { get; set; }

	// Token: 0x0600177B RID: 6011 RVA: 0x0008CDE0 File Offset: 0x0008AFE0
	public TipSystem(Game game)
	{
		this.game = game;
		this.SelectionSprite = GeoFactory.Instance.GetMouse();
		this.HandleThemeChanged(game.City.Theme);
		this.Reset();
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0008CE38 File Offset: 0x0008B038
	public void Reset()
	{
		this.ReleaseAnchoredMessages();
		CardinalDirection cardinalDirection = (this.game.HudScreen.AssetPanel.GetToolbar(AssetToolbarContent.Asset).IsHorizontal ? CardinalDirection.NORTHEAST : CardinalDirection.SOUTHEAST);
		this.buildLinkTimerMaxTime = ((Profile.Instance.IsTipRequired(BuildLinkTip.Type) && this.game.CanRemoveTracks) ? 5f : (this.ShouldDisplayRepeatBuildLinkTip ? 10f : (-1f)));
		this.buildLinkTimeRemaining = this.buildLinkTimerMaxTime;
		this.buildLinkRepeatCount = 0;
		this.buildLinkTextTips = new Pair<AnchoredMessage, AnchoredMessage>(new AnchoredMessage(new StringKey(StringId.BUILD_LINE_START_TIP, null), CardinalDirection.SOUTHWEST, 36f, this.game.City.Theme, 0, false, false, null, false), new AnchoredMessage(new StringKey(StringId.BUILD_LINE_END_TIP, null), CardinalDirection.NORTHEAST, 36f, this.game.City.Theme, 0, false, false, null, false));
		this.extendLineTimerMaxTime = ((Profile.Instance.IsTipRequired(ExtendLineTip.Type) && this.game.CanRemoveTracks) ? 5f : (-1f));
		this.extendLineTimeRemaining = this.extendLineTimerMaxTime;
		this.extendLineRepeatCount = 0;
		this.extendLineTextTips = new Pair<AnchoredMessage, AnchoredMessage>(new AnchoredMessage(new StringKey(StringId.EXTEND_LINE_TIP, null), CardinalDirection.SOUTHWEST, 36f, this.game.City.Theme, 0, false, false, null, false), new AnchoredMessage(new StringKey(StringId.EXTEND_LINE_STATION_TIP, null), CardinalDirection.NORTHEAST, 36f, this.game.City.Theme, 0, false, false, null, false));
		this.placeAssetTimerMaxTime = ((Profile.Instance.IsTipRequired(PlaceUpgradeTip.Type) && this.game.CanRemoveTracks) ? 5f : (-1f));
		this.placeAssetTimeRemaining = this.placeAssetTimerMaxTime;
		this.placeAssetRepeatCount = 0;
		this.placeAssetTextTips = new Pair<AnchoredMessage, AnchoredMessage>(new AnchoredMessage(new StringKey(StringId.PLACE_ASSET_START_TIP, null), cardinalDirection, 36f, this.game.City.Theme, 0, false, false, null, false), new AnchoredMessage(new StringKey(StringId.PLACE_ASSET_END_TIP, null), cardinalDirection, 36f, this.game.City.Theme, 0, true, false, null, false));
		this.middleEditTimerMaxTime = ((Profile.Instance.IsTipRequired(MiddleEditTip.Type) && this.game.CanRemoveTracks) ? 5f : (-1f));
		this.middleEditTimeRemaining = this.middleEditTimerMaxTime;
		this.middleEditRepeatCount = 0;
		this.middleEditTextTips = new Pair<AnchoredMessage, AnchoredMessage>(new AnchoredMessage(new StringKey(StringId.MIDDLE_EDIT_LINK_TIP, null), CardinalDirection.SOUTHEAST, 36f, this.game.City.Theme, 0, true, false, null, false), new AnchoredMessage(new StringKey(StringId.MIDDLE_EDIT_STATION_TIP, null), CardinalDirection.NORTHWEST, 36f, this.game.City.Theme, 0, false, false, null, false));
		this.unconnectedStationWaitTimeRemaining = -1f;
		this.unconnectedTextTip = new AnchoredMessage(new StringKey(StringId.CONNECT_TIP, null), CardinalDirection.NORTHEAST, 36f, this.game.City.Theme, 0, false, false, null, false);
		this.crossingAssetTipTimeRemaining = -1f;
		this.crossingAssetTipDelayTimeRemaining = -1f;
		this.crossingAssetTextTip = new AnchoredMessage(new StringKey(StringId.CROSSING_TIP, null), cardinalDirection, 36f, this.game.City.Theme, 0, false, false, null, false);
		this.ambiguousStationTipTimeRemaining = -1f;
		this.ambiguousStationTipDelayTimeRemaining = -1f;
		this.ambiguousStationTextTip = new AnchoredMessage(new StringKey(StringId.AMBIGUOUS_STATION_TIP, null), cardinalDirection, 36f, this.game.City.Theme, 0, true, false, null, true);
		this.lineDeleteTipTimeRemaining = -1f;
		this.lineDeleteTipDelayTimeRemaining = -1f;
		StringKey stringKey;
		if (Main.SupportsPressureTouch)
		{
			stringKey = new StringKey(StringId.LINE_DELETE_TIP_MOBILE_FORCE_TOUCH, null);
		}
		else if (Main.IsMobile)
		{
			stringKey = new StringKey(StringId.LINE_DELETE_TIP_MOBILE, null);
		}
		else
		{
			stringKey = new StringKey(StringId.LINE_DELETE_TIP_DESKTOP, null);
		}
		this.lineDeleteTextTip = new AnchoredMessage(stringKey, cardinalDirection, 36f, this.game.City.Theme, 0, false, false, null, false);
		this.sandboxEditButtonTipDelayTimeRemaining = -1f;
		this.sandboxEditButtonTextTip = new AnchoredMessage(new StringKey(StringId.SANDBOX_EDIT_BUTTON_TIP, null), CardinalDirection.NORTHEAST, 36f, this.game.City.Theme, 0, false, true, null, false);
		if (this.tip != null)
		{
			this.tip.ReleaseInstantly();
			this.tip = null;
		}
		if (this.unconnectedStationTip != null)
		{
			this.unconnectedStationTip.ReleaseInstantly();
			this.unconnectedStationTip = null;
		}
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0008D2BC File Offset: 0x0008B4BC
	public void HideTips()
	{
		this.HideTouchTip();
		while (this.textTips.Count > 0)
		{
			this.textTips[0].Release();
			this.textTips.RemoveAt(0);
		}
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x0008D2F1 File Offset: 0x0008B4F1
	public void HideTouchTip()
	{
		if (this.tip != null)
		{
			this.tip.Release();
			this.tip = null;
		}
		this.HideAnchoredMessages();
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0008D314 File Offset: 0x0008B514
	public void Update(TimeInterval time, bool isOver)
	{
		float num = (time.IsPaused ? 0f : time.UnsyncedDelta);
		int i = 0;
		while (i < this.textTips.Count)
		{
			if (this.textTips[i].Update(time))
			{
				i++;
			}
			else
			{
				this.textTips[i].Release();
				this.textTips.RemoveAt(i);
			}
		}
		this.UpdateTextTipPositions(false);
		if (!this.Game.DoesModeShowTextTips)
		{
			return;
		}
		if (!this.IsTransformLocked)
		{
			this.placeAssetTextTips.First.Update(this.Game);
			this.crossingAssetTextTip.Update(this.Game);
			this.lineDeleteTextTip.Update(this.Game);
			this.sandboxEditButtonTextTip.Update(this.Game);
		}
		if (this.tip != null)
		{
			if (this.tip.Update(time))
			{
				return;
			}
			this.tip.ReleaseInstantly();
			this.tip = null;
		}
		if (isOver)
		{
			return;
		}
		if (this.pendingTips.Count > 0)
		{
			if (this.textTips.Count > 0)
			{
				this.pendingTipTimer = 1f;
			}
			else
			{
				this.pendingTipTimer -= ((time.IsPaused && !this.pendingTips[0].PauseIndependent) ? 0f : time.UnsyncedDelta);
				if (this.pendingTipTimer <= 0f)
				{
					this.pendingTipTimer = 0f;
					if (this.AddTextTip(this.pendingTips[0]))
					{
						this.pendingTips.RemoveAt(0);
					}
				}
			}
		}
		if (this.sandboxEditButtonTipDelayTimeRemaining > 0f && this.Game.Mode == GameMode.SANDBOX)
		{
			this.sandboxEditButtonTipDelayTimeRemaining -= num;
			if (this.sandboxEditButtonTipDelayTimeRemaining < 0f)
			{
				new SandboxEditButtonTip(this, this.game, this.sandboxEditButtonTextTip);
			}
		}
		if (!this.Game.DoesModeShowAnchoredTips)
		{
			return;
		}
		if (this.Game.IsEditModeActive)
		{
			this.HideAnchoredMessages();
			return;
		}
		if (this.crossingAssetTipDelayTimeRemaining > 0f)
		{
			this.crossingAssetTipDelayTimeRemaining -= num;
			if (this.crossingAssetTipDelayTimeRemaining < 0f)
			{
				this.crossingAssetTipTimeRemaining = 6f;
				AssetTextTip.Create(this, AssetType.Crossing, this.game, this.crossingAssetTextTip);
			}
		}
		if (this.crossingAssetTipTimeRemaining > 0f)
		{
			this.crossingAssetTipTimeRemaining -= num;
			if (this.crossingAssetTipTimeRemaining <= 0f)
			{
				this.crossingAssetTextTip.Disable();
			}
		}
		if (this.ambiguousStationTipDelayTimeRemaining > 0f)
		{
			this.ambiguousStationTipDelayTimeRemaining -= num;
			if (this.ambiguousStationTipDelayTimeRemaining < 0f)
			{
				this.ambiguousStationTipTimeRemaining = 6f;
				AmbiguousStationTip.Create(this, this.ambiguousStation, this.ambiguousStationTextTip);
			}
		}
		if (this.ambiguousStationTipTimeRemaining > 0f)
		{
			this.ambiguousStationTipTimeRemaining -= num;
			if (this.ambiguousStationTipTimeRemaining <= 0f)
			{
				this.ambiguousStationTextTip.Disable();
			}
		}
		AssetToolbar toolbar = this.Game.HudScreen.AssetPanel.GetToolbar(AssetToolbarContent.Line);
		if (this.lineDeleteTipDelayTimeRemaining > 0f && toolbar.IsForcedUp && this.placeAssetTimeRemaining < 0f)
		{
			this.lineDeleteTipDelayTimeRemaining -= num;
			if (this.lineDeleteTipDelayTimeRemaining < 0f && AssetTextTip.FirstActiveLine(this.game.HudScreen.AssetPanel, this.game.City) != -1)
			{
				AssetTextTip.Create(this, AssetType.Line, this.game, this.lineDeleteTextTip);
				this.lineDeleteTipTimeRemaining = 8f;
			}
		}
		if (this.lineDeleteTipTimeRemaining > 0f)
		{
			this.lineDeleteTipTimeRemaining -= num;
			if (this.lineDeleteTipTimeRemaining <= 0f)
			{
				this.lineDeleteTextTip.Disable();
			}
		}
		if (this.buildLinkTimeRemaining > 0f)
		{
			this.buildLinkTimeRemaining -= num;
			if (this.buildLinkTimeRemaining <= 0f)
			{
				this.buildLinkTimeRemaining = this.buildLinkTimerMaxTime;
				if (this.tip != null)
				{
					this.tip.Release();
				}
				if (this.buildLinkRepeatCount >= 1)
				{
					this.tip = BuildLinkTip.Create(this, this.game.City, this.buildLinkTextTips);
				}
				else
				{
					this.tip = BuildLinkTip.Create(this, this.game.City, null);
				}
				if (this.tip != null)
				{
					this.buildLinkRepeatCount++;
				}
				if (this.unconnectedStationTip != null)
				{
					this.unconnectedStationTip.Hide();
					this.unconnectedStationTip = null;
				}
				this.extendLineTextTips.First.Hide(0.45f, null);
				this.extendLineTextTips.Second.Hide(0.45f, null);
				this.middleEditTextTips.First.Hide(0.45f, null);
				this.middleEditTextTips.Second.Hide(0.45f, null);
			}
			return;
		}
		if (this.extendLineTimeRemaining > 0f)
		{
			if (this.game.LineBuilder.IsBuilding || this.game.AssetBuilder.IsBuilding)
			{
				this.extendLineTimeRemaining = Mathf.Max(this.extendLineTimeRemaining, 2f);
				return;
			}
			this.extendLineTimeRemaining -= num;
			if (this.extendLineTimeRemaining <= 0f)
			{
				this.extendLineTimeRemaining = this.extendLineTimerMaxTime;
				if (this.extendLineRepeatCount >= 1)
				{
					this.extendLineTextTips.First.Enable();
					this.extendLineTextTips.Second.Enable();
					ExtendLineTip extendLineTip = ExtendLineTip.Create(this, this.game.City, this.extendLineFromStation, this.extendLineFromTerminatorDirection, this.extendLineFromTerminatorPlatform, this.extendLineToStation, this.extendLineTextTips);
					this.tip = extendLineTip;
					if (extendLineTip != null)
					{
						Terminator start = extendLineTip.Start;
						global::Metro.Debug.Assert(start != null && start.AnchoredStop != null);
						LinkStop anchoredStop = start.AnchoredStop;
						this.extendLineFromStation = anchoredStop.Station;
						this.extendLineFromLine = start.Line;
						this.extendLineFromTerminatorDirection = anchoredStop.Direction;
						this.extendLineFromTerminatorPlatform = anchoredStop.Platform;
						this.extendLineToStation = extendLineTip.End;
					}
				}
				else
				{
					this.tip = ExtendLineTip.Create(this, this.game.City, this.extendLineFromStation, this.extendLineFromTerminatorDirection, this.extendLineFromTerminatorPlatform, this.extendLineToStation, null);
				}
				if (this.tip != null)
				{
					this.extendLineRepeatCount++;
				}
				if (this.unconnectedStationTip != null)
				{
					this.unconnectedStationTip.Hide();
					this.unconnectedStationTip = null;
				}
			}
			return;
		}
		else if (this.middleEditTimeRemaining > 0f)
		{
			if (this.game.LineBuilder.IsBuilding || this.game.AssetBuilder.IsBuilding)
			{
				this.middleEditTimeRemaining = Mathf.Max(this.middleEditTimeRemaining, 2f);
				return;
			}
			this.middleEditTimeRemaining -= num;
			if (this.middleEditTimeRemaining <= 0f)
			{
				this.middleEditTimeRemaining = this.middleEditTimerMaxTime;
				MiddleEditTip middleEditTip;
				if (this.middleEditRepeatCount >= 1)
				{
					middleEditTip = MiddleEditTip.Create(this, this.middleEditTextTips);
				}
				else
				{
					middleEditTip = MiddleEditTip.Create(this, null);
				}
				if (middleEditTip != null)
				{
					this.tip = middleEditTip;
					this.middleEditRepeatCount++;
					this.middleEditLink = middleEditTip.middleLink;
				}
			}
			return;
		}
		else
		{
			if (this.unconnectedStationTip == null && this.unconnectedStationWaitTimeRemaining > 0f && !this.game.LineBuilder.IsBuilding && this.placeAssetTimeRemaining < 0f && this.tip == null)
			{
				this.unconnectedStationWaitTimeRemaining -= num;
				if (this.unconnectedStationWaitTimeRemaining <= 0f)
				{
					this.unconnectedStationTip = UnconnectedStationTip.Create(this, this.game.City, this.unconnectedTextTip);
					if (this.unconnectedStationTip == null)
					{
						this.SetUnconnectedStationTip(10f);
					}
				}
			}
			if (!this.game.AssetDatabase.AreAnyUpgradesAvailable || this.placeAssetTimeRemaining <= 0f)
			{
				return;
			}
			if (this.game.LineBuilder.IsBuilding || this.game.AssetBuilder.IsBuilding || this.unconnectedStationTip != null)
			{
				this.placeAssetTimeRemaining = Mathf.Max(this.placeAssetTimeRemaining, 2f);
				return;
			}
			this.placeAssetTimeRemaining -= num;
			if (this.placeAssetTimeRemaining <= 0f)
			{
				this.placeAssetTimeRemaining = this.placeAssetTimerMaxTime;
				PlaceUpgradeTip placeUpgradeTip;
				if (this.placeAssetRepeatCount >= 1)
				{
					placeUpgradeTip = PlaceUpgradeTip.Create(this, this.game, this.placeAssetLink, this.placeAssetTextTips);
				}
				else
				{
					placeUpgradeTip = PlaceUpgradeTip.Create(this, this.game, this.placeAssetLink, null);
				}
				this.tip = placeUpgradeTip;
				if (placeUpgradeTip != null)
				{
					this.placeAssetLink = placeUpgradeTip.End;
					this.placeAssetRepeatCount++;
				}
			}
			return;
		}
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x0008DBCC File Offset: 0x0008BDCC
	public void HandleThemeChanged(Theme theme)
	{
		this.SelectionSprite.color = theme.SelectionColor;
		if (this.buildLinkTextTips != null)
		{
			this.buildLinkTextTips.First.HandleThemeChanged(theme);
			this.buildLinkTextTips.Second.HandleThemeChanged(theme);
		}
		if (this.extendLineTextTips != null)
		{
			this.extendLineTextTips.First.HandleThemeChanged(theme);
			this.extendLineTextTips.Second.HandleThemeChanged(theme);
		}
		if (this.middleEditTextTips != null)
		{
			this.middleEditTextTips.First.HandleThemeChanged(theme);
			this.middleEditTextTips.Second.HandleThemeChanged(theme);
		}
		if (this.placeAssetTextTips != null)
		{
			this.placeAssetTextTips.First.HandleThemeChanged(theme);
			this.placeAssetTextTips.Second.HandleThemeChanged(theme);
		}
		if (this.unconnectedTextTip != null)
		{
			this.unconnectedTextTip.HandleThemeChanged(theme);
		}
		if (this.crossingAssetTextTip != null)
		{
			this.crossingAssetTextTip.HandleThemeChanged(theme);
		}
		if (this.lineDeleteTextTip != null)
		{
			this.lineDeleteTextTip.HandleThemeChanged(theme);
		}
		if (this.sandboxEditButtonTextTip != null)
		{
			this.sandboxEditButtonTextTip.HandleThemeChanged(theme);
		}
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x0008DCE4 File Offset: 0x0008BEE4
	public void HandleLineEditBegan(Link link, LineBuilder.LinkModifyType modifyType)
	{
		Line line = link.Line;
		Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link);
		Vector2 position = this.middleEditTextTips.First.GetPosition();
		if (link != this.middleEditLink || modifyType != LineBuilder.LinkModifyType.MIDDLE_LINE || !RXMath.Approximately(linkMidpoint, position))
		{
			this.middleEditTextTips.First.Hide(0.3f, null);
			this.middleEditTextTips.Second.Hide(0.3f, null);
			this.middleEditLink = link;
			if (this.tip != null && this.tip.GetType() == MiddleEditTip.Type)
			{
				this.tip.Release();
			}
		}
		if (this.extendLineFromLine != null)
		{
			bool flag = true;
			for (int i = 0; i < 2; i++)
			{
				Terminator terminator = this.extendLineFromLine.GetTerminator(i);
				if (terminator != null)
				{
					LinkStop anchoredStop = terminator.AnchoredStop;
					global::Metro.Debug.Assert(anchoredStop != null);
					if (anchoredStop.Station == this.extendLineFromStation && anchoredStop.Direction == this.extendLineFromTerminatorDirection && anchoredStop.Platform == this.extendLineFromTerminatorPlatform)
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				this.extendLineTextTips.First.Disable();
				this.extendLineTextTips.Second.Disable();
				this.extendLineFromLine = null;
				return;
			}
			Link link2 = null;
			for (int j = 0; j < line.Count; j++)
			{
				Link link3 = line[j];
				if (link3.State == LinkState.DANGLING)
				{
					link2 = link3;
					break;
				}
			}
			this.extendLineTextTips.First.Anchor = link2;
		}
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x0008DE68 File Offset: 0x0008C068
	public void HandleLineEditEnded(Line line)
	{
		if (this.middleEditLink != null && this.middleEditLink.State == LinkState.MOTHBALLED)
		{
			Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(this.middleEditLink);
			Vector2 position = this.middleEditTextTips.First.GetPosition();
			if (!RXMath.Approximately(linkMidpoint, position))
			{
				this.middleEditTextTips.First.Hide(0.3f, null);
				this.middleEditTextTips.Second.Hide(0.3f, null);
				if (this.tip != null && this.tip.GetType() == MiddleEditTip.Type)
				{
					this.tip.Release();
				}
			}
		}
		if (Profile.Instance.IsTipRequired(AmbiguousStationTip.Type))
		{
			Station firstAmbiguousStation = line.City.GetFirstAmbiguousStation(line);
			if (firstAmbiguousStation != null)
			{
				this.SetAmbiguousStationTip(firstAmbiguousStation);
			}
			else
			{
				this.ClearAmbiguousStationTip();
			}
		}
		if (this.extendLineFromLine != null)
		{
			Terminator terminator = null;
			for (int i = 0; i < 2; i++)
			{
				Terminator terminator2 = line.GetTerminator(i);
				if (terminator2 != null)
				{
					LinkStop anchoredStop = terminator2.AnchoredStop;
					global::Metro.Debug.Assert(anchoredStop != null);
					if (anchoredStop.Station == this.extendLineFromStation && anchoredStop.Direction == this.extendLineFromTerminatorDirection && anchoredStop.Platform == this.extendLineFromTerminatorPlatform)
					{
						terminator = terminator2;
						break;
					}
				}
			}
			if (terminator != null)
			{
				this.extendLineTextTips.First.Anchor = terminator;
			}
			else
			{
				this.extendLineTextTips.First.Disable();
				this.extendLineTextTips.Second.Disable();
				this.extendLineFromLine = null;
			}
		}
		if (this.unconnectedStationTip != null && this.unconnectedStationTip.Station.LineCount != 0)
		{
			this.unconnectedStationTip.Hide();
			this.unconnectedStationTip = null;
			return;
		}
		if (this.unconnectedStationTip == null && this.unconnectedStationWaitTimeRemaining > 0f)
		{
			this.unconnectedStationWaitTimeRemaining = 10f;
		}
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x0008E030 File Offset: 0x0008C230
	public void HandleLineAdded(Line line)
	{
		if (this.tip != null)
		{
			this.tip.HandleLineAdded(line);
		}
		this.buildLinkTimeRemaining = -1f;
		this.buildLinkTextTips.First.Disable();
		this.buildLinkTextTips.Second.Disable();
		Profile.Instance.SetTipRequired(BuildLinkTip.Type, false);
		AssetDatabase assetDatabase = this.game.AssetDatabase;
		if (this.placeAssetRepeatCount > 0 && assetDatabase.GetAvailableAssets(AssetType.Locomotive) - 1 == 0)
		{
			this.placeAssetTextTips.First.Hide(0.45f, null);
			this.placeAssetTextTips.Second.Hide(0.45f, null);
			this.placeAssetLink = null;
		}
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x0008E0E0 File Offset: 0x0008C2E0
	public void HandleLineExtended(Line line, LineBuilder.LinkModifyType modifyType)
	{
		if (modifyType == LineBuilder.LinkModifyType.MIDDLE_LINE && this.middleEditTimeRemaining != -1f)
		{
			this.middleEditTextTips.First.Disable();
			this.middleEditTextTips.Second.Disable();
			this.middleEditTimeRemaining = -1f;
			Profile.Instance.SetTipRequired(MiddleEditTip.Type, false);
			return;
		}
		if (modifyType == LineBuilder.LinkModifyType.LINE_EXTEND)
		{
			if (this.tip != null)
			{
				this.tip.HandleLineExtended(line);
			}
			this.extendLineTimeRemaining = -1f;
			this.extendLineTextTips.First.Disable();
			this.extendLineTextTips.Second.Disable();
			this.extendLineFromStation = null;
			this.extendLineFromLine = null;
			this.extendLineToStation = null;
			Profile.Instance.SetTipRequired(ExtendLineTip.Type, false);
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x0008E1A4 File Offset: 0x0008C3A4
	public void HandleLinkStateChanged(Link link, LinkState newState)
	{
		if (this.tip != null)
		{
			this.tip.HandleLinkStateChanged(link, newState);
		}
		if (this.placeAssetLink == null)
		{
			return;
		}
		if (this.placeAssetLink == link && newState == LinkState.MOTHBALLED)
		{
			this.placeAssetTextTips.First.Hide(0.45f, null);
			this.placeAssetTextTips.Second.Hide(0.45f, null);
			this.placeAssetLink = null;
		}
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x0008E210 File Offset: 0x0008C410
	public void HandleAssetApplied(bool isNewAsset)
	{
		if (this.tip != null)
		{
			this.tip.HandleAssetApplied(isNewAsset);
			if (isNewAsset && this.tip is PlaceUpgradeTip)
			{
				this.placeAssetLink = null;
				this.placeAssetTimeRemaining = -1f;
				this.placeAssetTextTips.First.Disable();
				this.placeAssetTextTips.Second.Disable();
			}
		}
		if (isNewAsset)
		{
			this.SetPlaceAssetTimer(-1f);
			Profile.Instance.SetTipRequired(PlaceUpgradeTip.Type, false);
		}
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x0008E294 File Offset: 0x0008C494
	public void HandleSandboxEditButtonToggled()
	{
		this.sandboxEditButtonTipDelayTimeRemaining = -1f;
		this.sandboxEditButtonTextTip.Hide(0.45f, null);
		Profile.Instance.SetTipRequired(SandboxEditButtonTip.Type, false);
		this.ShowSandboxAddStationTip();
		if (!Profile.Instance.IsTipRequired(SandboxAddStationTip.Type) && !Profile.Instance.IsTipRequired(SandboxEditStationTip.Type) && this.Game.City.LineCount > 0)
		{
			this.ShowSandboxEditLineTip();
		}
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x0008E30E File Offset: 0x0008C50E
	public void HandleSandboxAddStation()
	{
		Profile.Instance.SetTipRequired(SandboxAddStationTip.Type, false);
		this.ShowSandboxEditStationTip();
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x0008E326 File Offset: 0x0008C526
	public void HandleSandboxEditStation()
	{
		Profile.Instance.SetTipRequired(SandboxEditStationTip.Type, false);
		if (this.Game.City.LineCount > 0)
		{
			this.ShowSandboxEditLineTip();
		}
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x0008E351 File Offset: 0x0008C551
	public void HandleSandboxEditLine()
	{
		Profile.Instance.SetTipRequired(SandboxEditLineTip.Type, false);
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x0008E363 File Offset: 0x0008C563
	public void ShowExtremeTip()
	{
		if (Profile.Instance.IsTipRequired(ExtremeTip.Type) && this.AddTextTip(new ExtremeTip(this)))
		{
			Profile.Instance.SetTipRequired(ExtremeTip.Type, false);
		}
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x0008E394 File Offset: 0x0008C594
	public void ShowDebugTip()
	{
		if (this.AddTextTip(new DebugTip(this)))
		{
			Profile.Instance.SetTipRequired(DebugTip.Type, false);
		}
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x0008E3B4 File Offset: 0x0008C5B4
	public void ShowEfficiencyTips()
	{
		if (Profile.Instance.IsTipRequired(EfficiencyTip.Type))
		{
			this.pendingTips.Add(new EfficiencyTip(this));
			this.pendingTips.Add(new MilestoneTip(this));
			Profile.Instance.SetTipRequired(EfficiencyTip.Type, false);
		}
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x0008E404 File Offset: 0x0008C604
	public void ShowAchievementModeTips()
	{
		if (Profile.Instance.IsTipRequired(AchievementModeTip.Type))
		{
			this.pendingTips.Add(new AchievementModeTip(this));
			Profile.Instance.SetTipRequired(AchievementModeTip.Type, false);
		}
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x0008E438 File Offset: 0x0008C638
	public void ShowSandboxTips()
	{
		if (Profile.Instance.IsTipRequired(SandboxTip.Type))
		{
			this.pendingTips.Add(new SandboxTip(this));
			Profile.Instance.SetTipRequired(SandboxTip.Type, false);
		}
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0008E46C File Offset: 0x0008C66C
	public void ShowSandboxEditButtonTip()
	{
		if (Profile.Instance.IsTipRequired(SandboxEditButtonTip.Type))
		{
			this.sandboxEditButtonTipDelayTimeRemaining = 8f;
		}
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x0008E48A File Offset: 0x0008C68A
	public void ShowSandboxAddStationTip()
	{
		if (Profile.Instance.IsTipRequired(SandboxAddStationTip.Type))
		{
			this.pendingTips.Insert(0, new SandboxAddStationTip(this));
		}
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x0008E4AF File Offset: 0x0008C6AF
	public void ShowSandboxEditStationTip()
	{
		if (Profile.Instance.IsTipRequired(SandboxEditStationTip.Type))
		{
			this.pendingTips.Insert(0, new SandboxEditStationTip(this));
		}
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x0008E4D4 File Offset: 0x0008C6D4
	public void ShowSandboxEditLineTip()
	{
		if (Profile.Instance.IsTipRequired(SandboxEditLineTip.Type))
		{
			this.pendingTips.Insert(0, new SandboxEditLineTip(this));
		}
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x0008E4FC File Offset: 0x0008C6FC
	public void ShowDailyChallengeTips()
	{
		if (Profile.Instance.IsTipRequired(DailyChallengeTip.Type))
		{
			this.pendingTips.Add(new DailyChallengeTip(this));
			if (Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotSupported)
			{
				this.pendingTips.Add(new DailyChallengeScoreTip(this));
			}
			Profile.Instance.SetTipRequired(DailyChallengeTip.Type, false);
		}
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x0008E558 File Offset: 0x0008C758
	public void ShowDailyChallengeScoreTip()
	{
		if (Profile.Instance.IsTipRequired(DailyChallengeScoreTip.Type))
		{
			if (Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotSupported)
			{
				this.pendingTips.Add(new DailyChallengeScoreTip(this));
			}
			Profile.Instance.SetTipRequired(DailyChallengeScoreTip.Type, false);
		}
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x0008E598 File Offset: 0x0008C798
	public void HandleLinkErrorAdded(LinkError error)
	{
		if (error is NoCrossing)
		{
			if (Profile.Instance.IsTipRequired(NoCrossingTip.Type) && this.AddTextTip(new NoCrossingTip(this)))
			{
				Profile.Instance.SetTipRequired(NoCrossingTip.Type, false);
				return;
			}
		}
		else if (error is DuplicateStation)
		{
			int num = 0;
			for (int i = 0; i < error.Link.Line.Count; i++)
			{
				if ((error.Link.Line[i].State & LinkState.CONCRETE) != (LinkState)0 || error.Link.Line[i].State == LinkState.DANGLING)
				{
					num++;
				}
			}
			if (Profile.Instance.IsTipRequired(DuplicateStationTip.Type) && this.AddTextTip(new DuplicateStationTip(this)))
			{
				Profile.Instance.SetTipRequired(DuplicateStationTip.Type, false);
				return;
			}
		}
		else if (error is NoLine && Profile.Instance.IsTipRequired(NoLineTip.Type) && this.AddTextTip(new NoLineTip(this)))
		{
			Profile.Instance.SetTipRequired(NoLineTip.Type, false);
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x0008E6A9 File Offset: 0x0008C8A9
	public void HandleCustomLineCapacityExceeded(int lineIndex)
	{
		this.AddTextTip(new CustomTrainLimitTip(this, lineIndex));
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x0008E6B9 File Offset: 0x0008C8B9
	public void HandleCustomAssetNotAllowed(AssetType assetType)
	{
		this.AddTextTip(new AssetNotAllowedTip(this, assetType));
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x0008E6C9 File Offset: 0x0008C8C9
	public void HandleAttemptMovePermanentLine()
	{
		this.AddTextTip(new PermanentLineTip(this));
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x0008E6D8 File Offset: 0x0008C8D8
	public void HandleAttemptEditPermanentLineTrains()
	{
		this.AddTextTip(new PermanentLineTrainsTip(this));
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x0008E6E7 File Offset: 0x0008C8E7
	public void HandleCrossingsNotAllowed()
	{
		this.AddTextTip(new NoCrossingsAllowedTip(this));
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x0008E6F6 File Offset: 0x0008C8F6
	public void HandleLineCapacityExceeded()
	{
		this.AddTextTip(new LocomotiveLimitTip(this));
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x0008E705 File Offset: 0x0008C905
	public void HandleLineCarriageCapacityExceeded()
	{
		this.AddTextTip(new CarriageLimitTip(this));
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x0008E714 File Offset: 0x0008C914
	public void SetBuildLinkTimer(float time)
	{
		this.buildLinkTimerMaxTime = time;
		if (this.buildLinkTimeRemaining == -1f)
		{
			this.buildLinkTimeRemaining = this.buildLinkTimerMaxTime;
			return;
		}
		this.buildLinkTimeRemaining = Math.Min(this.buildLinkTimeRemaining, this.buildLinkTimerMaxTime);
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x0008E74E File Offset: 0x0008C94E
	public void ResetBuildLinkTimer()
	{
		this.SetBuildLinkTimer(5f);
		this.buildLinkTextTips.First.Enable();
		this.buildLinkTextTips.Second.Enable();
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x0008E77B File Offset: 0x0008C97B
	public void SetExtendLineTimer(float time)
	{
		this.extendLineTimerMaxTime = time;
		if (this.extendLineTimeRemaining == -1f)
		{
			this.extendLineTimeRemaining = this.extendLineTimerMaxTime;
			return;
		}
		this.extendLineTimeRemaining = Math.Min(this.extendLineTimeRemaining, this.extendLineTimerMaxTime);
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x0008E7B5 File Offset: 0x0008C9B5
	public void ResetExtendLineTimer()
	{
		this.SetExtendLineTimer(5f);
		this.extendLineTextTips.First.Enable();
		this.extendLineTextTips.Second.Enable();
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x0008E7E2 File Offset: 0x0008C9E2
	public void SetMiddleEditTimer(float time)
	{
		this.middleEditTimerMaxTime = time;
		if (this.middleEditTimeRemaining == -1f)
		{
			this.middleEditTimeRemaining = this.middleEditTimerMaxTime;
			return;
		}
		this.middleEditTimeRemaining = Math.Min(this.middleEditTimeRemaining, this.middleEditTimerMaxTime);
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x0008E81C File Offset: 0x0008CA1C
	public void ResetMiddleEditTimer()
	{
		this.SetMiddleEditTimer(5f);
		this.middleEditTextTips.First.Enable();
		this.middleEditTextTips.Second.Enable();
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x0008E849 File Offset: 0x0008CA49
	public void SetUnconnectedStationTip(float time)
	{
		if (this.unconnectedStationWaitTimeRemaining <= 0f || time < 0f)
		{
			this.unconnectedStationWaitTimeRemaining = time;
		}
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x0008E867 File Offset: 0x0008CA67
	public void ResetUnconnectedStationTip()
	{
		this.SetUnconnectedStationTip(10f);
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x0008E874 File Offset: 0x0008CA74
	public void SetPlaceAssetTimer(float time)
	{
		this.placeAssetTimerMaxTime = time;
		if (this.placeAssetTimeRemaining == -1f)
		{
			this.placeAssetTimeRemaining = this.placeAssetTimerMaxTime;
			return;
		}
		this.placeAssetTimeRemaining = Math.Min(this.placeAssetTimeRemaining, this.placeAssetTimerMaxTime);
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x0008E8B0 File Offset: 0x0008CAB0
	public void PulseAssetTip(AssetType type)
	{
		if (type == AssetType.Crossing)
		{
			this.crossingAssetTipDelayTimeRemaining = 3f;
			return;
		}
		if (type == AssetType.Line)
		{
			this.lineDeleteTipDelayTimeRemaining = 10f;
			return;
		}
		throw new ArgumentException("Asset Type " + type.ToString() + " does not have a supported pulse tip!");
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x0008E8FE File Offset: 0x0008CAFE
	public void SetAmbiguousStationTip(Station ambiguousStation)
	{
		this.ambiguousStation = ambiguousStation;
		if (this.ambiguousStationTipDelayTimeRemaining == -1f && this.ambiguousStationTipTimeRemaining == -1f)
		{
			this.ambiguousStationTipDelayTimeRemaining = 2f;
		}
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x0008E92C File Offset: 0x0008CB2C
	public void ClearAmbiguousStationTip()
	{
		if (this.ambiguousStationTipDelayTimeRemaining > 0f && this.ambiguousStationTipTimeRemaining == -1f)
		{
			this.ambiguousStation = null;
			this.ambiguousStationTipDelayTimeRemaining = -1f;
		}
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x0008E95A File Offset: 0x0008CB5A
	public void AddGenericTip(LocalizedString tip)
	{
		this.HideTips();
		this.AddTextTip(new GenericTip(this, tip));
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x0008E970 File Offset: 0x0008CB70
	public void HandleGameOver()
	{
		this.buildLinkTimeRemaining = -1f;
		this.extendLineTimeRemaining = -1f;
		this.middleEditTimeRemaining = -1f;
		this.placeAssetTimeRemaining = -1f;
		this.HideTouchTip();
		this.DisableAnchoredMessages();
	}

	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x060017AC RID: 6060 RVA: 0x0008E9AA File Offset: 0x0008CBAA
	public Game Game
	{
		get
		{
			return this.game;
		}
	}

	// Token: 0x17000680 RID: 1664
	// (get) Token: 0x060017AD RID: 6061 RVA: 0x0008E9B2 File Offset: 0x0008CBB2
	// (set) Token: 0x060017AE RID: 6062 RVA: 0x0008E9BC File Offset: 0x0008CBBC
	public bool IsTransformLocked
	{
		get
		{
			return this.isTransformLocked;
		}
		set
		{
			if (this.isTransformLocked == value)
			{
				return;
			}
			FContainer fcontainer = (value ? this.Game.City.CityLayer.MessageLayer : Main.Instance.Scene.OverlayStage);
			for (int i = 0; i < this.textTips.Count; i++)
			{
				this.textTips[i].RemoveFromContainer();
				fcontainer.AddChild(this.textTips[i]);
			}
			this.UpdateTextTipPositions(value);
			this.isTransformLocked = value;
		}
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x0008EA44 File Offset: 0x0008CC44
	public CardinalDirection OptimalDirection(Vector2 position, CardinalDirection idealDirection, CardinalDirection badDirection, AnchoredMessage message)
	{
		CardinalDirection cardinalDirection = idealDirection;
		Rect safeVisibleArea = this.Game.GetSafeVisibleArea(-1f);
		AssetToolbar toolbar = this.Game.HudScreen.AssetPanel.GetToolbar(AssetToolbarContent.Line);
		if (toolbar.IsUp)
		{
			Vector2 positionDifference = toolbar.PositionDifference;
			safeVisibleArea.yMin -= positionDifference.y;
			safeVisibleArea.xMax -= positionDifference.x;
		}
		float num = message.VisibleLength / this.Game.City.Zoom;
		badDirection = Direction.Opposite(badDirection);
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			cardinalDirection = Direction.Opposite(cardinalDirection);
		}
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			cardinalDirection = Direction.Reflect(cardinalDirection, CardinalDirection.NORTH);
		}
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			cardinalDirection = Direction.Opposite(cardinalDirection);
		}
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			cardinalDirection = CardinalDirection.EAST;
		}
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			cardinalDirection = CardinalDirection.WEST;
		}
		if (!safeVisibleArea.Contains(TipSystem.MessageEndPoint(position, cardinalDirection, num)) || badDirection == cardinalDirection)
		{
			return CardinalDirection.NONE;
		}
		return cardinalDirection;
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x0008EB74 File Offset: 0x0008CD74
	public bool TipPairIsValid(AnchoredMessage messageA, Vector2 positionA, CardinalDirection directionA, AnchoredMessage messageB, Vector2 positionB, CardinalDirection directionB)
	{
		if (directionA == CardinalDirection.NONE || directionB == CardinalDirection.NONE)
		{
			return false;
		}
		Vector2 vector = TipSystem.MessageEndPoint(positionA, directionA, messageA.VisibleLength / this.Game.City.Zoom);
		Vector2 vector2 = TipSystem.MessageEndPoint(positionB, directionB, messageB.VisibleLength / this.Game.City.Zoom);
		LineSegment lineSegment = new LineSegment(positionA, vector);
		LineSegment lineSegment2 = new LineSegment(positionB, vector2);
		float num = messageA.DesiredRadius + messageB.DesiredRadius;
		return Geometry.GetDistance(lineSegment, lineSegment2) > num;
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x0008EBF6 File Offset: 0x0008CDF6
	public static Vector2 MessageEndPoint(Vector2 position, CardinalDirection direction, float messageLength)
	{
		return position + Direction.ToVector(direction) * messageLength;
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x0008EC0C File Offset: 0x0008CE0C
	private void ReleaseAnchoredMessages()
	{
		if (this.buildLinkTextTips != null)
		{
			this.buildLinkTextTips.First.Release();
			this.buildLinkTextTips.Second.Release();
		}
		if (this.extendLineTextTips != null)
		{
			this.extendLineTextTips.First.Release();
			this.extendLineTextTips.Second.Release();
		}
		if (this.middleEditTextTips != null)
		{
			this.middleEditTextTips.First.Release();
			this.middleEditTextTips.Second.Release();
		}
		if (this.placeAssetTextTips != null)
		{
			this.placeAssetTextTips.First.Release();
			this.placeAssetTextTips.Second.Release();
		}
		if (this.unconnectedTextTip != null)
		{
			this.unconnectedTextTip.Release();
		}
		if (this.crossingAssetTextTip != null)
		{
			this.crossingAssetTextTip.Release();
		}
		if (this.lineDeleteTextTip != null)
		{
			this.lineDeleteTextTip.Release();
		}
		if (this.sandboxEditButtonTextTip != null)
		{
			this.sandboxEditButtonTextTip.Release();
		}
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x0008ED08 File Offset: 0x0008CF08
	private void DisableAnchoredMessages()
	{
		if (this.buildLinkTextTips != null)
		{
			this.buildLinkTextTips.First.Disable();
			this.buildLinkTextTips.Second.Disable();
		}
		if (this.extendLineTextTips != null)
		{
			this.extendLineTextTips.First.Disable();
			this.extendLineTextTips.Second.Disable();
		}
		if (this.middleEditTextTips != null)
		{
			this.middleEditTextTips.First.Disable();
			this.middleEditTextTips.Second.Disable();
		}
		if (this.placeAssetTextTips != null)
		{
			this.placeAssetTextTips.First.Disable();
			this.placeAssetTextTips.Second.Disable();
		}
		if (this.unconnectedTextTip != null)
		{
			this.unconnectedTextTip.Disable();
		}
		if (this.crossingAssetTextTip != null)
		{
			this.crossingAssetTextTip.Disable();
		}
		if (this.lineDeleteTextTip != null)
		{
			this.lineDeleteTextTip.Disable();
		}
		if (this.sandboxEditButtonTextTip != null)
		{
			this.sandboxEditButtonTextTip.Disable();
		}
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x0008EE04 File Offset: 0x0008D004
	private void HideAnchoredMessages()
	{
		if (this.buildLinkTextTips != null)
		{
			this.buildLinkTextTips.First.Hide(0.45f, null);
			this.buildLinkTextTips.Second.Hide(0.45f, null);
		}
		if (this.extendLineTextTips != null)
		{
			this.extendLineTextTips.First.Hide(0.45f, null);
			this.extendLineTextTips.Second.Hide(0.45f, null);
		}
		if (this.middleEditTextTips != null)
		{
			this.middleEditTextTips.First.Hide(0.45f, null);
			this.middleEditTextTips.Second.Hide(0.45f, null);
		}
		if (this.placeAssetTextTips != null)
		{
			this.placeAssetTextTips.First.Hide(0.45f, null);
			this.placeAssetTextTips.Second.Hide(0.45f, null);
		}
		if (this.unconnectedTextTip != null)
		{
			this.unconnectedTextTip.Hide(0.45f, null);
		}
		if (this.crossingAssetTextTip != null)
		{
			this.crossingAssetTextTip.Hide(0.45f, null);
		}
		if (this.lineDeleteTextTip != null)
		{
			this.lineDeleteTextTip.Hide(0.45f, null);
		}
		if (this.sandboxEditButtonTextTip != null)
		{
			this.sandboxEditButtonTextTip.Hide(0.45f, null);
		}
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x0008EF48 File Offset: 0x0008D148
	private bool AddTextTip(TextTip tip)
	{
		if (!this.Game.DoesModeShowTextTips)
		{
			return false;
		}
		if (this.textTips.Count > 0)
		{
			return false;
		}
		this.HideAnchoredMessages();
		tip.Show();
		this.textTips.Add(tip);
		if (this.isTransformLocked)
		{
			this.Game.City.CityLayer.MessageLayer.AddChild(tip);
		}
		else
		{
			Main.Instance.Scene.OverlayStage.AddChild(tip);
		}
		this.UpdateTextTipPositions(false);
		return true;
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x0008EFD0 File Offset: 0x0008D1D0
	private void UpdateTextTipPositions(bool inCity = false)
	{
		if (this.IsTransformLocked)
		{
			return;
		}
		Vector2 vector = new Vector2(0f, 250f) * Main.Instance.AspectScale;
		if (inCity)
		{
			Vector2 vector2 = -this.game.City.CityLayer.GetPosition() / this.game.City.CityLayer.scale;
			for (int i = 0; i < this.textTips.Count; i++)
			{
				this.textTips[i].scale = 1f / this.game.City.CityLayer.scale * Main.Instance.AspectScale;
				this.textTips[i].SetPosition(vector2 + vector / this.game.City.CityLayer.scale);
			}
			return;
		}
		for (int j = 0; j < this.textTips.Count; j++)
		{
			this.textTips[j].SetPosition(vector);
			this.textTips[j].scale = Main.Instance.AspectScale;
		}
	}

	// Token: 0x17000681 RID: 1665
	// (get) Token: 0x060017B7 RID: 6071 RVA: 0x0008F103 File Offset: 0x0008D303
	private bool ShouldDisplayRepeatBuildLinkTip
	{
		get
		{
			return this.game.CanRemoveTracks && this.game.Mode != GameMode.SANDBOX && this.game.City.LineCount == 0;
		}
	}

	// Token: 0x04000DD9 RID: 3545
	private Game game;

	// Token: 0x04000DDA RID: 3546
	private Tip tip;

	// Token: 0x04000DDB RID: 3547
	private List<TextTip> textTips = new List<TextTip>();

	// Token: 0x04000DDC RID: 3548
	private List<TextTip> pendingTips = new List<TextTip>();

	// Token: 0x04000DDD RID: 3549
	private float pendingTipTimer;

	// Token: 0x04000DDE RID: 3550
	private bool isTransformLocked;

	// Token: 0x04000DDF RID: 3551
	private const float MIN_INTERACTION_DELAY = 2f;

	// Token: 0x04000DE0 RID: 3552
	private const int TUTORIAL_TEXT_TIP_REPEATS = 1;

	// Token: 0x04000DE1 RID: 3553
	private const float BUILD_LINK_TIME = 5f;

	// Token: 0x04000DE2 RID: 3554
	private const float BUILD_LINK_REPEAT_TIME = 10f;

	// Token: 0x04000DE3 RID: 3555
	private float buildLinkTimeRemaining;

	// Token: 0x04000DE4 RID: 3556
	private float buildLinkTimerMaxTime;

	// Token: 0x04000DE5 RID: 3557
	private int buildLinkRepeatCount;

	// Token: 0x04000DE6 RID: 3558
	private Pair<AnchoredMessage, AnchoredMessage> buildLinkTextTips;

	// Token: 0x04000DE7 RID: 3559
	private const float EXTEND_ROUTE_WAIT_TIME = 5f;

	// Token: 0x04000DE8 RID: 3560
	private float extendLineTimeRemaining;

	// Token: 0x04000DE9 RID: 3561
	private float extendLineTimerMaxTime;

	// Token: 0x04000DEA RID: 3562
	private int extendLineRepeatCount;

	// Token: 0x04000DEB RID: 3563
	private Pair<AnchoredMessage, AnchoredMessage> extendLineTextTips;

	// Token: 0x04000DEC RID: 3564
	private Station extendLineFromStation;

	// Token: 0x04000DED RID: 3565
	private Line extendLineFromLine;

	// Token: 0x04000DEE RID: 3566
	private CardinalDirection extendLineFromTerminatorDirection;

	// Token: 0x04000DEF RID: 3567
	private int extendLineFromTerminatorPlatform;

	// Token: 0x04000DF0 RID: 3568
	private Station extendLineToStation;

	// Token: 0x04000DF1 RID: 3569
	private const float PLACE_ASSET_WAIT_TIME = 5f;

	// Token: 0x04000DF2 RID: 3570
	private float placeAssetTimeRemaining;

	// Token: 0x04000DF3 RID: 3571
	private float placeAssetTimerMaxTime;

	// Token: 0x04000DF4 RID: 3572
	private int placeAssetRepeatCount;

	// Token: 0x04000DF5 RID: 3573
	private Pair<AnchoredMessage, AnchoredMessage> placeAssetTextTips;

	// Token: 0x04000DF6 RID: 3574
	private Link placeAssetLink;

	// Token: 0x04000DF7 RID: 3575
	private const float MIDDLE_EDIT_WAIT_TIME = 5f;

	// Token: 0x04000DF8 RID: 3576
	private float middleEditTimeRemaining;

	// Token: 0x04000DF9 RID: 3577
	private float middleEditTimerMaxTime;

	// Token: 0x04000DFA RID: 3578
	private int middleEditRepeatCount;

	// Token: 0x04000DFB RID: 3579
	private Pair<AnchoredMessage, AnchoredMessage> middleEditTextTips;

	// Token: 0x04000DFC RID: 3580
	private Link middleEditLink;

	// Token: 0x04000DFD RID: 3581
	public const float UNCONNECTED_STATION_WAIT_TIME = 10f;

	// Token: 0x04000DFE RID: 3582
	private float unconnectedStationWaitTimeRemaining;

	// Token: 0x04000DFF RID: 3583
	private UnconnectedStationTip unconnectedStationTip;

	// Token: 0x04000E00 RID: 3584
	private AnchoredMessage unconnectedTextTip;

	// Token: 0x04000E01 RID: 3585
	public const float CROSSING_ASSET_TIP_TIME = 6f;

	// Token: 0x04000E02 RID: 3586
	public const float CROSSING_ASSET_DELAY_TIME = 3f;

	// Token: 0x04000E03 RID: 3587
	private float crossingAssetTipDelayTimeRemaining;

	// Token: 0x04000E04 RID: 3588
	private float crossingAssetTipTimeRemaining;

	// Token: 0x04000E05 RID: 3589
	private AnchoredMessage crossingAssetTextTip;

	// Token: 0x04000E06 RID: 3590
	public const float AMBIGUOUS_STATION_TIP_TIME = 6f;

	// Token: 0x04000E07 RID: 3591
	public const float AMBIGUOUS_STATION_DELAY_TIME = 2f;

	// Token: 0x04000E08 RID: 3592
	private float ambiguousStationTipDelayTimeRemaining;

	// Token: 0x04000E09 RID: 3593
	private float ambiguousStationTipTimeRemaining;

	// Token: 0x04000E0A RID: 3594
	private AnchoredMessage ambiguousStationTextTip;

	// Token: 0x04000E0B RID: 3595
	private Station ambiguousStation;

	// Token: 0x04000E0C RID: 3596
	private const float LINE_DELETE_TIP_TIME = 8f;

	// Token: 0x04000E0D RID: 3597
	private const float LINE_DELETE_DELAY_TIME = 10f;

	// Token: 0x04000E0E RID: 3598
	private float lineDeleteTipDelayTimeRemaining;

	// Token: 0x04000E0F RID: 3599
	private float lineDeleteTipTimeRemaining;

	// Token: 0x04000E10 RID: 3600
	private AnchoredMessage lineDeleteTextTip;

	// Token: 0x04000E11 RID: 3601
	private const float SANDBOX_EDIT_BUTTON_DELAY_TIME = 8f;

	// Token: 0x04000E12 RID: 3602
	private float sandboxEditButtonTipDelayTimeRemaining;

	// Token: 0x04000E13 RID: 3603
	private AnchoredMessage sandboxEditButtonTextTip;
}
