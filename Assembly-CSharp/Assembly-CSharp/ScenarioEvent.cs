using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200014B RID: 331
public class ScenarioEvent
{
	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x06000E12 RID: 3602 RVA: 0x000525E9 File Offset: 0x000507E9
	// (set) Token: 0x06000E13 RID: 3603 RVA: 0x000525F1 File Offset: 0x000507F1
	public ScenarioEventType Type { get; private set; }

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x06000E14 RID: 3604 RVA: 0x000525FA File Offset: 0x000507FA
	// (set) Token: 0x06000E15 RID: 3605 RVA: 0x00052602 File Offset: 0x00050802
	public Vector2 Position { get; private set; }

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0005260B File Offset: 0x0005080B
	// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00052613 File Offset: 0x00050813
	public float Zoom { get; private set; }

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0005261C File Offset: 0x0005081C
	// (set) Token: 0x06000E19 RID: 3609 RVA: 0x00052624 File Offset: 0x00050824
	public bool IsPaused { get; private set; }

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0005262D File Offset: 0x0005082D
	// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00052635 File Offset: 0x00050835
	public int StationId { get; private set; }

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0005263E File Offset: 0x0005083E
	// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00052646 File Offset: 0x00050846
	public StationType StationType { get; private set; }

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0005264F File Offset: 0x0005084F
	// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00052657 File Offset: 0x00050857
	public bool ShowAlert { get; private set; }

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00052660 File Offset: 0x00050860
	// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00052668 File Offset: 0x00050868
	public bool IsComplaining { get; private set; }

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00052671 File Offset: 0x00050871
	// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00052679 File Offset: 0x00050879
	public bool IsVisible { get; private set; }

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00052682 File Offset: 0x00050882
	// (set) Token: 0x06000E25 RID: 3621 RVA: 0x0005268A File Offset: 0x0005088A
	public bool IsEnabled { get; private set; }

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00052693 File Offset: 0x00050893
	// (set) Token: 0x06000E27 RID: 3623 RVA: 0x0005269B File Offset: 0x0005089B
	public bool IsImmediate { get; private set; }

	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000526A4 File Offset: 0x000508A4
	// (set) Token: 0x06000E29 RID: 3625 RVA: 0x000526AC File Offset: 0x000508AC
	public bool IsRelative { get; private set; }

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000526B5 File Offset: 0x000508B5
	// (set) Token: 0x06000E2B RID: 3627 RVA: 0x000526BD File Offset: 0x000508BD
	public float Time { get; private set; }

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06000E2C RID: 3628 RVA: 0x000526C6 File Offset: 0x000508C6
	// (set) Token: 0x06000E2D RID: 3629 RVA: 0x000526CE File Offset: 0x000508CE
	public int Week { get; private set; }

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000526D7 File Offset: 0x000508D7
	// (set) Token: 0x06000E2F RID: 3631 RVA: 0x000526DF File Offset: 0x000508DF
	public float Score { get; private set; }

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000526E8 File Offset: 0x000508E8
	// (set) Token: 0x06000E31 RID: 3633 RVA: 0x000526F0 File Offset: 0x000508F0
	public float ActiveLineCount { get; private set; }

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06000E32 RID: 3634 RVA: 0x000526F9 File Offset: 0x000508F9
	// (set) Token: 0x06000E33 RID: 3635 RVA: 0x00052701 File Offset: 0x00050901
	public float ConnectedStationCount { get; private set; }

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0005270A File Offset: 0x0005090A
	// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00052712 File Offset: 0x00050912
	public float CrossingsOnActiveLinks { get; private set; }

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0005271B File Offset: 0x0005091B
	// (set) Token: 0x06000E37 RID: 3639 RVA: 0x00052723 File Offset: 0x00050923
	public int LocomotiveCount { get; private set; }

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0005272C File Offset: 0x0005092C
	// (set) Token: 0x06000E39 RID: 3641 RVA: 0x00052734 File Offset: 0x00050934
	public int StartCount { get; private set; }

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0005273D File Offset: 0x0005093D
	// (set) Token: 0x06000E3B RID: 3643 RVA: 0x00052745 File Offset: 0x00050945
	public int EndCount { get; private set; }

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0005274E File Offset: 0x0005094E
	// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00052756 File Offset: 0x00050956
	public AssetType Asset { get; private set; }

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0005275F File Offset: 0x0005095F
	// (set) Token: 0x06000E3F RID: 3647 RVA: 0x00052767 File Offset: 0x00050967
	public List<AssetType> Assets { get; private set; }

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00052770 File Offset: 0x00050970
	// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00052778 File Offset: 0x00050978
	public string Category { get; private set; }

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00052781 File Offset: 0x00050981
	// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00052789 File Offset: 0x00050989
	public string Action { get; private set; }

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00052792 File Offset: 0x00050992
	// (set) Token: 0x06000E45 RID: 3653 RVA: 0x0005279A File Offset: 0x0005099A
	public string Label { get; private set; }

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06000E46 RID: 3654 RVA: 0x000527A3 File Offset: 0x000509A3
	// (set) Token: 0x06000E47 RID: 3655 RVA: 0x000527AB File Offset: 0x000509AB
	public int Value { get; private set; }

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06000E48 RID: 3656 RVA: 0x000527B4 File Offset: 0x000509B4
	// (set) Token: 0x06000E49 RID: 3657 RVA: 0x000527BC File Offset: 0x000509BC
	public string MapId { get; private set; }

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000527C5 File Offset: 0x000509C5
	// (set) Token: 0x06000E4B RID: 3659 RVA: 0x000527CD File Offset: 0x000509CD
	public string ScenarioId { get; private set; }

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06000E4C RID: 3660 RVA: 0x000527D6 File Offset: 0x000509D6
	// (set) Token: 0x06000E4D RID: 3661 RVA: 0x000527DE File Offset: 0x000509DE
	public GameScreen GameScreen { get; private set; }

