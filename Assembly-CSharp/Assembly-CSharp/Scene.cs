using System;

// Token: 0x0200031B RID: 795
public class Scene
{
	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x0600217F RID: 8575 RVA: 0x000D870A File Offset: 0x000D690A
	// (set) Token: 0x06002180 RID: 8576 RVA: 0x000D8712 File Offset: 0x000D6912
	public FStage OverlayStage { get; private set; }

	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x06002181 RID: 8577 RVA: 0x000D871B File Offset: 0x000D691B
	// (set) Token: 0x06002182 RID: 8578 RVA: 0x000D8723 File Offset: 0x000D6923
	public DebugView OverlayDebugView { get; private set; }

	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x06002183 RID: 8579 RVA: 0x000D872C File Offset: 0x000D692C
	// (set) Token: 0x06002184 RID: 8580 RVA: 0x000D8734 File Offset: 0x000D6934
	public FStage CityStage { get; private set; }

	// Token: 0x1700085C RID: 2140
	// (get) Token: 0x06002185 RID: 8581 RVA: 0x000D873D File Offset: 0x000D693D
	// (set) Token: 0x06002186 RID: 8582 RVA: 0x000D8745 File Offset: 0x000D6945
	public DebugView CityDebugView { get; private set; }

	// Token: 0x1700085D RID: 2141
	// (get) Token: 0x06002187 RID: 8583 RVA: 0x000D874E File Offset: 0x000D694E
	// (set) Token: 0x06002188 RID: 8584 RVA: 0x000D8756 File Offset: 0x000D6956
	public int MaskPartitionId { get; private set; }

	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x06002189 RID: 8585 RVA: 0x000D875F File Offset: 0x000D695F
	// (set) Token: 0x0600218A RID: 8586 RVA: 0x000D8767 File Offset: 0x000D6967
	public int BackgroundPartitionId { get; private set; }

	// Token: 0x1700085F RID: 2143
	// (get) Token: 0x0600218B RID: 8587 RVA: 0x000D8770 File Offset: 0x000D6970
	// (set) Token: 0x0600218C RID: 8588 RVA: 0x000D8778 File Offset: 0x000D6978
	public int ObstaclePartitionId { get; private set; }

	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x0600218D RID: 8589 RVA: 0x000D8781 File Offset: 0x000D6981
	// (set) Token: 0x0600218E RID: 8590 RVA: 0x000D8789 File Offset: 0x000D6989
	public int CustomObstacleEdgePartitionId { get; private set; }

	// Token: 0x17000861 RID: 2145
	// (get) Token: 0x0600218F RID: 8591 RVA: 0x000D8792 File Offset: 0x000D6992
	// (set) Token: 0x06002190 RID: 8592 RVA: 0x000D879A File Offset: 0x000D699A
	public int GridMaskPartitionId { get; private set; }

	// Token: 0x17000862 RID: 2146
	// (get) Token: 0x06002191 RID: 8593 RVA: 0x000D87A3 File Offset: 0x000D69A3
	// (set) Token: 0x06002192 RID: 8594 RVA: 0x000D87AB File Offset: 0x000D69AB
	public int GridPartitionId { get; private set; }

	// Token: 0x17000863 RID: 2147
	// (get) Token: 0x06002193 RID: 8595 RVA: 0x000D87B4 File Offset: 0x000D69B4
	// (set) Token: 0x06002194 RID: 8596 RVA: 0x000D87BC File Offset: 0x000D69BC
	public int DynamicLinePartitionId { get; private set; }

	// Token: 0x17000864 RID: 2148
	// (get) Token: 0x06002195 RID: 8597 RVA: 0x000D87C5 File Offset: 0x000D69C5
	// (set) Token: 0x06002196 RID: 8598 RVA: 0x000D87CD File Offset: 0x000D69CD
	public int StaticLinePartitionId { get; private set; }

