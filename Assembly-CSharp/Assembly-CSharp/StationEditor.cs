using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001E0 RID: 480
public class StationEditor
{
	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x06001645 RID: 5701 RVA: 0x000873C8 File Offset: 0x000855C8
	private City City
	{
		get
		{
			return this.game.City;
		}
	}

	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x06001646 RID: 5702 RVA: 0x000873D5 File Offset: 0x000855D5
	public bool IsEditing
	{
		get
		{
			return this.editPanel.IsOpen || this.mutatePanel.IsOpen || this.createPanel.IsOpen || this.linePanel.IsOpen;
		}
	}

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x06001647 RID: 5703 RVA: 0x0008740B File Offset: 0x0008560B
	// (set) Token: 0x06001648 RID: 5704 RVA: 0x00087413 File Offset: 0x00085613
	private Link CurrentLink
	{
		get
		{
			return this.currentLink;
		}
		set
		{
			if (this.currentLink != null)
			{
				this.currentLink.Line.IsSelected = false;
			}
			this.currentLink = value;
			if (this.currentLink != null)
			{
				this.currentLink.Line.IsSelected = true;
			}
		}
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x00087450 File Offset: 0x00085650
	public StationEditor(Game game)
	{
		this.game = game;
		this.radialBackgroundColor = this.City.Theme.BackgroundColor.Clone();
		this.radialBackgroundColor.LerpInto(global::UI.Constants.SANDBOX_MODE_RADIAL_COLOR, 0.5f);
		this.BuildEditMenu();
		this.BuildMutateMenu(StationType.NONE);
		this.BuildCreateMenu();
		this.BuildLineMenu();
		this.deniedSprite = new BusterSprite(this.game.City);
		this.deniedSprite.Alpha = 0;
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x000874EC File Offset: 0x000856EC
	public void Update(TimeInterval time)
	{
		this.buttonContext.Update();
		if (this.stationPreview != null)
		{
			this.createPanel.SetPosition(this.City.CityLayer.LocalToGlobal(this.stationPreview.Position));
		}
		if (this.currentStation != null)
		{
			Vector2 vector = this.City.CityLayer.LocalToGlobal(this.currentStation.Position);
			this.editPanel.SetPosition(vector);
			this.mutatePanel.SetPosition(vector);
		}
		else if (this.CurrentLink != null)
		{
			Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(this.CurrentLink);
			this.linePanel.SetPosition(this.City.CityLayer.LocalToGlobal(linkMidpoint));
		}
		if (this.createPanel.IsHiding)
		{
			this.createPanel.SetPosition(this.previousPanelAnchor.Position);
		}
		if (this.editPanel.IsHiding)
		{
			this.editPanel.SetPosition(this.previousPanelAnchor.Position);
		}
		if (this.mutatePanel.IsHiding)
		{
			this.mutatePanel.SetPosition(this.previousPanelAnchor.Position);
		}
		if (this.linePanel.IsHiding)
		{
			this.linePanel.SetPosition(this.previousPanelAnchor.Position);
		}
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x0008762C File Offset: 0x0008582C
	public bool HandleEmptyTap(Vector2 position)
	{
		if (this.isZoomedIn)
		{
			this.HandleTouchCanceled();
			return false;
		}
		if (!this.game.IsEditModeActive || this.IsEditing || this.stationPreview != null)
		{
			this.HandleTouchCanceled();
			return false;
		}
		if (this.ShowCreatePanel(position))
		{
			this.game.TipSystem.HandleSandboxAddStation();
			this.game.SetFocusPoint(this.FocusPositionFor(this.stationPreview.Position), Main.IsTouch);
			this.isZoomedIn = true;
			return true;
		}
		this.ShowDeniedSprite(position);
		return false;
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x000876BC File Offset: 0x000858BC
	public void HandleStationTouchBegan(Station station, Vector2 touchPosition)
	{
		if (!station.CanBeConnected || !this.game.IsEditModeActive)
		{
			return;
		}
		this.game.TipSystem.HandleSandboxEditStation();
		if (this.isZoomedIn)
		{
			this.HandleTouchCanceled();
			return;
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.EditStation, station, StationType.NONE));
		if (!this.editPanel.IsOpen)
		{
			this.isZoomedIn = true;
			this.game.SetFocusPoint(this.FocusPositionFor(station.Position), Main.IsTouch);
			this.ShowEditPanel(station, 0f);
		}
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00087760 File Offset: 0x00085960
	public void HandleLinkTouchBegan(Link link)
	{
		this.game.TipSystem.HandleSandboxEditLine();
		if (this.isZoomedIn || link.State != LinkState.ACTIVE)
		{
			this.HandleTouchCanceled();
			return;
		}
		if (!this.linePanel.IsOpen)
		{
			Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(link);
			this.isZoomedIn = true;
			this.game.SetFocusPoint(this.FocusPositionFor(linkMidpoint), Main.IsTouch);
			this.ShowLinePanel(link);
			link.Line.ScheduleAudioEvent(LineChangeType.Edited, null);
		}
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x000877DB File Offset: 0x000859DB
	public void HandleTouchCanceled()
	{
		this.isZoomedIn = false;
		this.HidePanels();
		this.game.ResetFocusPoint();
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000877F5 File Offset: 0x000859F5
	public void HandleTouchEnded()
	{
		this.HandleTouchCanceled();
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00087800 File Offset: 0x00085A00
	private void ShowDeniedSprite(Vector2 position)
	{
		Go.killAllTweensWithTarget(this.deniedSprite);
		this.deniedSprite.SetPosition(this.City.CityLayer.GlobalToLocal(position));
		this.deniedSprite.Scale = 0f;
		this.deniedSprite.Alpha = 255;
		Go.to(this.deniedSprite, 0.4f, new GoTweenConfig().floatProp("Scale", StationEditor.DeniedSpriteScale, false).setEaseType(GoEaseType.ElasticOut));
		Go.to(this.deniedSprite, 0.4f, new GoTweenConfig().floatProp("Scale", 0f, false).setEaseType(GoEaseType.BackIn).setDelay(1f)).setOnCompleteHandler(delegate(AbstractGoTween c)
		{
			this.deniedSprite.Alpha = 0;
		});
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x000878D0 File Offset: 0x00085AD0
	private void HidePanels()
	{
		if (this.currentStation != null)
		{
			this.previousPanelAnchor.StationAnchor = this.currentStation;
		}
		else if (this.stationPreview != null)
		{
			this.previousPanelAnchor.StationAnchor = this.stationPreview;
		}
		else if (this.CurrentLink != null)
		{
			this.previousPanelAnchor.LinkAnchor = this.CurrentLink;
		}
		this.mutatePanel.Hide();
		this.editPanel.Hide();
		this.linePanel.Hide();
		this.HideCreatePanel();
		this.CurrentLink = null;
		this.currentStation = null;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x00087961 File Offset: 0x00085B61
	private void RemoveStationPreview()
	{
		if (this.stationPreview != null)
		{
			this.stationPreview.RemoveStation();
			this.stationPreview = null;
		}
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x0008797D File Offset: 0x00085B7D
	private void HideCreatePanel()
	{
		this.RemoveStationPreview();
		this.createPanel.Hide();
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00087990 File Offset: 0x00085B90
	private bool ShowCreatePanel(Vector2 position)
	{
		this.HidePanels();
		this.stationPreview = this.PlaceStation(this.City.CityLayer.GlobalToLocal(position), StationType.CIRCLE);
		if (this.stationPreview != null)
		{
			this.currentStation = null;
			this.CurrentLink = null;
			this.createPanel.SetPosition(position);
			this.createPanel.Show(global::Constants.DOUBLE_TAP_DELAY / 2f);
			return true;
		}
		return false;
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000879FC File Offset: 0x00085BFC
	private void ShowMutatePanel(float delay = 0f)
	{
		this.previousPanelAnchor.StationAnchor = this.currentStation;
		this.editPanel.Hide();
		this.UpdateMutateMenu(this.currentStation.Type);
		this.mutatePanel.SetPosition(this.City.CityLayer.LocalToGlobal(this.currentStation.Position));
		this.mutatePanel.Show(delay);
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x00087A68 File Offset: 0x00085C68
	private void ShowEditPanel(Station station, float delay = 0f)
	{
		this.HidePanels();
		this.currentStation = station;
		this.CurrentLink = null;
		this.editPanel.SetPosition(this.City.CityLayer.LocalToGlobal(station.Position));
		IconTogglebox iconTogglebox = this.editPanel[0] as IconTogglebox;
		if (iconTogglebox != null)
		{
			iconTogglebox.State = ((this.currentStation == null || this.currentStation.AreSpawnsSuppressed) ? 0 : (this.currentStation.ArePeepSpawnsBoosted ? 2 : 1));
		}
		this.editPanel.Show(delay);
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00087AFC File Offset: 0x00085CFC
	private void ShowLinePanel(Link link)
	{
		this.HidePanels();
		this.currentStation = null;
		this.CurrentLink = link;
		this.UpdateLineMenu();
		Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(this.CurrentLink);
		this.linePanel.SetPosition(this.City.CityLayer.LocalToGlobal(linkMidpoint));
		this.linePanel.Show(0f);
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00087B5C File Offset: 0x00085D5C
	private Vector2 FocusPositionFor(Vector2 position)
	{
		if (Main.IsTouch && this.game.GetZoom() > global::Constants.FOCUS_ZOOM_AMOUNT)
		{
			return position;
		}
		float num = 1f / Main.Instance.AspectRatio / 0.56f;
		Vector2 vector = new Vector2(position.x / 2048f * num, position.y / 1536f * Main.Instance.AspectRatio * 1.5f);
		vector.x = Mathf.Min(1f, vector.x * vector.x) * position.x;
		vector.y = Mathf.Min(1f, vector.y * vector.y) * position.y;
		return vector;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00087C18 File Offset: 0x00085E18
	private void BuildEditMenu()
	{
		this.currentStationPeeps = ((this.currentStation != null) ? this.currentStation.PeepCount : 0);
		this.editPanel = new RadialPanel(80f, 35f, this.radialBackgroundColor);
		IconButton iconButton = new IconButton(new Icon(this.City.Theme, Icon.Type.DELETE_CROSS, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1), 0f, this.buttonContext);
		iconButton.SignalRelease += this.OnDeleteStationPressed;
		this.currentStationStartState = ((this.currentStation == null || this.currentStation.AreSpawnsSuppressed) ? 0 : (this.currentStation.ArePeepSpawnsBoosted ? 2 : 1));
		IconTogglebox iconTogglebox = new IconTogglebox(this.City.Theme, this.SpawnRateToggleIcons(), this.currentStationStartState, this.buttonContext, false);
		iconTogglebox.SignalChange += this.OnSpawnRatePressed;
		IconButton iconButton2 = new IconButton(new Icon(this.City.Theme, Icon.Type.MUTATE_STATION, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1), 0f, this.buttonContext);
		iconButton2.SignalRelease += this.OnMutateStationPressed;
		this.editPanel.AddOption(iconTogglebox, 50f);
		this.editPanel.AddOption(iconButton2, 50f);
		this.editPanel.AddOption(iconButton, 50f);
		Main.Instance.Scene.OverlayStage.AddChild(this.editPanel);
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00087D90 File Offset: 0x00085F90
	private void OnSpawnRatePressed(Togglebox togglebox)
	{
		if (this.currentStation == null)
		{
			return;
		}
		if (togglebox.State == this.currentStationStartState && togglebox.State > 0)
		{
			this.AddPeepsToLimit(this.currentStation, Mathf.Max(this.currentStationPeeps, togglebox.State));
			return;
		}
		if (togglebox.State == 0)
		{
			this.currentStation.AreSpawnsSuppressed = true;
		}
		else
		{
			this.currentStation.AreSpawnsSuppressed = false;
			if (togglebox.State == 1)
			{
				this.currentStation.ArePeepSpawnsBoosted = false;
				int num = Mathf.Max(this.currentStationPeeps / 2, 1);
				this.AddPeepsToLimit(this.currentStation, num);
			}
			else if (togglebox.State == 2)
			{
				this.currentStation.ArePeepSpawnsBoosted = true;
				int num2 = Mathf.Max(Mathf.Max(this.currentStationPeeps, this.currentStation.PeepCount * 2), 2);
				this.AddPeepsToLimit(this.currentStation, num2);
			}
		}
		Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00087E80 File Offset: 0x00086080
	private void AddPeepsToLimit(Station station, int peepLimit)
	{
		int num = 0;
		while (num < peepLimit && station.PeepCount < peepLimit)
		{
			this.currentStation.AddRandomPeep(true);
			num++;
		}
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00087EB0 File Offset: 0x000860B0
	private List<Icon> SpawnRateToggleIcons()
	{
		return new List<Icon>
		{
			new Icon(this.City.Theme, Icon.Type.PASSENGER_LEVEL_1, global::UI.Constants.PERSISTENT_BLACK, false, 1.5f, 1),
			new Icon(this.City.Theme, Icon.Type.PASSENGER_LEVEL_2, global::UI.Constants.PERSISTENT_BLACK, false, 1.5f, 1),
			new Icon(this.City.Theme, Icon.Type.PASSENGER_LEVEL_3, global::UI.Constants.PERSISTENT_BLACK, false, 1.5f, 1)
		};
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00087F30 File Offset: 0x00086130
	private void BuildMutateMenu(StationType excludeType = StationType.NONE)
	{
		this.mutatePanel = new RadialPanel(80f, 35f, this.radialBackgroundColor);
		foreach (StationType stationType in StationTypes.Enumerator())
		{
			IconButton iconButton = new IconButton(this.CreateStationIcon(stationType, (stationType != excludeType) ? global::UI.Constants.PERSISTENT_BLACK : this.City.Theme.UiGreyColor), 0f, this.buttonContext);
			iconButton.SignalRelease += this.MutateStationDelegate(stationType);
			this.mutatePanel.AddOption(iconButton, 50f);
		}
		Main.Instance.Scene.OverlayStage.AddChild(this.mutatePanel);
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00087FFC File Offset: 0x000861FC
	private void UpdateMutateMenu(StationType excludeType)
	{
		int num = 0;
		foreach (StationType stationType in StationTypes.Enumerator())
		{
			IconButton iconButton = this.mutatePanel[num] as IconButton;
			if (iconButton != null)
			{
				iconButton.Color = ((stationType != excludeType) ? global::UI.Constants.PERSISTENT_BLACK : this.City.Theme.UiGreyColor);
				num++;
			}
		}
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00088080 File Offset: 0x00086280
	private Button.TouchEventDelegate MutateStationDelegate(StationType type)
	{
		return delegate(Button x, FTouch touch)
		{
			if (this.currentStation.Type != type)
			{
				if (this.game.IsPaused)
				{
					this.currentStation.ScheduleTypeChange(type, 0);
				}
				else
				{
					this.currentStation.ScheduleTypeChange(type, Mathf.CeilToInt(this.City.Clock.GetAbsoluteHour(0f)));
				}
				Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
			}
			this.HandleTouchCanceled();
		};
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x000880A0 File Offset: 0x000862A0
	private void BuildCreateMenu()
	{
		this.createPanel = new RadialPanel(80f, 35f, this.radialBackgroundColor);
		foreach (StationType stationType in StationTypes.Enumerator())
		{
			IconButton iconButton = new IconButton(this.CreateStationIcon(stationType, global::UI.Constants.PERSISTENT_BLACK), 0f, this.buttonContext);
			iconButton.SignalRelease += this.CreateStationDelegate(stationType);
			this.createPanel.AddOption(iconButton, 50f);
		}
		Main.Instance.Scene.OverlayStage.AddChild(this.createPanel);
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x00088158 File Offset: 0x00086358
	private Icon CreateStationIcon(StationType type, CircadianColor color)
	{
		Vector2 zero = Vector2.zero;
		float num = 1f;
		if (type <= StationType.CROSS)
		{
			if (type != StationType.TRIANGLE)
			{
				if (type != StationType.SQUARE)
				{
					if (type == StationType.CROSS)
					{
						zero = new Vector2(0f, -0.03f);
					}
				}
				else
				{
					num = 0.92f;
					zero = new Vector2(0f, -0.06f);
				}
			}
			else
			{
				zero = new Vector2(0.01f, 0.1f);
			}
		}
		else if (type <= StationType.EGG)
		{
			if (type != StationType.DIAMOND)
			{
				if (type == StationType.EGG)
				{
					num = 0.95f;
					zero = new Vector2(0f, 0f);
				}
			}
			else
			{
				zero = new Vector2(0.05f, -0.03f);
			}
		}
		else if (type != StationType.GEM)
		{
			if (type == StationType.WEDGE)
			{
				zero = new Vector2(-0.02f, 0.02f);
			}
		}
		else
		{
			num = 0.94f;
			zero = new Vector2(0.06f, -0.07f);
		}
		Icon icon = new Icon(this.City.Theme, type, color, 1f * num, 1);
		icon.SetPosition(zero);
		return icon;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x0008826B File Offset: 0x0008646B
	private Button.TouchEventDelegate CreateStationDelegate(StationType type)
	{
		return delegate(Button x, FTouch touch)
		{
			if (this.stationPreview != null)
			{
				this.stationPreview.ScheduleTypeChange(type, 0);
				this.stationPreview.ForceActive(true);
				this.currentStation = this.stationPreview;
				this.stationPreview = null;
			}
			this.HideCreatePanel();
			this.HandleTouchCanceled();
			this.game.EditModeGrid.GenerateStationCircles(this.game.City, true);
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
		};
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x0008828C File Offset: 0x0008648C
	private void BuildLineMenu()
	{
		this.linePanel = new RadialPanel(80f, 35f, this.radialBackgroundColor);
		for (int i = 0; i < this.game.City.MaxLineCount; i++)
		{
			Color color = this.game.City.Theme.GetLineColor(i, false);
			IconButton iconButton = new IconButton(new Icon(this.City.Theme, Icon.Type.CIRCLE, new CircadianColor(color, false), false, 1f, 1), 0f, this.buttonContext);
			iconButton.SignalRelease += this.SwapLineColorDelegate(i);
			this.linePanel.AddOption(iconButton, 50f);
		}
		List<Icon> list = new List<Icon>
		{
			new Icon(this.City.Theme, Icon.Type.TRAIN_BUTTON, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1),
			new Icon(this.City.Theme, Icon.Type.DELETE_CROSS, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1)
		};
		List<Icon> list2 = new List<Icon>
		{
			new Icon(this.City.Theme, Icon.Type.LINE_BUTTON, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1),
			new Icon(this.City.Theme, Icon.Type.DELETE_CROSS, global::UI.Constants.PERSISTENT_BLACK, false, 1f, 1)
		};
		IconTogglebox iconTogglebox = new IconTogglebox(this.City.Theme, list2, 0, this.buttonContext, false);
		IconTogglebox iconTogglebox2 = new IconTogglebox(this.City.Theme, list, 0, this.buttonContext, false);
		iconTogglebox.SignalChange += this.DeleteLineDelegate(iconTogglebox2);
		this.linePanel.AddOption(iconTogglebox, 50f);
		iconTogglebox2.SignalChange += this.RemoveTrainsDelegate(iconTogglebox);
		this.linePanel.AddOption(iconTogglebox2, 50f);
		Main.Instance.Scene.OverlayStage.AddChild(this.linePanel);
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x00088474 File Offset: 0x00086674
	private void UpdateLineMenu()
	{
		for (int i = 0; i < this.linePanel.Count; i++)
		{
			IconButton iconButton = this.linePanel[i] as IconButton;
			IconTogglebox iconTogglebox = this.linePanel[i] as IconTogglebox;
			if (iconButton != null)
			{
				Color color = this.game.City.Theme.GetLineColor(i, false);
				iconButton.IconScale = ((this.CurrentLink.Line.Color == color) ? 0.5f : 1f);
			}
			else if (iconTogglebox != null)
			{
				iconTogglebox.State = 0;
			}
		}
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x0008851C File Offset: 0x0008671C
	private Button.TouchEventDelegate SwapLineColorDelegate(int colorIndex)
	{
		return delegate(Button x, FTouch touch)
		{
			Line line = this.currentLink.Line;
			Line line2 = null;
			for (int i = 0; i < this.game.City.LineCount; i++)
			{
				Line line3 = this.game.City.GetLine(i);
				if (line3.ColorIndex == colorIndex && !line3.IsMothballed)
				{
					line2 = this.game.City.GetLine(i);
					break;
				}
			}
			if (line2 != null)
			{
				line2.ColorIndex = line.ColorIndex;
				line2.Index = line.Index;
				line.ColorIndex = colorIndex;
				line.Index = colorIndex;
				line2.ScheduleAudioEvent(LineChangeType.StationAdded, null);
			}
			else
			{
				line.ScheduleAudioEvent(LineChangeType.Released, null);
				int index = line.Index;
				line.ColorIndex = colorIndex;
				line.Index = colorIndex;
				this.game.HudScreen.AssetPanel.SetLineOpen(index, false);
				this.game.HudScreen.AssetPanel.SetLineOpen(colorIndex, true);
			}
			line.ScheduleAudioEvent(LineChangeType.StationAdded, null);
			for (int j = 0; j < this.game.City.StationCount; j++)
			{
				Station station = this.game.City.GetStation(j);
				if (station.IsOnLine(line))
				{
					station.ShowHighlight(line, false);
				}
			}
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
			this.HandleTouchCanceled();
		};
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x0008853C File Offset: 0x0008673C
	private bool IsValidPosition(Vector2 position, ref Vector2 output)
	{
		float num = Mathf.Round(position.x / 50f) * 50f;
		float num2 = Mathf.Round(position.y / 50f) * 50f;
		output = new Vector2(num, num2);
		Rect playableArea = this.City.GetPlayableArea(-1f);
		Rect clockArea = this.City.GetClockArea(-1f);
		return !this.IsPointNearObstacle(output, 20f) && !this.City.IsPointWithinDistanceToStation(output, global::Constants.SANDBOX_STATION_PROXIMITY_DISTANCE) && playableArea.Contains(output) && !clockArea.Contains(output);
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x000885F4 File Offset: 0x000867F4
	private bool IsPointNearObstacle(Vector2 point, float radius)
	{
		if (this.City.Definition.IsUgc && this.City.Definition.AllowCreativeStationsInsideObstacles)
		{
			return false;
		}
		if (this.City.IsPointInObstacle(point))
		{
			return true;
		}
		for (int i = 0; i < 8; i++)
		{
			Vector2 vector = Direction.ToVector((CardinalDirection)i);
			if (this.City.IsPointInObstacle(point + vector * radius))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x00088668 File Offset: 0x00086868
	private Station PlaceStation(Vector2 position, StationType type)
	{
		if (this.IsValidPosition(position, ref position) && this.City.HasSpaceForNewStation)
		{
			return this.City.AddStation(type, Mathf.CeilToInt(this.City.Clock.GetAbsoluteHour(0f)) + 1, position, true, -1, false);
		}
		return null;
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x000886BB File Offset: 0x000868BB
	private void OnDeleteStationPressed(Button button, FTouch touch)
	{
		this.currentStation.RemoveStation();
		this.HandleTouchCanceled();
		Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x000886D9 File Offset: 0x000868D9
	private Togglebox.SignalDelegate DeleteLineDelegate(Togglebox trainDeleteTogglebox)
	{
		return delegate(Togglebox togglebox)
		{
			if (togglebox.State == 0)
			{
				this.CurrentLink.Line.Mothball();
				this.HandleTouchCanceled();
			}
			else
			{
				trainDeleteTogglebox.State = 0;
			}
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
		};
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x000886F9 File Offset: 0x000868F9
	private Togglebox.SignalDelegate RemoveTrainsDelegate(Togglebox lineDeleteTogglebox)
	{
		return delegate(Togglebox togglebox)
		{
			if (togglebox.State == 0)
			{
				Line line = this.CurrentLink.Line;
				for (int i = 0; i < line.TrainCount; i++)
				{
					line.GetTrain(i).MothballTrain();
				}
				this.HandleTouchCanceled();
			}
			else
			{
				lineDeleteTogglebox.State = 0;
			}
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
		};
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00088719 File Offset: 0x00086919
	private void OnMutateStationPressed(Button button, FTouch touch)
	{
		if (!this.mutatePanel.IsOpen)
		{
			this.ShowMutatePanel(0.2f);
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.Default);
		}
	}

	// Token: 0x04000D45 RID: 3397
	private Game game;

	// Token: 0x04000D46 RID: 3398
	private RadialPanel editPanel;

	// Token: 0x04000D47 RID: 3399
	private RadialPanel mutatePanel;

	// Token: 0x04000D48 RID: 3400
	private RadialPanel createPanel;

	// Token: 0x04000D49 RID: 3401
	private RadialPanel linePanel;

	// Token: 0x04000D4A RID: 3402
	private Station stationPreview;

	// Token: 0x04000D4B RID: 3403
	private BusterSprite deniedSprite;

	// Token: 0x04000D4C RID: 3404
	private static DeviceVariable<float> DeniedSpriteScale = new DeviceVariable<float>(new float[] { 1f, 2.5f });

	// Token: 0x04000D4D RID: 3405
	private CircadianColor radialBackgroundColor;

	// Token: 0x04000D4E RID: 3406
	private const float BUTTON_SCALE = 1f;

	// Token: 0x04000D4F RID: 3407
	private const float RADIAL_SIZE = 80f;

	// Token: 0x04000D50 RID: 3408
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x04000D51 RID: 3409
	private bool isZoomedIn;

	// Token: 0x04000D52 RID: 3410
	private StationEditor.PanelAnchor previousPanelAnchor = new StationEditor.PanelAnchor();

	// Token: 0x04000D53 RID: 3411
	private Station currentStation;

	// Token: 0x04000D54 RID: 3412
	private Link currentLink;

	// Token: 0x04000D55 RID: 3413
	private int currentStationPeeps;

	// Token: 0x04000D56 RID: 3414
	private int currentStationStartState;

	// Token: 0x020001E1 RID: 481
	private class PanelAnchor
	{
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x0008876E File Offset: 0x0008696E
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x00088776 File Offset: 0x00086976
		public Link LinkAnchor
		{
			get
			{
				return this.linkAnchor;
			}
			set
			{
				this.stationAnchor = null;
				this.linkAnchor = value;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x00088786 File Offset: 0x00086986
		// (set) Token: 0x06001672 RID: 5746 RVA: 0x0008878E File Offset: 0x0008698E
		public Station StationAnchor
		{
			get
			{
				return this.stationAnchor;
			}
			set
			{
				this.linkAnchor = null;
				this.stationAnchor = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x000887A0 File Offset: 0x000869A0
		public Vector2 Position
		{
			get
			{
				if (this.stationAnchor != null)
				{
					return this.stationAnchor.City.CityLayer.LocalToGlobal(this.stationAnchor.Position);
				}
				Vector2 linkMidpoint = MiddleEditTip.GetLinkMidpoint(this.linkAnchor);
				return this.linkAnchor.Line.City.CityLayer.LocalToGlobal(linkMidpoint);
			}
		}

		// Token: 0x04000D57 RID: 3415
		private Link linkAnchor;

		// Token: 0x04000D58 RID: 3416
		private Station stationAnchor;
	}
}
