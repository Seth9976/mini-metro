using System;
using UI;
using UnityEngine;

// Token: 0x020001D0 RID: 464
public class NewAssetButton : AnimButton
{
	// Token: 0x0600159D RID: 5533 RVA: 0x000815E0 File Offset: 0x0007F7E0
	public NewAssetButton(City city, AssetType type, int count, ButtonContext buttonContext, bool pulseTip, float pulseDelay = 0f)
		: base(buttonContext)
	{
		base.AudioProfile = UIAudioProfile.NewAsset;
		this.type = type;
		this.count = count;
		this.assetCircle = new AssetCircle(city, type, count, -1f, false);
		this.AddChild(this.assetCircle);
		this.descriptor = new AssetDescriptor(city, type, !Profile.Instance.HasAssetBeenChosen(type), count);
		base.AddUnscaledChild(this.descriptor);
		this.descriptor.SetPosition(NewAssetButton.DescriptorPosition);
		this.dimensions = new Rect(-NewAssetButton.Size * 0.5f, -NewAssetButton.Size * 0.5f, NewAssetButton.Size, NewAssetButton.Size);
		base.Hitbox = this.dimensions.CloneWithExpansion(45f);
		if (pulseTip)
		{
			this.timer = 5f + pulseDelay;
			base.ListenForUpdate(new Futile.FutileUpdateDelegate(this.HandleUpdate));
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x000816E6 File Offset: 0x0007F8E6
	public void HandleUpdate()
	{
		this.timer -= Time.deltaTime;
		if (this.timer < 0f)
		{
			this.timer = 3f;
			this.assetCircle.Pulse();
		}
	}

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x0600159F RID: 5535 RVA: 0x0008171D File Offset: 0x0007F91D
	public AssetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x060015A0 RID: 5536 RVA: 0x00081725 File Offset: 0x0007F925
	public int Count
	{
		get
		{
			return this.count;
		}
	}

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0008172D File Offset: 0x0007F92D
	public Rect Dimensions
	{
		get
		{
			return this.dimensions;
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x00081735 File Offset: 0x0007F935
	public void HandleLocaleChanged(Locale newLocale)
	{
		if (this.descriptor != null)
		{
			this.descriptor.HandleLocaleChanged(newLocale);
		}
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x0008174B File Offset: 0x0007F94B
	public override string ToString()
	{
		return string.Format("[NewAssetButton Type={0}, Count={1}]", this.type, this.count);
	}

	// Token: 0x04000CC0 RID: 3264
	private const float PULSE_INTERVAL = 3f;

	// Token: 0x04000CC1 RID: 3265
	private const float INITIAL_PULSE_DELAY = 5f;

	// Token: 0x04000CC2 RID: 3266
	private AssetType type;

	// Token: 0x04000CC3 RID: 3267
	private int count;

	// Token: 0x04000CC4 RID: 3268
	private Rect dimensions;

	// Token: 0x04000CC5 RID: 3269
	private AssetDescriptor descriptor;

	// Token: 0x04000CC6 RID: 3270
	private static DeviceVariable<float> Size = new DeviceVariable<float>(new float[] { 135f, 142f });

	// Token: 0x04000CC7 RID: 3271
	private static DeviceVariable<Vector2> DescriptorPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -50f),
		new Vector2(0f, -70f)
	});

	// Token: 0x04000CC8 RID: 3272
	private float timer;

	// Token: 0x04000CC9 RID: 3273
	private AssetCircle assetCircle;
}