	// Token: 0x17000865 RID: 2149
	// (get) Token: 0x06002197 RID: 8599 RVA: 0x000D87D6 File Offset: 0x000D69D6
	// (set) Token: 0x06002198 RID: 8600 RVA: 0x000D87DE File Offset: 0x000D69DE
	public int TrainPartitionId { get; private set; }

	// Token: 0x17000866 RID: 2150
	// (get) Token: 0x06002199 RID: 8601 RVA: 0x000D87E7 File Offset: 0x000D69E7
	// (set) Token: 0x0600219A RID: 8602 RVA: 0x000D87EF File Offset: 0x000D69EF
	public int PeepTrainPartitionId { get; private set; }

	// Token: 0x17000867 RID: 2151
	// (get) Token: 0x0600219B RID: 8603 RVA: 0x000D87F8 File Offset: 0x000D69F8
	// (set) Token: 0x0600219C RID: 8604 RVA: 0x000D8800 File Offset: 0x000D6A00
	public int LineErrorCirclePartitionId { get; private set; }

	// Token: 0x17000868 RID: 2152
	// (get) Token: 0x0600219D RID: 8605 RVA: 0x000D8809 File Offset: 0x000D6A09
	// (set) Token: 0x0600219E RID: 8606 RVA: 0x000D8811 File Offset: 0x000D6A11
	public int DanglingLinePartitionId { get; private set; }

	// Token: 0x17000869 RID: 2153
	// (get) Token: 0x0600219F RID: 8607 RVA: 0x000D881A File Offset: 0x000D6A1A
	// (set) Token: 0x060021A0 RID: 8608 RVA: 0x000D8822 File Offset: 0x000D6A22
	public int TerminatorPartitionId { get; private set; }

	// Token: 0x1700086A RID: 2154
	// (get) Token: 0x060021A1 RID: 8609 RVA: 0x000D882B File Offset: 0x000D6A2B
	// (set) Token: 0x060021A2 RID: 8610 RVA: 0x000D8833 File Offset: 0x000D6A33
	public int LineErrorBarPartitionId { get; private set; }

	// Token: 0x1700086B RID: 2155
	// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000D883C File Offset: 0x000D6A3C
	// (set) Token: 0x060021A4 RID: 8612 RVA: 0x000D8844 File Offset: 0x000D6A44
	public int TimerPartitionId { get; private set; }

	// Token: 0x1700086C RID: 2156
	// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000D884D File Offset: 0x000D6A4D
	// (set) Token: 0x060021A6 RID: 8614 RVA: 0x000D8855 File Offset: 0x000D6A55
	public int StationWarningPartitionId { get; private set; }

	// Token: 0x1700086D RID: 2157
	// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000D885E File Offset: 0x000D6A5E
	// (set) Token: 0x060021A8 RID: 8616 RVA: 0x000D8866 File Offset: 0x000D6A66
	public int StationHighlightPartitionId { get; private set; }

	// Token: 0x1700086E RID: 2158
	// (get) Token: 0x060021A9 RID: 8617 RVA: 0x000D886F File Offset: 0x000D6A6F
	// (set) Token: 0x060021AA RID: 8618 RVA: 0x000D8877 File Offset: 0x000D6A77
	public int PeepShoutPartitionId { get; private set; }

	// Token: 0x1700086F RID: 2159
	// (get) Token: 0x060021AB RID: 8619 RVA: 0x000D8880 File Offset: 0x000D6A80
	// (set) Token: 0x060021AC RID: 8620 RVA: 0x000D8888 File Offset: 0x000D6A88
	public int PeepPartitionId { get; private set; }

	// Token: 0x17000870 RID: 2160
	// (get) Token: 0x060021AD RID: 8621 RVA: 0x000D8891 File Offset: 0x000D6A91
	// (set) Token: 0x060021AE RID: 8622 RVA: 0x000D8899 File Offset: 0x000D6A99
	public int StationPartitionId { get; private set; }

	// Token: 0x17000871 RID: 2161
	// (get) Token: 0x060021AF RID: 8623 RVA: 0x000D88A2 File Offset: 0x000D6AA2
	// (set) Token: 0x060021B0 RID: 8624 RVA: 0x000D88AA File Offset: 0x000D6AAA
	public int MenuBackgroundPartitionId { get; private set; }

