using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020001D3 RID: 467
public class NewAssetScreen : BlurredInGameScreen
{
	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x060015B0 RID: 5552 RVA: 0x0000F230 File Offset: 0x0000D430
	protected override bool AssetPanelShouldBeVisible
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00081A54 File Offset: 0x0007FC54
	public NewAssetScreen(Game game)
		: base(game)
	{
		bool flag = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
		this.textPanel = new Panel(this.theme, NewAssetScreen.PanelWidth, false, null);
		this.title = this.textPanel.AddTitle(new StringKey(StringId.WEEK, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.WEEK,
			2.ToString()
		} }), NewAssetScreen.TitleFont, TextHeight.LINE, 10f, 10f, 1);
		this.assetBlurb = this.textPanel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), FontDatabase.UseBigFonts ? NewAssetScreen.ParagraphFontBig : NewAssetScreen.ParagraphFont, TextJustification.Left, 4f, 4f);
		this.textPanel.Build(0f, 1f);
		base.Frame.AddPanel(this.textPanel, NewAssetScreen.TextPosition);
		if (flag)
		{
			this.title.anchorX = 1f;
			this.title.x += NewAssetScreen.PanelWidth;
			this.assetBlurb.anchorX = 1f;
			this.assetBlurb.x += NewAssetScreen.PanelWidth;
		}
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x00081BD3 File Offset: 0x0007FDD3
	public int GetChosenAssetCount(AssetType type)
	{
		return this.chosenAssetsCount[(int)type];
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x00081BE0 File Offset: 0x0007FDE0
	public override void HandleLocaleChanged(Locale newLocale)
	{
		StringKey stringKey;
		if (this.subjectGame.AreAwardsBasedOnMilestones)
		{
			stringKey = new StringKey(StringId.EFFICIENCY_MILESTONE, null);
		}
		else
		{
			stringKey = new StringKey(StringId.WEEK, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.WEEK,
				(this.subjectGame.City.Clock.ClosestWeek + 1).ToString()
			} });
		}
		this.title.SetText(newLocale.GetString(stringKey));
		float num = Math.Max(this.title.textRect.width, this.textPanel.Dimensions.width);
		this.textPanel.SetPosition(new Vector2(-num * 0.5f, this.textPanel.GetPosition().y));
		if (this.newAssetPanel != null)
		{
			this.newAssetPanel.HandleLocaleChanged(newLocale);
		}
		if (this.assetBlurb != null)
		{
			this.assetBlurb.SetText(newLocale.GetString(this.blurbKey));
		}
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x00081CDC File Offset: 0x0007FEDC
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		for (int i = 0; i < this.chosenAssetsCount.Length; i++)
		{
			this.chosenAssetsCount[i] = 0;
		}
		StringKey stringKey;
		if (this.subjectGame.AreAwardsBasedOnMilestones)
		{
			stringKey = new StringKey(StringId.EFFICIENCY_MILESTONE, null);
		}
		else
		{
			stringKey = new StringKey(StringId.WEEK, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.WEEK,
				(this.subjectGame.City.Clock.ClosestWeek + 1).ToString()
			} });
		}
		this.title.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(stringKey));
		float num = Math.Max(this.title.textRect.width, this.textPanel.Dimensions.width);
		this.textPanel.SetPosition(new Vector2(-num * 0.5f, this.textPanel.GetPosition().y));
		this.assetChoiceCount = this.subjectGame.PendingAssetCount;
		this.ConfigureLocomotiveChoices(this.subjectGame.PendingLocomotiveCount);
		if (this.locomotiveChoiceCount > 0)
		{
			this.BuildLocomotivePanel();
		}
		else if (this.subjectGame.City.Definition.IsUgc && this.subjectGame.City.Definition.CustomUpgradeDefinitions != null)
		{
			for (int j = 1; j < this.subjectGame.City.Definition.CustomUpgradeDefinitions.Count; j++)
			{
				this.BuildCustomAssetsPanel(j);
			}
		}
		else
		{
			this.BuildAssetsPanel();
		}
		if (this.subjectGame.ForcedAssets != null)
		{
			List<AssetType> forcedAssets = this.subjectGame.ForcedAssets;
			this.fixedAssetChoices = new List<UpgradeDefinition>();
			for (int k = 0; k < forcedAssets.Count; k++)
			{
				for (int l = 0; l < this.subjectGame.City.Definition.GetUnlockableUpgradeCount(1); l++)
				{
					UpgradeDefinition unlockableUpgrade = this.subjectGame.City.Definition.GetUnlockableUpgrade(1, l);
					if (unlockableUpgrade.Type == forcedAssets[k])
					{
						this.fixedAssetChoices.Add(unlockableUpgrade);
						break;
					}
				}
			}
			this.subjectGame.ForcedAssets = null;
		}
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x00081F14 File Offset: 0x00080114
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.subjectGame.StartWeek();
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00081F28 File Offset: 0x00080128
	private void ConfigureLocomotiveChoices(int newAssetCount)
	{
		if (newAssetCount <= 0)
		{
			this.locomotiveChoiceCount = 0;
			return;
		}
		this.locomotiveChoiceCount = 1;
		CityDefinition definition = this.subjectGame.City.Definition;
		int unlockableUpgradeCount = definition.GetUnlockableUpgradeCount(0);
		int num = this.AvailableLocomotives;
		if (num <= 0)
		{
			this.locomotiveChoiceCount = 0;
			return;
		}
		if (unlockableUpgradeCount <= 1)
		{
			this.locomotiveChoiceCount = 1;
			UpgradeDefinition unlockableUpgrade = definition.GetUnlockableUpgrade(0, 0);
			if (unlockableUpgrade.Type != AssetType.None)
			{
				int num2 = newAssetCount;
				if (!this.subjectGame.AreAwardsBasedOnMilestones)
				{
					num2 = unlockableUpgrade.Count * newAssetCount;
				}
				if (this.subjectGame.City != null && this.subjectGame.City.Definition.IsUgc && !this.subjectGame.AreAwardsBasedOnMilestones)
				{
					num2 = unlockableUpgrade.Count;
				}
				num2 = Mathf.Min(num2, num);
				this.fixedLocomotiveChoices.Add(new NewAssetScreen.AssetChoice(unlockableUpgrade.Type, num2));
			}
			return;
		}
		if (this.subjectGame.AreAwardsBasedOnMilestones)
		{
			int num3 = 0;
			while (num3 < newAssetCount && num > 0)
			{
				int num4 = 0;
				for (int i = 0; i < unlockableUpgradeCount; i++)
				{
					UpgradeDefinition unlockableUpgrade2 = definition.GetUnlockableUpgrade(0, i);
					int num5 = 0;
					for (int j = 0; j < this.fixedLocomotiveChoices.Count; j++)
					{
						if (this.fixedLocomotiveChoices[j].Type == unlockableUpgrade2.Type)
						{
							num5 = this.fixedLocomotiveChoices[j].Count;
							break;
						}
					}
					int num6 = (this.subjectGame.AssetDatabase.GetChosenAssets(unlockableUpgrade2.Type) + num5 + (unlockableUpgrade2.Count - 1)) / unlockableUpgrade2.Count;
					if (num6 > num4)
					{
						num4 = num6;
					}
				}
				AssetType assetType = AssetType.None;
				int num7 = 0;
				for (int k = 0; k < unlockableUpgradeCount; k++)
				{
					UpgradeDefinition unlockableUpgrade3 = definition.GetUnlockableUpgrade(0, k);
					int num8 = 0;
					for (int l = 0; l < this.fixedLocomotiveChoices.Count; l++)
					{
						if (this.fixedLocomotiveChoices[l].Type == unlockableUpgrade3.Type)
						{
							num8 = this.fixedLocomotiveChoices[l].Count;
							break;
						}
					}
					int num9 = unlockableUpgrade3.Count * num4 - (this.subjectGame.AssetDatabase.GetChosenAssets(unlockableUpgrade3.Type) + num8);
					if (assetType == AssetType.None || num9 > num7)
					{
						assetType = unlockableUpgrade3.Type;
						num7 = num9;
					}
				}
				bool flag = false;
				for (int m = 0; m < this.fixedLocomotiveChoices.Count; m++)
				{
					if (this.fixedLocomotiveChoices[m].Type == assetType)
					{
						flag = true;
						this.fixedLocomotiveChoices[m] = new NewAssetScreen.AssetChoice(assetType, this.fixedLocomotiveChoices[m].Count + 1);
						break;
					}
				}
				if (!flag)
				{
					this.fixedLocomotiveChoices.Add(new NewAssetScreen.AssetChoice(assetType, 1));
				}
				num--;
				num3++;
			}
			this.locomotiveChoiceCount = this.fixedLocomotiveChoices.Count;
			return;
		}
		this.locomotiveChoiceCount = Mathf.Min(num, Mathf.Min(newAssetCount, 1));
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x0008224C File Offset: 0x0008044C
	private void BuildLocomotivePanel()
	{
		if (this.newAssetPanel != null)
		{
			base.Frame.RemovePanel(this.newAssetPanel, false);
		}
		this.newAssetPanel = new NewAssetPanel(this.theme);
		int num = Mathf.Max(1, this.AvailableLocomotives);
		if (this.fixedLocomotiveChoices.Count > 0)
		{
			int num2 = 0;
			for (int i = 1; i < this.fixedLocomotiveChoices.Count; i++)
			{
				if (this.fixedLocomotiveChoices[i].Type < this.fixedLocomotiveChoices[num2].Type)
				{
					num2 = i;
				}
			}
			int num3 = Mathf.Min(num, this.fixedLocomotiveChoices[num2].Count);
			this.newAssetPanel.AddButton(this.subjectGame.City, this.fixedLocomotiveChoices[num2].Type, num3);
			this.blurbKey = new StringKey(StringId.NEW_LOCOMOTIVE_BLURB, num3, null);
			this.fixedLocomotiveChoices.RemoveAt(num2);
		}
		else
		{
			List<UpgradeDefinition> assets = this.GetAssets(0);
			for (int j = 0; j < assets.Count; j++)
			{
				this.newAssetPanel.AddButton(this.subjectGame.City, assets[j].Type, Mathf.Min(num, assets[j].Count));
			}
			if (assets.Count == 1)
			{
				this.blurbKey = new StringKey(StringId.NEW_LOCOMOTIVE_BLURB, Mathf.Min(num, assets[0].Count), null);
			}
			else
			{
				this.blurbKey = new StringKey(StringId.NEW_LOCOMOTIVE_CHOICE_BLURB, null);
			}
		}
		NewAssetPanel newAssetPanel = this.newAssetPanel;
		newAssetPanel.SignalAsset = (NewAssetPanel.SignalAssetDelegate)Delegate.Combine(newAssetPanel.SignalAsset, new NewAssetPanel.SignalAssetDelegate(this.OnAsset));
		this.newAssetPanel.Build(0.5f, 0.5f);
		base.Frame.AddPanel(this.newAssetPanel, NewAssetScreen.AssetPosition);
		this.assetBlurb.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(this.blurbKey));
		this.locomotiveChoiceCount--;
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x00082470 File Offset: 0x00080670
	private void BuildAssetsPanel()
	{
		if (this.newAssetPanel != null)
		{
			base.Frame.RemovePanel(this.newAssetPanel, false);
		}
		List<UpgradeDefinition> assets;
		if (this.fixedAssetChoices == null)
		{
			assets = this.GetAssets(1);
		}
		else
		{
			assets = this.fixedAssetChoices;
			this.fixedAssetChoices = null;
		}
		this.newAssetPanel = new NewAssetPanel(this.theme);
		NewAssetPanel newAssetPanel = this.newAssetPanel;
		newAssetPanel.SignalAsset = (NewAssetPanel.SignalAssetDelegate)Delegate.Combine(newAssetPanel.SignalAsset, new NewAssetPanel.SignalAssetDelegate(this.OnAsset));
		for (int i = 0; i < assets.Count; i++)
		{
			this.newAssetPanel.AddButton(this.subjectGame.City, assets[i].Type, assets[i].Count);
		}
		this.newAssetPanel.Build(0.5f, 0.5f);
		base.Frame.AddPanel(this.newAssetPanel, NewAssetScreen.AssetPosition);
		this.blurbKey = ((assets.Count == 1) ? StringId.NEW_ASSET_BLURB : StringId.NEW_ASSETS_BLURB);
		LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(this.blurbKey);
		if (this.assetChoiceCount > 1)
		{
			StringKey stringKey = new StringKey(StringId.NEW_ASSET_REMAINING, this.assetChoiceCount, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.NUM,
				this.assetChoiceCount.ToString()
			} });
			@string.localString = @string.localString + " " + LocaleDatabase.Instance.CurrentLocale.GetString(stringKey).localString;
		}
		this.assetBlurb.SetText(@string);
		this.assetChoiceCount--;
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x0008260C File Offset: 0x0008080C
	public void OnAsset(NewAssetButton button)
	{
		this.chosenAssetsCount[(int)button.Type] += button.Count;
		new AnimatedAssetCircle(this.subjectGame, button);
		for (int i = 0; i < button.Count; i++)
		{
			this.subjectGame.City.UnlockUpgrade(0, button.Type);
		}
		Profile.Instance.SetAssetChosen(button.Type);
		if (this.locomotiveChoiceCount > 0 && this.AvailableLocomotives > 0)
		{
			this.BuildLocomotivePanel();
			return;
		}
		if (this.assetChoiceCount <= 0)
		{
			this.subjectGame.Screen = GameScreen.None;
			return;
		}
		if (!this.subjectGame.City.Definition.IsUgc || this.subjectGame.City.Definition.CustomUpgradeDefinitions == null)
		{
			this.BuildAssetsPanel();
			return;
		}
		if (this.subjectGame.City.Definition.CustomUpgradeDefinitions.Count <= 1)
		{
			this.subjectGame.Screen = GameScreen.None;
			return;
		}
		int num = this.subjectGame.City.Definition.CustomUpgradeDefinitions.Count - 1;
		int num2 = this.assetChoiceCount % num;
		int num3;
		if (num2 == 0)
		{
			num3 = 1;
		}
		else
		{
			num3 = num - num2 + 1;
		}
		this.BuildCustomAssetsPanel(num3);
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x00082748 File Offset: 0x00080948
	private List<UpgradeDefinition> GetAssets(int assetGroupIndex)
	{
		List<UpgradeDefinition> list = new List<UpgradeDefinition>();
		int num = 0;
		for (int i = 0; i < this.subjectGame.City.Definition.GetUnlockableUpgradeCount(assetGroupIndex); i++)
		{
			UpgradeDefinition unlockableUpgrade = this.subjectGame.City.Definition.GetUnlockableUpgrade(assetGroupIndex, i);
			if (unlockableUpgrade.AnyLeft(this.subjectGame) && unlockableUpgrade.Type == AssetType.Crossing)
			{
				num = unlockableUpgrade.NumLeft(this.subjectGame);
			}
		}
		float num2 = this.subjectGame.Random.Range(1f);
		if (num > 0)
		{
			bool flag = false;
			int availableAssets = this.subjectGame.AssetDatabase.GetAvailableAssets(AssetType.Crossing);
			if (availableAssets == 0)
			{
				float num3 = 0.7f;
				for (int j = 0; j < this.subjectGame.City.StationCount; j++)
				{
					if (this.subjectGame.City.GetStation(j).LinkStops.Count == 0)
					{
						num3 = 0.95f;
						break;
					}
				}
				flag = num2 < num3;
			}
			else if (availableAssets == 1)
			{
				flag = num2 < 0.4f;
			}
			if (flag)
			{
				list.Add(this.subjectGame.City.Definition.GetUnlockableUpgrade(assetGroupIndex, AssetType.Crossing));
			}
		}
		List<UpgradeDefinition> list2 = new List<UpgradeDefinition>();
		float num4 = 0f;
		for (int k = 0; k < this.subjectGame.City.Definition.GetUnlockableUpgradeCount(assetGroupIndex); k++)
		{
			UpgradeDefinition unlockableUpgrade2 = this.subjectGame.City.Definition.GetUnlockableUpgrade(assetGroupIndex, k);
			if (!list.Contains(unlockableUpgrade2) && unlockableUpgrade2.AnyLeft(this.subjectGame) && unlockableUpgrade2.Week <= this.subjectGame.City.Clock.Week + 1 && (unlockableUpgrade2.MaxWeek >= this.subjectGame.City.Clock.Week || unlockableUpgrade2.MaxWeek == 0) && (unlockableUpgrade2.Type != AssetType.Line || this.subjectGame.AssetDatabase.GetTotalAssets(AssetType.Line) + unlockableUpgrade2.Count <= this.subjectGame.City.Definition.LineCount))
			{
				list2.Add(unlockableUpgrade2);
				num4 += unlockableUpgrade2.Weight;
			}
		}
		int num5 = Math.Min(2 - list.Count, list2.Count);
		if (this.subjectGame.City.Definition.IsUgc && this.subjectGame.City.Definition.NumberUpgradeOptions != null)
		{
			num5 = Math.Min(this.subjectGame.City.Definition.NumberUpgradeOptions[assetGroupIndex] - list.Count, list2.Count);
		}
		for (int l = 0; l < num5; l++)
		{
			float num6 = this.subjectGame.Random.Range(num4);
			foreach (UpgradeDefinition upgradeDefinition in list2)
			{
				num6 -= upgradeDefinition.Weight;
				if (num6 <= 0f)
				{
					list.Add(upgradeDefinition);
					list2.Remove(upgradeDefinition);
					num4 -= upgradeDefinition.Weight;
					break;
				}
			}
		}
		list.Sort();
		return list;
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x00082A94 File Offset: 0x00080C94
	private void BuildCustomAssetsPanel(int panelNumber)
	{
		global::Metro.Debug.Assert(panelNumber > 0);
		if (this.newAssetPanel != null)
		{
			base.Frame.RemovePanel(this.newAssetPanel, false);
		}
		List<UpgradeDefinition> assets;
		if (this.fixedAssetChoices == null)
		{
			assets = this.GetAssets(panelNumber);
		}
		else
		{
			assets = this.fixedAssetChoices;
			this.fixedAssetChoices = null;
		}
		this.newAssetPanel = new NewAssetPanel(this.theme);
		NewAssetPanel newAssetPanel = this.newAssetPanel;
		newAssetPanel.SignalAsset = (NewAssetPanel.SignalAssetDelegate)Delegate.Combine(newAssetPanel.SignalAsset, new NewAssetPanel.SignalAssetDelegate(this.OnAsset));
		for (int i = 0; i < assets.Count; i++)
		{
			this.newAssetPanel.AddButton(this.subjectGame.City, assets[i].Type, assets[i].Count);
		}
		this.newAssetPanel.Build(0.5f, 0.5f);
		base.Frame.AddPanel(this.newAssetPanel, NewAssetScreen.AssetPosition);
		this.blurbKey = ((assets.Count != 1) ? StringId.NEW_ASSETS_BLURB : StringId.NEW_ASSET_BLURB);
		LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(this.blurbKey);
		if (this.assetChoiceCount > 1)
		{
			StringKey stringKey = new StringKey(StringId.NEW_ASSET_REMAINING, this.assetChoiceCount, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.NUM,
				this.assetChoiceCount.ToString()
			} });
			@string.localString = @string.localString + " " + LocaleDatabase.Instance.CurrentLocale.GetString(stringKey).localString;
		}
		this.assetBlurb.SetText(@string);
		this.assetChoiceCount--;
	}

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x060015BC RID: 5564 RVA: 0x00082C3C File Offset: 0x00080E3C
	private int AvailableLocomotives
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.subjectGame.City.Definition.LineCount; i++)
			{
				num += this.subjectGame.City.GetMaxLocomotivesPerLine(i);
			}
			return num - (this.subjectGame.AssetDatabase.GetTotalAssets(AssetType.Locomotive) + this.subjectGame.AssetDatabase.GetTotalAssets(AssetType.Shinkansen) + this.subjectGame.AssetDatabase.GetTotalAssets(AssetType.Tram));
		}
	}

	// Token: 0x04000CCF RID: 3279
	private Panel textPanel;

	// Token: 0x04000CD0 RID: 3280
	private Label title;

	// Token: 0x04000CD1 RID: 3281
	private Label assetBlurb;

	// Token: 0x04000CD2 RID: 3282
	private NewAssetPanel newAssetPanel;

	// Token: 0x04000CD3 RID: 3283
	private StringKey blurbKey = StringId.NONE;

	// Token: 0x04000CD4 RID: 3284
	private int locomotiveChoiceCount;

	// Token: 0x04000CD5 RID: 3285
	private List<NewAssetScreen.AssetChoice> fixedLocomotiveChoices = new List<NewAssetScreen.AssetChoice>();

	// Token: 0x04000CD6 RID: 3286
	private int assetChoiceCount;

	// Token: 0x04000CD7 RID: 3287
	private List<UpgradeDefinition> fixedAssetChoices;

	// Token: 0x04000CD8 RID: 3288
	private int[] chosenAssetsCount = new int[10];

	// Token: 0x04000CD9 RID: 3289
	private static DeviceVariable<global::Font> TitleFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica45Bold,
		FontDatabase.Helvetica65Bold
	});

	// Token: 0x04000CDA RID: 3290
	private static DeviceVariable<global::Font> ParagraphFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica24
	});

	// Token: 0x04000CDB RID: 3291
	private static global::Font ParagraphFontBig = FontDatabase.Helvetica22;

	// Token: 0x04000CDC RID: 3292
	private static DeviceVariable<float> PanelWidth = new DeviceVariable<float>(new float[] { 350f, 450f });

	// Token: 0x04000CDD RID: 3293
	private static DeviceVariable<Vector2> TextPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 120f),
		new Vector2(0f, 155f)
	});

	// Token: 0x04000CDE RID: 3294
	private static DeviceVariable<Vector2> AssetPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, -35f)
	});

	// Token: 0x020001D4 RID: 468
	private struct AssetChoice
	{
		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x00082DA7 File Offset: 0x00080FA7
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x00082DAF File Offset: 0x00080FAF
		public AssetType Type { readonly get; private set; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00082DB8 File Offset: 0x00080FB8
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x00082DC0 File Offset: 0x00080FC0
		public int Count { readonly get; private set; }

		// Token: 0x060015C2 RID: 5570 RVA: 0x00082DC9 File Offset: 0x00080FC9
		public AssetChoice(AssetType type, int count)
		{
			this.Type = type;
			this.Count = count;
		}
	}
}
