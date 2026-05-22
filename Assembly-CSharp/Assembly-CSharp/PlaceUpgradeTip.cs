using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000213 RID: 531
public class PlaceUpgradeTip : TouchTip
{
	// Token: 0x06001747 RID: 5959 RVA: 0x0008C480 File Offset: 0x0008A680
	public PlaceUpgradeTip(TipSystem tipSystem, Vector2 start, Link end)
		: base(tipSystem)
	{
		this.end = end;
		base.DoDrag(start, this.GetLinkMidpoint(end), tipSystem, true, null, null, null);
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x0008C4A4 File Offset: 0x0008A6A4
	public PlaceUpgradeTip(TipSystem tipSystem, Vector2 start, Link end, Pair<AnchoredMessage, AnchoredMessage> textTips)
		: base(tipSystem)
	{
		PlaceUpgradeTip <>4__this = this;
		this.end = end;
		Vector2 linkPosition = this.GetLinkMidpoint(end);
		CardinalDirection direction = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(start), textTips.First.TextDirection, CardinalDirection.NONE, textTips.First);
		if (direction == CardinalDirection.NONE)
		{
			textTips.First.ReduceFontSize();
			textTips.Second.ReduceFontSize();
			direction = tipSystem.OptimalDirection(tipSystem.Game.City.CityLayer.GlobalToLocal(start), textTips.First.TextDirection, CardinalDirection.NONE, textTips.First);
		}
		if (!RXMath.Approximately(textTips.Second.GetPosition(), linkPosition))
		{
			textTips.Second.Hide(0.3f, null);
		}
		Action action = delegate
		{
			<>4__this.container.AddChild(textTips.First);
			textTips.First.Show(start, direction, true);
			textTips.First.Update(tipSystem.Game);
		};
		Action action2 = delegate
		{
			<>4__this.container.AddChild(textTips.Second);
			textTips.Second.Show(linkPosition, CardinalDirection.NONE, false);
		};
		if (tipSystem.TipPairIsValid(textTips.First, start, direction, textTips.Second, linkPosition, textTips.Second.TextDirection))
		{
			base.DoDrag(start, linkPosition, tipSystem, true, action, action2, null);
			return;
		}
		base.DoDrag(start, linkPosition, tipSystem, true, null, null, null);
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x0008C684 File Offset: 0x0008A884
	public Vector2 GetLinkMidpoint(Link link)
	{
		TrackPosition trackPosition = link.GetTrackPosition(link.Distance * 0.5f);
		if (trackPosition.Track == null)
		{
			return (link.Start.Position + link.End.Position) * 0.5f;
		}
		return trackPosition.Position;
	}

	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x0600174A RID: 5962 RVA: 0x0008C6DA File Offset: 0x0008A8DA
	public Link End
	{
		get
		{
			return this.end;
		}
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x0008C6E2 File Offset: 0x0008A8E2
	public override void HandleAssetApplied(bool isNewAsset)
	{
		if (isNewAsset)
		{
			this.Release();
		}
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x0008C6ED File Offset: 0x0008A8ED
	public override void HandleLinkStateChanged(Link link, LinkState newState)
	{
		if (this.end == link && newState == LinkState.MOTHBALLED)
		{
			this.Release();
		}
	}

	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x0600174D RID: 5965 RVA: 0x0008C702 File Offset: 0x0008A902
	public static Type Type
	{
		get
		{
			return typeof(PlaceUpgradeTip);
		}
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x0008C710 File Offset: 0x0008A910
	public static PlaceUpgradeTip Create(TipSystem tipSystem, Game game, Link targetHint, Pair<AnchoredMessage, AnchoredMessage> textTips = null)
	{
		AssetToolbar toolbar = game.HudScreen.AssetPanel.GetToolbar(AssetToolbarContent.Asset);
		if (toolbar != null && toolbar.IsUp && (toolbar.DropTimer < 0f || toolbar.DropTimer > 2f))
		{
			AssetDatabase assetDatabase = game.AssetDatabase;
			foreach (AssetType assetType in (AssetType[])Enum.GetValues(typeof(AssetType)))
			{
				if ((assetType == AssetType.Carriage || assetType == AssetType.Locomotive) && (assetType != AssetType.Locomotive || assetDatabase.GetAvailableAssets(AssetType.Line) < assetDatabase.GetAvailableAssets(AssetType.Locomotive)) && assetDatabase.GetAvailableAssets(assetType) > 0)
				{
					Asset asset = new Asset(assetType);
					AssetButton button = game.HudScreen.AssetPanel.GetButton(assetType);
					if (button != null)
					{
						Vector2 newAssetPosition = button.NewAssetPosition;
						if (assetType == AssetType.Locomotive || assetType == AssetType.Carriage)
						{
							Link link = null;
							if (targetHint != null && targetHint.State == LinkState.ACTIVE && targetHint.Line != null && asset.CanBeAppliedToLine(targetHint.Line))
							{
								link = targetHint;
							}
							if (link == null)
							{
								int num = -1;
								int num2 = -1;
								for (int j = 0; j < game.City.LineCount; j++)
								{
									Line line = game.City.GetLine(j);
									if (asset.CanBeAppliedToLine(line) && (num == -1 || line.LiveLinkCount > num2))
									{
										num = j;
										num2 = line.LiveLinkCount;
									}
								}
								if (num != -1)
								{
									Line line2 = game.City.GetLine(num);
									Rect playableArea = game.City.GetPlayableArea(game.City.Clock.Time);
									bool isHorizontal = game.HudScreen.AssetPanel.GetToolbar(AssetToolbarContent.Asset).IsHorizontal;
									Vector2 vector = new Vector2((playableArea.xMax - playableArea.xMin) * 0.5f + playableArea.xMin, playableArea.yMax);
									if (isHorizontal)
									{
										vector.y = playableArea.yMin;
									}
									link = null;
									float num3 = float.MaxValue;
									List<DirectedLink> list = new List<DirectedLink>();
									new DirectedLink(line2.FirstActiveLink, LineDirection.FORWARDS).TraverseAll(list);
									for (int k = 0; k < list.Count; k++)
									{
										Link link2 = list[k].Link;
										Vector2 vector2 = (link2.End.Position - link2.Start.Position) * 0.5f + link2.Start.Position;
										float sqrMagnitude = (vector - vector2).sqrMagnitude;
										if (sqrMagnitude < num3)
										{
											link = link2;
											num3 = sqrMagnitude;
										}
									}
								}
							}
							if (link != null)
							{
								if (textTips == null || !Asset.IsLocomotive(assetType))
								{
									if (textTips != null)
									{
										textTips.First.Hide(0.3f, null);
										textTips.Second.Hide(0.3f, null);
									}
									return new PlaceUpgradeTip(tipSystem, newAssetPosition, link);
								}
								return new PlaceUpgradeTip(tipSystem, newAssetPosition, link, textTips);
							}
						}
					}
				}
			}
		}
		if (textTips != null)
		{
			textTips.First.Hide(0.45f, null);
			textTips.Second.Hide(0.45f, null);
		}
		return null;
	}

	// Token: 0x04000DCA RID: 3530
	private Link end;
}
