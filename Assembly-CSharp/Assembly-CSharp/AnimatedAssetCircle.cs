using System;
using UnityEngine;

// Token: 0x020001AC RID: 428
public class AnimatedAssetCircle : FContainer
{
	// Token: 0x06001383 RID: 4995 RVA: 0x00074314 File Offset: 0x00072514
	public AnimatedAssetCircle(Game game, AssetButton button, Vector2 target)
	{
		this.Start(game, button.Type, button.LocalToGlobal(Vector2.zero), button.worldScale * button.Radius);
		this.target = target;
		this.isTargettingButton = false;
		this.pulse = new PulseAnimator(this);
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x00074368 File Offset: 0x00072568
	public AnimatedAssetCircle(Game game, NewAssetButton button)
	{
		Vector2 vector = Main.Instance.Scene.OverlayStage.GlobalToLocal(button.LocalToGlobal(Vector2.zero));
		this.Start(game, button.Type, vector, -1f);
		this.isTargettingButton = true;
		AssetToolbarButton assetToolbarButton = this.TargetButton;
		if (assetToolbarButton != null)
		{
			assetToolbarButton.IsFrozen = true;
		}
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x000743C8 File Offset: 0x000725C8
	private void Start(Game game, AssetType type, Vector2 start, float size = -1f)
	{
		this.game = game;
		if (type == AssetType.Line)
		{
			this.lineIndex = game.AssetDatabase.GetTotalAssets(AssetType.Line);
		}
		FContainer overlayStage = Main.Instance.Scene.OverlayStage;
		this.assetCircle = new AssetCircle(this.game.City, type, 1, size, size > 0f);
		this.startPosition = start;
		base.SetPosition(this.startPosition);
		this.AddChild(this.assetCircle);
		overlayStage.AddChild(this);
		this.timer = 0.3f;
		base.ListenForUpdate(new Futile.FutileUpdateDelegate(this.HandleUpdate));
	}

	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x06001386 RID: 4998 RVA: 0x00074468 File Offset: 0x00072668
	private AssetToolbarButton TargetButton
	{
		get
		{
			if (this.assetCircle.Type == AssetType.Line)
			{
				return this.game.HudScreen.AssetPanel.GetButton(this.lineIndex);
			}
			return this.game.HudScreen.AssetPanel.GetButton(this.assetCircle.Type);
		}
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x000744C0 File Offset: 0x000726C0
	private void HandleUpdate()
	{
		AssetToolbarButton assetToolbarButton = null;
		if (this.isTargettingButton)
		{
			assetToolbarButton = this.TargetButton;
			if (assetToolbarButton == null)
			{
				return;
			}
		}
		if (assetToolbarButton != null)
		{
			if (this.timer <= 0f)
			{
				base.RemoveFromContainer();
				base.RemoveListenForUpdate();
				if (assetToolbarButton != null)
				{
					assetToolbarButton.IsFrozen = false;
				}
				return;
			}
		}
		else if (this.pulse != null)
		{
			this.pulse.Update(Time.deltaTime);
		}
		this.timer = Mathf.Max(0f, this.timer - Time.deltaTime);
		Vector2 vector = Vector2.zero;
		if (assetToolbarButton != null)
		{
			vector = Main.Instance.Scene.OverlayStage.GlobalToLocal(assetToolbarButton.NewAssetPosition);
		}
		else
		{
			vector = Main.Instance.Scene.OverlayStage.GlobalToLocal(this.game.City.CityLayer.LocalToGlobal(this.target));
		}
		float num = GoEaseLinear.EaseNone(0.3f - this.timer, 0f, 1f, 0.3f);
		base.SetPosition(this.startPosition + (vector - this.startPosition) * num);
		this.assetCircle.scale = 1f - 0.5f * num;
		if (assetToolbarButton != null)
		{
			this.assetCircle.alpha = 255 - (int)(128f * num);
			return;
		}
		if (this.timer <= 0.1f && !this.isPulsing)
		{
			this.pulse.Start(PulseAnimator.PlayMode.Now, 1);
			this.isPulsing = true;
		}
		if (this.timer <= 0f && !this.isScalingOut)
		{
			this.ScaleOut(0.4f, 0.8f);
			this.isScalingOut = true;
		}
	}

	// Token: 0x04000B7B RID: 2939
	private Game game;

	// Token: 0x04000B7C RID: 2940
	private AssetCircle assetCircle;

	// Token: 0x04000B7D RID: 2941
	private int lineIndex;

	// Token: 0x04000B7E RID: 2942
	private Vector2 startPosition;

	// Token: 0x04000B7F RID: 2943
	private float timer;

	// Token: 0x04000B80 RID: 2944
	private const float Duration = 0.3f;

	// Token: 0x04000B81 RID: 2945
	private AssetToolbarButton targetButton;

	// Token: 0x04000B82 RID: 2946
	private Vector2 target;

	// Token: 0x04000B83 RID: 2947
	private bool isTargettingButton;

	// Token: 0x04000B84 RID: 2948
	private bool isScalingOut;

	// Token: 0x04000B85 RID: 2949
	private PulseAnimator pulse;

	// Token: 0x04000B86 RID: 2950
	private bool isPulsing;
}