	// Token: 0x17000872 RID: 2162
	// (get) Token: 0x060021B1 RID: 8625 RVA: 0x000D88B3 File Offset: 0x000D6AB3
	// (set) Token: 0x060021B2 RID: 8626 RVA: 0x000D88BB File Offset: 0x000D6ABB
	public int MenuShadowPartitionId { get; private set; }

	// Token: 0x17000873 RID: 2163
	// (get) Token: 0x060021B3 RID: 8627 RVA: 0x000D88C4 File Offset: 0x000D6AC4
	// (set) Token: 0x060021B4 RID: 8628 RVA: 0x000D88CC File Offset: 0x000D6ACC
	public int VCRPartitionId { get; private set; }

	// Token: 0x17000874 RID: 2164
	// (get) Token: 0x060021B5 RID: 8629 RVA: 0x000D88D5 File Offset: 0x000D6AD5
	// (set) Token: 0x060021B6 RID: 8630 RVA: 0x000D88DD File Offset: 0x000D6ADD
	public int SubMenuGeoPartitionId { get; private set; }

	// Token: 0x17000875 RID: 2165
	// (get) Token: 0x060021B7 RID: 8631 RVA: 0x000D88E6 File Offset: 0x000D6AE6
	// (set) Token: 0x060021B8 RID: 8632 RVA: 0x000D88EE File Offset: 0x000D6AEE
	public int SubMenuDetailPartitionId { get; private set; }

	// Token: 0x17000876 RID: 2166
	// (get) Token: 0x060021B9 RID: 8633 RVA: 0x000D88F7 File Offset: 0x000D6AF7
	// (set) Token: 0x060021BA RID: 8634 RVA: 0x000D88FF File Offset: 0x000D6AFF
	public int MenuGeoPartitionId { get; private set; }

	// Token: 0x17000877 RID: 2167
	// (get) Token: 0x060021BB RID: 8635 RVA: 0x000D8908 File Offset: 0x000D6B08
	// (set) Token: 0x060021BC RID: 8636 RVA: 0x000D8910 File Offset: 0x000D6B10
	public int StaticMenuGeoPartitionId { get; private set; }

	// Token: 0x17000878 RID: 2168
	// (get) Token: 0x060021BD RID: 8637 RVA: 0x000D8919 File Offset: 0x000D6B19
	// (set) Token: 0x060021BE RID: 8638 RVA: 0x000D8921 File Offset: 0x000D6B21
	public int PreviewObstaclePartitionId { get; private set; }

	// Token: 0x17000879 RID: 2169
	// (get) Token: 0x060021BF RID: 8639 RVA: 0x000D892A File Offset: 0x000D6B2A
	// (set) Token: 0x060021C0 RID: 8640 RVA: 0x000D8932 File Offset: 0x000D6B32
	public int PreviewLinePartitionId { get; private set; }

	// Token: 0x1700087A RID: 2170
	// (get) Token: 0x060021C1 RID: 8641 RVA: 0x000D893B File Offset: 0x000D6B3B
	// (set) Token: 0x060021C2 RID: 8642 RVA: 0x000D8943 File Offset: 0x000D6B43
	public int PreviewStationPartitionId { get; private set; }

	// Token: 0x1700087B RID: 2171
	// (get) Token: 0x060021C3 RID: 8643 RVA: 0x000D894C File Offset: 0x000D6B4C
	// (set) Token: 0x060021C4 RID: 8644 RVA: 0x000D8954 File Offset: 0x000D6B54
	public int MenuDetailPartitionId { get; private set; }

	// Token: 0x1700087C RID: 2172
	// (get) Token: 0x060021C5 RID: 8645 RVA: 0x000D895D File Offset: 0x000D6B5D
	// (set) Token: 0x060021C6 RID: 8646 RVA: 0x000D8965 File Offset: 0x000D6B65
	public int TipTargetPartitionId { get; private set; }

