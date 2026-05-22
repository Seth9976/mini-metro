using System;
using System.Collections.Generic;
using UI;

// Token: 0x020001B0 RID: 432
public class AssetPanel
{
	// Token: 0x060013A7 RID: 5031 RVA: 0x00075127 File Offset: 0x00073327
	public AssetPanel(Frame frame, Game game)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Mobile) != (DeviceTraits)0)
		{
			this.CreateWingToolbars(frame, game);
			return;
		}
		this.CreateLowerToolbar(frame, game, false);
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0007515C File Offset: 0x0007335C
	public void SetToolbarOffset(int offset)
	{
		foreach (AssetToolbar assetToolbar in this.toolbars)
		{
			assetToolbar.AdditionalButtonOffset = offset;
		}
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x000751B0 File Offset: 0x000733B0
	public AssetToolbar GetToolbar(AssetToolbarContent content)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			if ((this.toolbars[i].Content & content) == content)
			{
				return this.toolbars[i];
			}
		}
		return null;
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x000751F8 File Offset: 0x000733F8
	public void Restart()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Restart();
		}
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0007522C File Offset: 0x0007342C
	public void Sync()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Sync();
		}
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x00075260 File Offset: 0x00073460
	public void Show(bool snap = false)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Show(snap);
		}
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x00075298 File Offset: 0x00073498
	public void Hide()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Hide();
		}
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x000752CC File Offset: 0x000734CC
	public void Update(TimeInterval time)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Update(time);
		}
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x00075304 File Offset: 0x00073504
	public void LateUpdate()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].LateUpdate();
		}
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x00075338 File Offset: 0x00073538
	public FSingleTouchableInterface HandleSingleTouchBegan(FTouch touch)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			if (this.toolbars[i].HandleSingleTouchBegan(touch))
			{
				return this.toolbars[i];
			}
		}
		return null;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x00075380 File Offset: 0x00073580
	public void ResetButtonContext()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].ResetButtonContext();
		}
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x000753B4 File Offset: 0x000735B4
	public void AddAsset(AssetType assetType, bool snap)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].AddAsset(assetType, snap);
		}
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x000753EC File Offset: 0x000735EC
	public void UpdateAsset(AssetType assetType, bool snap)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].UpdateAsset(assetType, snap);
		}
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x00075424 File Offset: 0x00073624
	public void SetAssetAlert(AssetType assetType, bool isAlerting)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].SetAssetAlert(assetType, isAlerting);
		}
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0007545C File Offset: 0x0007365C
	public void DeselectAllLines()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].DeselectAllLines();
		}
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x00075490 File Offset: 0x00073690
	public void HideButtonCounts()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].HideButtonCounts();
		}
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x000754C4 File Offset: 0x000736C4
	public void ShowButtonCounts()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].ShowButtonCounts();
		}
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x000754F8 File Offset: 0x000736F8
	public void ForceUpOnNextLineOpen()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].ForceUpOnNextLineOpen();
		}
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x0007552C File Offset: 0x0007372C
	public void ScheduleAudioEvents(float latency)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].ScheduleAudioEvents(latency);
		}
	}

	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x060013BA RID: 5050 RVA: 0x00075561 File Offset: 0x00073761
	// (set) Token: 0x060013BB RID: 5051 RVA: 0x00075574 File Offset: 0x00073774
	public bool IsHandleVisible
	{
		get
		{
			return this.toolbars[0].IsHandleVisible;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].IsHandleVisible = value;
			}
		}
	}

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x060013BC RID: 5052 RVA: 0x000755A9 File Offset: 0x000737A9
	// (set) Token: 0x060013BD RID: 5053 RVA: 0x000755BC File Offset: 0x000737BC
	public bool AreLinesVisible
	{
		get
		{
			return this.toolbars[0].AreLinesVisible;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].AreLinesVisible = value;
			}
		}
	}

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x060013BE RID: 5054 RVA: 0x000755F1 File Offset: 0x000737F1
	// (set) Token: 0x060013BF RID: 5055 RVA: 0x00075604 File Offset: 0x00073804
	public bool AreUnavailableLinesVisible
	{
		get
		{
			return this.toolbars[0].AreUnavailableLinesVisible;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].AreUnavailableLinesVisible = value;
			}
		}
	}

	// Token: 0x170005A1 RID: 1441
	// (set) Token: 0x060013C0 RID: 5056 RVA: 0x0007563C File Offset: 0x0007383C
	public bool AreAssetsVisible
	{
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].AreAssetsVisible = value;
			}
		}
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x00075674 File Offset: 0x00073874
	public AssetButton GetButton(AssetType assetType)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			AssetButton button = this.toolbars[i].GetButton(assetType);
			if (button != null)
			{
				return button;
			}
		}
		return null;
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x000756B0 File Offset: 0x000738B0
	public LineButton GetButton(int lineIndex)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			LineButton button = this.toolbars[i].GetButton(lineIndex);
			if (button != null)
			{
				return button;
			}
		}
		return null;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x000756EC File Offset: 0x000738EC
	public void PulseAsset(AssetType type, int startCount = -1, int endCount = -1)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].PulseAsset(type, startCount, endCount);
		}
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x00075724 File Offset: 0x00073924
	public void SnapUp()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].SnapUp();
		}
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x060013C6 RID: 5062 RVA: 0x00075790 File Offset: 0x00073990
	// (set) Token: 0x060013C5 RID: 5061 RVA: 0x00075758 File Offset: 0x00073958
	public bool IsUp
	{
		get
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				if (this.toolbars[i].IsUp)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].IsUp = value;
			}
		}
	}

	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x060013C7 RID: 5063 RVA: 0x000757CC File Offset: 0x000739CC
	// (set) Token: 0x060013C8 RID: 5064 RVA: 0x00075808 File Offset: 0x00073A08
	public bool IsForcedUp
	{
		get
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				if (this.toolbars[i].IsForcedUp)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				this.toolbars[i].IsForcedUp = value;
			}
		}
	}

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00075840 File Offset: 0x00073A40
	// (set) Token: 0x060013CA RID: 5066 RVA: 0x00075888 File Offset: 0x00073A88
	public bool IsPinned
	{
		get
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				DragHandle handle = this.toolbars[i].Handle;
				if (handle != null)
				{
					return handle.LockButton.IsPinned;
				}
			}
			return false;
		}
		set
		{
			for (int i = 0; i < this.toolbars.Count; i++)
			{
				DragHandle handle = this.toolbars[i].Handle;
				if (handle != null)
				{
					handle.LockButton.IsPinned = value;
				}
			}
		}
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x000758CC File Offset: 0x00073ACC
	public bool IsAssetVisible(AssetType type)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			if (this.toolbars[i].IsAssetVisible(type))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x00075908 File Offset: 0x00073B08
	public void SetAssetVisible(AssetType type, bool visible, bool applyImmediately = true)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].SetAssetVisible(type, visible, applyImmediately);
		}
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x00075940 File Offset: 0x00073B40
	public void SetLineOpen(int lineIndex, bool isOpen)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].SetLineOpen(lineIndex, isOpen);
		}
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x00075978 File Offset: 0x00073B78
	public void Pulse()
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].Pulse();
		}
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x000759AC File Offset: 0x00073BAC
	public void HandleScreenTransition(Screen oldScreen, Screen newScreen)
	{
		for (int i = 0; i < this.toolbars.Count; i++)
		{
			this.toolbars[i].HandleScreenTransition(oldScreen, newScreen);
		}
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x000759E4 File Offset: 0x00073BE4
	private void CreateWingToolbars(Frame frame, Game game)
	{
		AssetToolbar assetToolbar = new AssetToolbar(game, AssetToolbarContent.Asset, CardinalDirection.WEST, true);
		this.toolbars.Add(assetToolbar);
		frame.AddPanel(assetToolbar);
		assetToolbar = new AssetToolbar(game, AssetToolbarContent.Line, CardinalDirection.EAST, true);
		this.toolbars.Add(assetToolbar);
		frame.AddPanel(assetToolbar);
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x00075A2C File Offset: 0x00073C2C
	private void CreateLowerToolbar(Frame frame, Game game, bool isLocked)
	{
		AssetToolbar assetToolbar = new AssetToolbar(game, AssetToolbarContent.Asset | AssetToolbarContent.Line, CardinalDirection.SOUTH, isLocked);
		this.toolbars.Add(assetToolbar);
		frame.AddPanel(assetToolbar, assetToolbar.GetPosition());
	}

	// Token: 0x04000BA1 RID: 2977
	private List<AssetToolbar> toolbars = new List<AssetToolbar>();
}
