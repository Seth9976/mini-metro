using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000284 RID: 644
	public interface IStyle
	{
		// Token: 0x17000406 RID: 1030
		// (set) Token: 0x06001142 RID: 4418
		StyleColor backgroundColor { set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001143 RID: 4419
		StyleBackgroundSize backgroundSize { get; }

		// Token: 0x17000408 RID: 1032
		// (set) Token: 0x06001144 RID: 4420
		StyleColor borderBottomColor { set; }

		// Token: 0x17000409 RID: 1033
		// (set) Token: 0x06001145 RID: 4421
		StyleLength borderBottomLeftRadius { set; }

		// Token: 0x1700040A RID: 1034
		// (set) Token: 0x06001146 RID: 4422
		StyleLength borderBottomRightRadius { set; }

		// Token: 0x1700040B RID: 1035
		// (set) Token: 0x06001147 RID: 4423
		StyleFloat borderBottomWidth { set; }

		// Token: 0x1700040C RID: 1036
		// (set) Token: 0x06001148 RID: 4424
		StyleColor borderLeftColor { set; }

		// Token: 0x1700040D RID: 1037
		// (set) Token: 0x06001149 RID: 4425
		StyleFloat borderLeftWidth { set; }

		// Token: 0x1700040E RID: 1038
		// (set) Token: 0x0600114A RID: 4426
		StyleColor borderRightColor { set; }

		// Token: 0x1700040F RID: 1039
		// (set) Token: 0x0600114B RID: 4427
		StyleFloat borderRightWidth { set; }

		// Token: 0x17000410 RID: 1040
		// (set) Token: 0x0600114C RID: 4428
		StyleColor borderTopColor { set; }

		// Token: 0x17000411 RID: 1041
		// (set) Token: 0x0600114D RID: 4429
		StyleLength borderTopLeftRadius { set; }

		// Token: 0x17000412 RID: 1042
		// (set) Token: 0x0600114E RID: 4430
		StyleLength borderTopRightRadius { set; }

		// Token: 0x17000413 RID: 1043
		// (set) Token: 0x0600114F RID: 4431
		StyleFloat borderTopWidth { set; }

		// Token: 0x17000414 RID: 1044
		// (set) Token: 0x06001150 RID: 4432
		StyleLength bottom { set; }

		// Token: 0x17000415 RID: 1045
		// (set) Token: 0x06001151 RID: 4433
		StyleColor color { set; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001152 RID: 4434
		StyleCursor cursor { get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001153 RID: 4435
		// (set) Token: 0x06001154 RID: 4436
		StyleEnum<DisplayStyle> display { get; set; }

		// Token: 0x17000418 RID: 1048
		// (set) Token: 0x06001155 RID: 4437
		StyleLength flexBasis { set; }

		// Token: 0x17000419 RID: 1049
		// (set) Token: 0x06001156 RID: 4438
		StyleEnum<FlexDirection> flexDirection { set; }

		// Token: 0x1700041A RID: 1050
		// (set) Token: 0x06001157 RID: 4439
		StyleFloat flexGrow { set; }

		// Token: 0x1700041B RID: 1051
		// (set) Token: 0x06001158 RID: 4440
		StyleFloat flexShrink { set; }

		// Token: 0x1700041C RID: 1052
		// (set) Token: 0x06001159 RID: 4441
		StyleLength fontSize { set; }

		// Token: 0x1700041D RID: 1053
		// (set) Token: 0x0600115A RID: 4442
		StyleLength height { set; }

		// Token: 0x1700041E RID: 1054
		// (set) Token: 0x0600115B RID: 4443
		StyleLength left { set; }

		// Token: 0x1700041F RID: 1055
		// (set) Token: 0x0600115C RID: 4444
		StyleLength marginBottom { set; }

		// Token: 0x17000420 RID: 1056
		// (set) Token: 0x0600115D RID: 4445
		StyleLength marginLeft { set; }

		// Token: 0x17000421 RID: 1057
		// (set) Token: 0x0600115E RID: 4446
		StyleLength marginRight { set; }

		// Token: 0x17000422 RID: 1058
		// (set) Token: 0x0600115F RID: 4447
		StyleLength marginTop { set; }

		// Token: 0x17000423 RID: 1059
		// (set) Token: 0x06001160 RID: 4448
		StyleLength maxHeight { set; }

		// Token: 0x17000424 RID: 1060
		// (set) Token: 0x06001161 RID: 4449
		StyleLength maxWidth { set; }

		// Token: 0x17000425 RID: 1061
		// (set) Token: 0x06001162 RID: 4450
		StyleLength minWidth { set; }

		// Token: 0x17000426 RID: 1062
		// (set) Token: 0x06001163 RID: 4451
		StyleFloat opacity { set; }

		// Token: 0x17000427 RID: 1063
		// (set) Token: 0x06001164 RID: 4452
		StyleEnum<Overflow> overflow { set; }

		// Token: 0x17000428 RID: 1064
		// (set) Token: 0x06001165 RID: 4453
		StyleLength paddingBottom { set; }

		// Token: 0x17000429 RID: 1065
		// (set) Token: 0x06001166 RID: 4454
		StyleLength paddingLeft { set; }

		// Token: 0x1700042A RID: 1066
		// (set) Token: 0x06001167 RID: 4455
		StyleLength paddingRight { set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001168 RID: 4456
		// (set) Token: 0x06001169 RID: 4457
		StyleLength paddingTop { get; set; }

		// Token: 0x1700042C RID: 1068
		// (set) Token: 0x0600116A RID: 4458
		StyleEnum<Position> position { set; }

		// Token: 0x1700042D RID: 1069
		// (set) Token: 0x0600116B RID: 4459
		StyleLength right { set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600116C RID: 4460
		StyleRotate rotate { get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600116D RID: 4461
		StyleScale scale { get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600116E RID: 4462
		StyleTextShadow textShadow { get; }

		// Token: 0x17000431 RID: 1073
		// (set) Token: 0x0600116F RID: 4463
		StyleLength top { set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001170 RID: 4464
		StyleTransformOrigin transformOrigin { get; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001171 RID: 4465
		// (set) Token: 0x06001172 RID: 4466
		StyleTranslate translate { get; set; }

		// Token: 0x17000434 RID: 1076
		// (set) Token: 0x06001173 RID: 4467
		StyleColor unityBackgroundImageTintColor { set; }

		// Token: 0x17000435 RID: 1077
		// (set) Token: 0x06001174 RID: 4468
		StyleFont unityFont { set; }

		// Token: 0x17000436 RID: 1078
		// (set) Token: 0x06001175 RID: 4469
		StyleFontDefinition unityFontDefinition { set; }

		// Token: 0x17000437 RID: 1079
		// (set) Token: 0x06001176 RID: 4470
		StyleEnum<Visibility> visibility { set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001177 RID: 4471
		// (set) Token: 0x06001178 RID: 4472
		StyleLength width { get; set; }
	}
}