	// Token: 0x1700087D RID: 2173
	// (get) Token: 0x060021C7 RID: 8647 RVA: 0x000D896E File Offset: 0x000D6B6E
	// (set) Token: 0x060021C8 RID: 8648 RVA: 0x000D8976 File Offset: 0x000D6B76
	public int PointerPartitionId { get; private set; }

	// Token: 0x1700087E RID: 2174
	// (get) Token: 0x060021C9 RID: 8649 RVA: 0x000D897F File Offset: 0x000D6B7F
	// (set) Token: 0x060021CA RID: 8650 RVA: 0x000D8987 File Offset: 0x000D6B87
	public int AssetPartitionId { get; private set; }

	// Token: 0x1700087F RID: 2175
	// (get) Token: 0x060021CB RID: 8651 RVA: 0x000D8990 File Offset: 0x000D6B90
	// (set) Token: 0x060021CC RID: 8652 RVA: 0x000D8998 File Offset: 0x000D6B98
	public int VignettePartitionId { get; private set; }

	// Token: 0x17000880 RID: 2176
	// (get) Token: 0x060021CD RID: 8653 RVA: 0x000D89A1 File Offset: 0x000D6BA1
	// (set) Token: 0x060021CE RID: 8654 RVA: 0x000D89A9 File Offset: 0x000D6BA9
	public int PhotoFramePartitionId { get; private set; }

	// Token: 0x17000881 RID: 2177
	// (get) Token: 0x060021CF RID: 8655 RVA: 0x000D89B2 File Offset: 0x000D6BB2
	// (set) Token: 0x060021D0 RID: 8656 RVA: 0x000D89BA File Offset: 0x000D6BBA
	public int EffectPartitionId { get; private set; }

