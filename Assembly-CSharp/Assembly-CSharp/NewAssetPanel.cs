using System;
using System.Collections.Generic;
using UI;

// Token: 0x020001D1 RID: 465
public class NewAssetPanel : Panel
{
	// Token: 0x060015A5 RID: 5541 RVA: 0x000817D9 File Offset: 0x0007F9D9
	public NewAssetPanel(Theme theme)
		: base(theme, 350f, false, null)
	{
		this.buttonContext = new ButtonContext();
		this.isEnabled = true;
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00081808 File Offset: 0x0007FA08
	public void AddButton(City city, AssetType type, int count)
	{
		bool flag = !Profile.Instance.HasAssetBeenChosen(type);
		NewAssetButton newAssetButton = new NewAssetButton(city, type, count, this.buttonContext, flag, (float)this.buttons.Count * 0.25f);
		newAssetButton.SignalRelease += this.OnAsset;
		this.buttons.Add(newAssetButton);
		this.body.AddChild(newAssetButton);
		float num = -this.cursor - NewAssetPanel.ButtonYMargin;
		if (this.buttons.Count > 1)
		{
			num = this.buttons[0].y + newAssetButton.Dimensions.height * 0.5f;
		}
		float num2 = 0f;
		for (int i = 0; i < this.buttons.Count; i++)
		{
			float num3 = newAssetButton.Dimensions.width + NewAssetPanel.ButtonXMargin;
			this.buttons[i].x = base.Dimensions.width * 0.5f - num3 * (float)(this.buttons.Count - 1) * 0.5f + num3 * (float)i;
			num2 = newAssetButton.Dimensions.height;
			this.buttons[i].y = num - num2 * 0.5f;
		}
		this.cursor = num2;
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x00081974 File Offset: 0x0007FB74
	public void OnAsset(Button button, FTouch touch)
	{
		NewAssetButton newAssetButton = button as NewAssetButton;
		if (newAssetButton == null)
		{
			return;
		}
		if (this.SignalAsset != null)
		{
			this.SignalAsset(newAssetButton);
		}
	}

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000819A0 File Offset: 0x0007FBA0
	// (set) Token: 0x060015A9 RID: 5545 RVA: 0x000819A8 File Offset: 0x0007FBA8
	public bool IsEnabled
	{
		get
		{
			return this.isEnabled;
		}
		set
		{
			this.isEnabled = value;
			for (int i = 0; i < this.buttons.Count; i++)
			{
				this.buttons[i].IsEnabled = value;
			}
		}
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x000819E4 File Offset: 0x0007FBE4
	public void HandleLocaleChanged(Locale newLocale)
	{
		for (int i = 0; i < this.buttons.Count; i++)
		{
			this.buttons[i].HandleLocaleChanged(newLocale);
		}
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00081A19 File Offset: 0x0007FC19
	// Note: this type is marked as 'beforefieldinit'.
	static NewAssetPanel()
	{
		float[] array = new float[2];
		array[0] = 20f;
		NewAssetPanel.ButtonYMargin = new DeviceVariable<float>(array);
		NewAssetPanel.ButtonXMargin = new DeviceVariable<float>(new float[] { 90f, 150f });
	}

	// Token: 0x04000CCA RID: 3274
	private List<NewAssetButton> buttons = new List<NewAssetButton>();

	// Token: 0x04000CCB RID: 3275
	private bool isEnabled;

	// Token: 0x04000CCC RID: 3276
	private static DeviceVariable<float> ButtonYMargin;

	// Token: 0x04000CCD RID: 3277
	private static DeviceVariable<float> ButtonXMargin;

	// Token: 0x04000CCE RID: 3278
	public NewAssetPanel.SignalAssetDelegate SignalAsset;

	// Token: 0x020001D2 RID: 466
	// (Invoke) Token: 0x060015AD RID: 5549
	public delegate void SignalAssetDelegate(NewAssetButton button);
}
