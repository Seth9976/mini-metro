using System;
using UnityEngine;

// Token: 0x020001F3 RID: 499
public class AssetTextTip : TouchTip
{
	// Token: 0x060016CC RID: 5836 RVA: 0x00089EE8 File Offset: 0x000880E8
	public AssetTextTip(TipSystem tipSystem, Vector2 position, AnchoredMessage message)
		: base(tipSystem)
	{
		this.message = message;
		base.container.AddChild(message);
		CardinalDirection cardinalDirection = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(position), message.TextDirection, CardinalDirection.NONE, message);
		if (cardinalDirection == CardinalDirection.NONE)
		{
			message.ReduceFontSize();
			cardinalDirection = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(position), message.TextDirection, CardinalDirection.NONE, message);
		}
		message.Show(position, cardinalDirection, true);
		message.Update(tipSystem.Game);
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x00089F78 File Offset: 0x00088178
	public void Hide()
	{
		this.message.Hide(0.5f, null);
	}

	// Token: 0x17000644 RID: 1604
	// (get) Token: 0x060016CE RID: 5838 RVA: 0x00089F8B File Offset: 0x0008818B
	public static Type Type
	{
		get
		{
			return typeof(AssetTextTip);
		}
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00089F98 File Offset: 0x00088198
	public static AssetTextTip Create(TipSystem tipSystem, AssetType assetType, Game game, AnchoredMessage message)
	{
		AssetPanel assetPanel = game.HudScreen.AssetPanel;
		AssetToolbarButton assetToolbarButton;
		if (assetType == AssetType.Line)
		{
			int num = AssetTextTip.FirstActiveLine(assetPanel, game.City);
			if (num == -1)
			{
				return null;
			}
			assetToolbarButton = assetPanel.GetButton(num);
		}
		else
		{
			assetToolbarButton = assetPanel.GetButton(assetType);
		}
		if (assetToolbarButton == null)
		{
			return null;
		}
		Vector2 newAssetPosition = assetToolbarButton.NewAssetPosition;
		return new AssetTextTip(tipSystem, newAssetPosition, message);
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x00089FF0 File Offset: 0x000881F0
	public static int FirstActiveLine(AssetPanel assetPanel, City city)
	{
		for (int i = 0; i <= city.MaxLineCount; i++)
		{
			if (assetPanel.GetButton(i).Line != null)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x04000D93 RID: 3475
	private AnchoredMessage message;
}