	// Token: 0x060021D1 RID: 8657 RVA: 0x000D89C4 File Offset: 0x000D6BC4
	public Scene()
	{
		this.CityStage = new FStage("city");
		Futile.AddStage(this.CityStage);
		FRenderer renderer = this.CityStage.renderer;
		this.MaskPartitionId = renderer.AddPartition(Scene.MaskPartitionName, false, -1);
		this.BackgroundPartitionId = renderer.AddPartition(Scene.BackgroundPartitionName, false, -1);
		this.ObstaclePartitionId = renderer.AddPartition(Scene.ObstaclePartitionName, false, -1);
		this.CustomObstacleEdgePartitionId = renderer.AddPartition(Scene.CustomObstacleEdgePartitionName, false, -1);
		this.GridMaskPartitionId = renderer.AddPartition(Scene.GridMaskPartitionName, false, -1);
		this.GridPartitionId = renderer.AddPartition(Scene.GridPartitionName, false, -1);
		this.DynamicLinePartitionId = renderer.AddPartition(Scene.DynamicLinePartitionName, true, -1);
		this.StaticLinePartitionId = renderer.AddPartition(Scene.StaticLinePartitionName, false, -1);
		this.TrainPartitionId = renderer.AddPartition(Scene.TrainPartitionName, true, -1);
		this.PeepTrainPartitionId = renderer.AddPartition(Scene.PeepTrainPartitionName, true, -1);
		this.LineErrorCirclePartitionId = renderer.AddPartition(Scene.LineErrorCirclePartitionName, true, -1);
		this.DanglingLinePartitionId = renderer.AddPartition(Scene.DanglingLinePartitionName, true, -1);
		this.TerminatorPartitionId = renderer.AddPartition(Scene.TerminatorPartitionName, true, -1);
		this.LineErrorBarPartitionId = renderer.AddPartition(Scene.LineErrorBarPartitionName, true, -1);
		this.TimerPartitionId = renderer.AddPartition(Scene.TimerPartitionName, true, -1);
		this.StationWarningPartitionId = renderer.AddPartition(Scene.StationWarningPartitionName, true, -1);
		this.StationHighlightPartitionId = renderer.AddPartition(Scene.StationHighlightPartitionName, true, -1);
		this.PeepShoutPartitionId = renderer.AddPartition(Scene.PeepShoutPartitionName, true, -1);
		this.PeepPartitionId = renderer.AddPartition(Scene.PeepPartitionName, false, -1);
		this.StationPartitionId = renderer.AddPartition(Scene.StationPartitionName, false, -1);
		this.MenuBackgroundPartitionId = renderer.AddPartition(Scene.MenuBackgroundPartitionName, true, -1);
		this.MenuShadowPartitionId = renderer.AddPartition(Scene.MenuShadowPartitionName, true, -1);
		this.VCRPartitionId = renderer.AddPartition(Scene.VCRPartitionName, true, -1);
		this.SubMenuGeoPartitionId = renderer.AddPartition(Scene.SubMenuGeoPartitionName, true, -1);
		this.SubMenuDetailPartitionId = renderer.AddPartition(Scene.SubMenuDetailPartitionName, true, -1);
		this.MenuGeoPartitionId = renderer.AddPartition(Scene.MenuGeoPartitionName, true, -1);
		this.StaticMenuGeoPartitionId = renderer.AddPartition(Scene.StaticMenuGeoPartitionName, false, -1);
		this.PreviewObstaclePartitionId = renderer.AddPartition(Scene.PreviewObstaclePartitionName, false, -1);
		this.PreviewLinePartitionId = renderer.AddPartition(Scene.PreviewLinePartitionName, false, -1);
		this.PreviewStationPartitionId = renderer.AddPartition(Scene.PreviewStationPartitionName, false, -1);
		this.MenuDetailPartitionId = renderer.AddPartition(Scene.MenuDetailPartitionName, true, -1);
		this.TipTargetPartitionId = renderer.AddPartition(Scene.TipTargetPartitionName, true, -1);
		this.PointerPartitionId = renderer.AddPartition(Scene.PointerPartitionName, true, -1);
		this.AssetPartitionId = renderer.AddPartition(Scene.AssetPartitionName, true, -1);
		this.PhotoFramePartitionId = renderer.AddPartition(Scene.PhotoFramePartitionName, false, -1);
		int num = renderer.AddPartition(Scene.DebugPartitionName, true, -1);
		this.CityDebugView = new DebugView(num);
		this.CityStage.AddChild(this.CityDebugView);
		this.OverlayStage = new FStage("overlay");
		Futile.AddStage(this.OverlayStage);
		FRenderer renderer2 = this.OverlayStage.renderer;
		renderer2.AddPartition(Scene.MenuBackgroundPartitionName, true, this.MenuBackgroundPartitionId);
		renderer2.AddPartition(Scene.MenuShadowPartitionName, true, this.MenuShadowPartitionId);
		renderer2.AddPartition(Scene.VCRPartitionName, true, this.VCRPartitionId);
		renderer2.AddPartition(Scene.SubMenuGeoPartitionName, true, this.SubMenuGeoPartitionId);
		renderer2.AddPartition(Scene.SubMenuDetailPartitionName, true, this.SubMenuDetailPartitionId);
		renderer2.AddPartition(Scene.MenuGeoPartitionName, true, this.MenuGeoPartitionId);
		renderer2.AddPartition(Scene.StaticMenuGeoPartitionName, false, this.StaticMenuGeoPartitionId);
		renderer2.AddPartition(Scene.MenuDetailPartitionName, true, this.MenuDetailPartitionId);
		renderer2.AddPartition(Scene.PointerPartitionName, true, this.PointerPartitionId);
		this.VignettePartitionId = renderer2.AddPartition(Scene.VignettePartitionName, false, -1);
		this.EffectPartitionId = renderer2.AddPartition(Scene.EffectPartitionName, false, -1);
		num = renderer2.AddPartition(Scene.DebugPartitionName, true, -1);
		this.OverlayDebugView = new DebugView(num);
		this.OverlayStage.AddChild(this.OverlayDebugView);
	}

