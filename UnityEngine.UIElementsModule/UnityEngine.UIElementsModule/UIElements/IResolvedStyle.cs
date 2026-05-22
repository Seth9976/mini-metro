using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000283 RID: 643
	public interface IResolvedStyle
	{
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001115 RID: 4373
		Color backgroundColor { get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001116 RID: 4374
		Color borderBottomColor { get; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001117 RID: 4375
		float borderBottomLeftRadius { get; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001118 RID: 4376
		float borderBottomRightRadius { get; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001119 RID: 4377
		float borderBottomWidth { get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600111A RID: 4378
		Color borderLeftColor { get; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600111B RID: 4379
		float borderLeftWidth { get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600111C RID: 4380
		Color borderRightColor { get; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600111D RID: 4381
		float borderRightWidth { get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600111E RID: 4382
		Color borderTopColor { get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600111F RID: 4383
		float borderTopLeftRadius { get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001120 RID: 4384
		float borderTopRightRadius { get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001121 RID: 4385
		float borderTopWidth { get; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001122 RID: 4386
		float bottom { get; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001123 RID: 4387
		Color color { get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001124 RID: 4388
		DisplayStyle display { get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001125 RID: 4389
		FlexDirection flexDirection { get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001126 RID: 4390
		float flexGrow { get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001127 RID: 4391
		float flexShrink { get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001128 RID: 4392
		float height { get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001129 RID: 4393
		float left { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600112A RID: 4394
		float marginBottom { get; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600112B RID: 4395
		float marginLeft { get; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600112C RID: 4396
		float marginRight { get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600112D RID: 4397
		float marginTop { get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600112E RID: 4398
		StyleFloat minHeight { get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600112F RID: 4399
		StyleFloat minWidth { get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001130 RID: 4400
		float opacity { get; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001131 RID: 4401
		float paddingBottom { get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001132 RID: 4402
		float paddingLeft { get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001133 RID: 4403
		float paddingRight { get; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001134 RID: 4404
		float paddingTop { get; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001135 RID: 4405
		float right { get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001136 RID: 4406
		Scale scale { get; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001137 RID: 4407
		float top { get; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001138 RID: 4408
		Vector3 transformOrigin { get; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001139 RID: 4409
		Vector3 translate { get; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600113A RID: 4410
		Color unityBackgroundImageTintColor { get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600113B RID: 4411
		int unitySliceLeft { get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x0600113C RID: 4412
		int unitySliceRight { get; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x0600113D RID: 4413
		float unitySliceScale { get; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x0600113E RID: 4414
		Color unityTextOutlineColor { get; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600113F RID: 4415
		float unityTextOutlineWidth { get; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001140 RID: 4416
		Visibility visibility { get; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001141 RID: 4417
		float width { get; }
	}
}