	// Token: 0x06000E4E RID: 3662 RVA: 0x000527E8 File Offset: 0x000509E8
	public ScenarioEvent()
	{
		this.IsRelative = false;
		this.Time = -1f;
		this.Week = -1;
		this.Score = -1f;
		this.ActiveLineCount = -1f;
		this.ConnectedStationCount = -1f;
		this.CrossingsOnActiveLinks = -1f;
		this.LocomotiveCount = -1;
		this.Zoom = -1f;
		this.GameScreen = GameScreen.None;
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0005285C File Offset: 0x00050A5C
	public static ScenarioEvent FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		string @string = jsonDictionary.GetString("type");
		if (@string == null)
		{
			return null;
		}
		ScenarioEvent scenarioEvent = new ScenarioEvent();
		scenarioEvent.Type = (ScenarioEventType)Enum.Parse(typeof(ScenarioEventType), @string);
		if (scenarioEvent.Type == ScenarioEventType.ANALYTICS_EVENT)
		{
			ScenarioEvent.ReadLabel(scenarioEvent, jsonDictionary);
			ScenarioEvent.ReadValue(scenarioEvent, jsonDictionary);
			if (ScenarioEvent.ReadCategory(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadAction(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_ORIGIN || scenarioEvent.Type == ScenarioEventType.SET_CITY_CENTRE || scenarioEvent.Type == ScenarioEventType.SET_SCORE_POSITION)
		{
			if (ScenarioEvent.ReadPosition(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_ZOOM)
		{
			if (ScenarioEvent.ReadZoom(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_ZOOM_TARGET)
		{
			if (ScenarioEvent.ReadZoom(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadTime(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_BUILD_TIP_TIMER || scenarioEvent.Type == ScenarioEventType.SET_EXTEND_LINE_TIP_TIMER || scenarioEvent.Type == ScenarioEventType.SET_MIDDLE_EDIT_TIP_TIMER || scenarioEvent.Type == ScenarioEventType.SET_PLACE_ASSET_TIP_TIMER)
		{
			if (ScenarioEvent.ReadTime(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_BACK_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_CLOCK_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_VCR_CONTROLS_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_SCORE_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_HUD_HANDLE_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_HUD_LINES_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_HUD_UNAVAILABLE_LINES_VISIBILITY || scenarioEvent.Type == ScenarioEventType.SET_HUD_PAUSE_VISIBILITY)
		{
			if (ScenarioEvent.ReadVisibility(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.PULSE_ASSET)
		{
			if (ScenarioEvent.ReadAsset(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadCounts(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_HUD_ASSETS_VISIBILITY)
		{
			ScenarioEvent.ReadAssets(scenarioEvent, jsonDictionary);
			ScenarioEvent.ReadImmediate(scenarioEvent, jsonDictionary);
			if (ScenarioEvent.ReadVisibility(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else if (scenarioEvent.Type == ScenarioEventType.SET_CLOCK)
		{
			if (ScenarioEvent.ReadIsPaused(scenarioEvent, jsonDictionary))
			{
				return scenarioEvent;
			}
		}
		else
		{
			if (scenarioEvent.Type == ScenarioEventType.FORCE_HUD_UP_ON_NEXT_LINE_OPEN || scenarioEvent.Type == ScenarioEventType.SKIP_TO_END_OF_WEEK)
			{
				return scenarioEvent;
			}
			if (scenarioEvent.Type == ScenarioEventType.FORCE_UPGRADES)
			{
				if (ScenarioEvent.ReadAssets(scenarioEvent, jsonDictionary))
				{
					return scenarioEvent;
				}
			}
			else if (scenarioEvent.Type == ScenarioEventType.SET_ASSET_PANEL_LOCKED || scenarioEvent.Type == ScenarioEventType.SET_AUTOMATIC_STATION_SPAWNING || scenarioEvent.Type == ScenarioEventType.SET_AUTOMATIC_PASSENGER_SPAWNING || scenarioEvent.Type == ScenarioEventType.SET_OVERCROWDING_ENABLED)
			{
				if (ScenarioEvent.ReadEnabled(scenarioEvent, jsonDictionary))
				{
					return scenarioEvent;
				}
			}
			else if (scenarioEvent.Type == ScenarioEventType.SPAWN_STATION)
			{
				if (ScenarioEvent.ReadStationId(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadStationType(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadPosition(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadShowAlert(scenarioEvent, jsonDictionary))
				{
					return scenarioEvent;
				}
			}
			else if (scenarioEvent.Type == ScenarioEventType.SPAWN_PASSENGER)
			{
				if (ScenarioEvent.ReadStationId(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadStationType(scenarioEvent, jsonDictionary) && ScenarioEvent.ReadComplaining(scenarioEvent, jsonDictionary))
				{
					return scenarioEvent;
				}
			}
			else
			{
				if (scenarioEvent.Type == ScenarioEventType.WAIT)
				{
					ScenarioEvent.ReadRelativity(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadTime(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadWeek(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadScore(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadActiveLineCount(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadZoom(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadConnectedStationCount(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadCrossingsOnActiveLinks(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadLocomotiveCount(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadGameScreen(scenarioEvent, jsonDictionary);
					return scenarioEvent;
				}
				if (scenarioEvent.Type == ScenarioEventType.SET_SCENARIO_ON_RESTART)
				{
					ScenarioEvent.ReadMap(scenarioEvent, jsonDictionary);
					ScenarioEvent.ReadScenario(scenarioEvent, jsonDictionary);
					return scenarioEvent;
				}
				if (scenarioEvent.Type == ScenarioEventType.TUTORIAL_COMPLETE || scenarioEvent.Type == ScenarioEventType.FORCE_HUD_DOWN || scenarioEvent.Type == ScenarioEventType.RESET_TIPS || scenarioEvent.Type == ScenarioEventType.RESET_CHOSEN_ASSETS)
				{
					return scenarioEvent;
				}
			}
		}
		return null;
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x00052BA0 File Offset: 0x00050DA0
	private static bool ReadCategory(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("category");
		if (@string == null)
		{
			return false;
		}
		newEvent.Category = @string;
		return true;
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x00052BC8 File Offset: 0x00050DC8
	private static bool ReadAction(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("action");
		if (@string == null)
		{
			return false;
		}
		newEvent.Action = @string;
		return true;
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x00052BF0 File Offset: 0x00050DF0
	private static bool ReadLabel(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("label");
		if (@string == null)
		{
			newEvent.Label = "";
			return false;
		}
		newEvent.Label = @string;
		return true;
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x00052C21 File Offset: 0x00050E21
	private static bool ReadValue(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("value"))
		{
			newEvent.Value = -1;
			return false;
		}
		newEvent.Value = jsonDictionary.GetInt("value", 0);
		return true;
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x00052C4C File Offset: 0x00050E4C
	private static bool ReadPosition(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		JSON.Array array = jsonDictionary.GetArray("position");
		if (array == null || array.Count != 2)
		{
			return false;
		}
		newEvent.Position = new Vector2(array.GetFloat(0), array.GetFloat(1));
		return true;
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x00052C8D File Offset: 0x00050E8D
	private static bool ReadZoom(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.Zoom = jsonDictionary.GetFloat("zoom", 0f);
		return true;
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x00052CA6 File Offset: 0x00050EA6
	private static bool ReadEnabled(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.IsEnabled = jsonDictionary.GetBool("isEnabled");
		return true;
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x00052CBA File Offset: 0x00050EBA
	private static bool ReadImmediate(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary.ContainsKey("isImmediate"))
		{
			newEvent.IsImmediate = jsonDictionary.GetBool("isImmediate");
		}
		else
		{
			newEvent.IsImmediate = true;
		}
		return true;
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x00052CE4 File Offset: 0x00050EE4
	private static bool ReadIsPaused(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.IsPaused = jsonDictionary.GetBool("isPaused");
		return true;
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x00052CF8 File Offset: 0x00050EF8
	public static bool ReadVisibility(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.IsVisible = jsonDictionary.GetBool("isVisible");
		return true;
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x00052D0C File Offset: 0x00050F0C
	private static bool ReadStationId(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.StationId = jsonDictionary.GetInt("stationId", 0);
		return true;
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x00052D24 File Offset: 0x00050F24
	private static bool ReadStationType(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("stationType");
		if (@string == null)
		{
			return false;
		}
		newEvent.StationType = (StationType)Enum.Parse(typeof(StationType), @string);
		return true;
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x00052D5E File Offset: 0x00050F5E
	private static bool ReadShowAlert(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.ShowAlert = jsonDictionary.GetBool("showAlert");
		return true;
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x00052D72 File Offset: 0x00050F72
	private static bool ReadComplaining(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.IsComplaining = jsonDictionary.GetBool("isComplaining");
		return true;
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x00052D86 File Offset: 0x00050F86
	private static bool ReadRelativity(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		newEvent.IsRelative = jsonDictionary.GetBool("isRelative");
		return true;
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x00052D9A File Offset: 0x00050F9A
	private static bool ReadTime(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("time"))
		{
			return false;
		}
		newEvent.Time = jsonDictionary.GetFloat("time", 0f);
		return true;
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x00052DC2 File Offset: 0x00050FC2
	private static bool ReadWeek(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("week"))
		{
			return false;
		}
		newEvent.Week = jsonDictionary.GetInt("week", 0);
		return true;
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x00052DE6 File Offset: 0x00050FE6
	private static bool ReadActiveLineCount(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("activeLineCount"))
		{
			return false;
		}
		newEvent.ActiveLineCount = (float)jsonDictionary.GetInt("activeLineCount", 0);
		return true;
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x00052E0B File Offset: 0x0005100B
	private static bool ReadScore(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("score"))
		{
			return false;
		}
		newEvent.Score = (float)jsonDictionary.GetInt("score", 0);
		return true;
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x00052E30 File Offset: 0x00051030
	private static bool ReadConnectedStationCount(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("connectedStationCount"))
		{
			return false;
		}
		newEvent.ConnectedStationCount = (float)jsonDictionary.GetInt("connectedStationCount", 0);
		return true;
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x00052E55 File Offset: 0x00051055
	private static bool ReadCrossingsOnActiveLinks(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("crossingsOnActiveLinks"))
		{
			return false;
		}
		newEvent.CrossingsOnActiveLinks = (float)jsonDictionary.GetInt("crossingsOnActiveLinks", 0);
		return true;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x00052E7A File Offset: 0x0005107A
	private static bool ReadLocomotiveCount(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("locomotiveCount"))
		{
			return false;
		}
		newEvent.LocomotiveCount = jsonDictionary.GetInt("locomotiveCount", 0);
		return true;
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x00052EA0 File Offset: 0x000510A0
	private static bool ReadCounts(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("startCount") || !jsonDictionary.ContainsKey("endCount"))
		{
			return false;
		}
		newEvent.StartCount = jsonDictionary.GetInt("startCount", 0);
		newEvent.EndCount = jsonDictionary.GetInt("endCount", 0);
		return true;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x00052EEE File Offset: 0x000510EE
	private static bool ReadAsset(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("asset"))
		{
			return false;
		}
		newEvent.Asset = (AssetType)Enum.Parse(typeof(AssetType), jsonDictionary.GetString("asset"));
		return true;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x00052F28 File Offset: 0x00051128
	private static bool ReadAssets(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("assets"))
		{
			return false;
		}
		List<AssetType> list = new List<AssetType>();
		JSON.Array array = jsonDictionary.GetArray("assets");
		for (int i = 0; i < array.Count; i++)
		{
			list.Add((AssetType)Enum.Parse(typeof(AssetType), array.GetString(i)));
		}
		newEvent.Assets = list;
		return true;
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x00052F90 File Offset: 0x00051190
	private static bool ReadMap(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("mapId");
		if (@string == null)
		{
			return false;
		}
		newEvent.MapId = @string;
		return true;
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x00052FB8 File Offset: 0x000511B8
	private static bool ReadScenario(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("scenarioId");
		if (@string == null)
		{
			return false;
		}
		newEvent.ScenarioId = @string;
		return true;
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x00052FDE File Offset: 0x000511DE
	private static bool ReadGameScreen(ScenarioEvent newEvent, JSON.Dictionary jsonDictionary)
	{
		if (!jsonDictionary.ContainsKey("screen"))
		{
			return false;
		}
		newEvent.GameScreen = (GameScreen)Enum.Parse(typeof(GameScreen), jsonDictionary.GetString("screen"));
		return true;
	}
}