	// Token: 0x040016A9 RID: 5801
	private static string MaskPartitionName = "mask";

	// Token: 0x040016AA RID: 5802
	private static string BackgroundPartitionName = "background";

	// Token: 0x040016AB RID: 5803
	private static string ObstaclePartitionName = "obstacle";

	// Token: 0x040016AC RID: 5804
	private static string CustomObstacleEdgePartitionName = "obstacleEdge";

	// Token: 0x040016AD RID: 5805
	private static string GridMaskPartitionName = "gridMask";

	// Token: 0x040016AE RID: 5806
	private static string GridPartitionName = "grid";

	// Token: 0x040016AF RID: 5807
	private static string DynamicLinePartitionName = "dynamicLine";

	// Token: 0x040016B0 RID: 5808
	private static string StaticLinePartitionName = "staticLine";

	// Token: 0x040016B1 RID: 5809
	private static string TrainPartitionName = "train";

	// Token: 0x040016B2 RID: 5810
	private static string PeepTrainPartitionName = "peepTrain";

	// Token: 0x040016B3 RID: 5811
	private static string LineErrorCirclePartitionName = "lineErrorCircle";

	// Token: 0x040016B4 RID: 5812
	private static string DanglingLinePartitionName = "danglingLine";

	// Token: 0x040016B5 RID: 5813
	private static string TerminatorPartitionName = "terminator";

	// Token: 0x040016B6 RID: 5814
	private static string LineErrorBarPartitionName = "lineErrorBar";

	// Token: 0x040016B7 RID: 5815
	private static string TimerPartitionName = "timer";

	// Token: 0x040016B8 RID: 5816
	private static string StationWarningPartitionName = "stationWarning";

	// Token: 0x040016B9 RID: 5817
	private static string StationHighlightPartitionName = "stationHighlight";

	// Token: 0x040016BA RID: 5818
	private static string PeepShoutPartitionName = "peepShout";

	// Token: 0x040016BB RID: 5819
	private static string PeepPartitionName = "peep";

	// Token: 0x040016BC RID: 5820
	private static string StationPartitionName = "station";

	// Token: 0x040016BD RID: 5821
	private static string MenuBackgroundPartitionName = "menuBackground";

	// Token: 0x040016BE RID: 5822
	private static string MenuShadowPartitionName = "menuShadow";

	// Token: 0x040016BF RID: 5823
	private static string VCRPartitionName = "vcr";

	// Token: 0x040016C0 RID: 5824
	private static string SubMenuGeoPartitionName = "subMenuGeo";

	// Token: 0x040016C1 RID: 5825
	private static string SubMenuDetailPartitionName = "subMenuDetail";

	// Token: 0x040016C2 RID: 5826
	private static string MenuGeoPartitionName = "menuGeo";

	// Token: 0x040016C3 RID: 5827
	private static string StaticMenuGeoPartitionName = "staticMenuGeo";

	// Token: 0x040016C4 RID: 5828
	private static string PreviewObstaclePartitionName = "previewObstacle";

	// Token: 0x040016C5 RID: 5829
	private static string PreviewLinePartitionName = "previewLine";

	// Token: 0x040016C6 RID: 5830
	private static string PreviewStationPartitionName = "previewStation";

	// Token: 0x040016C7 RID: 5831
	private static string MenuDetailPartitionName = "menuDetail";

	// Token: 0x040016C8 RID: 5832
	private static string TipTargetPartitionName = "tipTarget";

	// Token: 0x040016C9 RID: 5833
	private static string PointerPartitionName = "pointer";

	// Token: 0x040016CA RID: 5834
	private static string AssetPartitionName = "asset";

	// Token: 0x040016CB RID: 5835
	private static string VignettePartitionName = "vignette";

	// Token: 0x040016CC RID: 5836
	private static string PhotoFramePartitionName = "photoFrame";

	// Token: 0x040016CD RID: 5837
	private static string EffectPartitionName = "effect";

	// Token: 0x040016CE RID: 5838
	private static string DebugPartitionName = "debug";
}
