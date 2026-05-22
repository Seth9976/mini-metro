using System;

namespace Steamworks
{
	// Token: 0x020000FD RID: 253
	public enum EControllerActionOrigin
	{
		// Token: 0x040003D0 RID: 976
		k_EControllerActionOrigin_None,
		// Token: 0x040003D1 RID: 977
		k_EControllerActionOrigin_A,
		// Token: 0x040003D2 RID: 978
		k_EControllerActionOrigin_B,
		// Token: 0x040003D3 RID: 979
		k_EControllerActionOrigin_X,
		// Token: 0x040003D4 RID: 980
		k_EControllerActionOrigin_Y,
		// Token: 0x040003D5 RID: 981
		k_EControllerActionOrigin_LeftBumper,
		// Token: 0x040003D6 RID: 982
		k_EControllerActionOrigin_RightBumper,
		// Token: 0x040003D7 RID: 983
		k_EControllerActionOrigin_LeftGrip,
		// Token: 0x040003D8 RID: 984
		k_EControllerActionOrigin_RightGrip,
		// Token: 0x040003D9 RID: 985
		k_EControllerActionOrigin_Start,
		// Token: 0x040003DA RID: 986
		k_EControllerActionOrigin_Back,
		// Token: 0x040003DB RID: 987
		k_EControllerActionOrigin_LeftPad_Touch,
		// Token: 0x040003DC RID: 988
		k_EControllerActionOrigin_LeftPad_Swipe,
		// Token: 0x040003DD RID: 989
		k_EControllerActionOrigin_LeftPad_Click,
		// Token: 0x040003DE RID: 990
		k_EControllerActionOrigin_LeftPad_DPadNorth,
		// Token: 0x040003DF RID: 991
		k_EControllerActionOrigin_LeftPad_DPadSouth,
		// Token: 0x040003E0 RID: 992
		k_EControllerActionOrigin_LeftPad_DPadWest,
		// Token: 0x040003E1 RID: 993
		k_EControllerActionOrigin_LeftPad_DPadEast,
		// Token: 0x040003E2 RID: 994
		k_EControllerActionOrigin_RightPad_Touch,
		// Token: 0x040003E3 RID: 995
		k_EControllerActionOrigin_RightPad_Swipe,
		// Token: 0x040003E4 RID: 996
		k_EControllerActionOrigin_RightPad_Click,
		// Token: 0x040003E5 RID: 997
		k_EControllerActionOrigin_RightPad_DPadNorth,
		// Token: 0x040003E6 RID: 998
		k_EControllerActionOrigin_RightPad_DPadSouth,
		// Token: 0x040003E7 RID: 999
		k_EControllerActionOrigin_RightPad_DPadWest,
		// Token: 0x040003E8 RID: 1000
		k_EControllerActionOrigin_RightPad_DPadEast,
		// Token: 0x040003E9 RID: 1001
		k_EControllerActionOrigin_LeftTrigger_Pull,
		// Token: 0x040003EA RID: 1002
		k_EControllerActionOrigin_LeftTrigger_Click,
		// Token: 0x040003EB RID: 1003
		k_EControllerActionOrigin_RightTrigger_Pull,
		// Token: 0x040003EC RID: 1004
		k_EControllerActionOrigin_RightTrigger_Click,
		// Token: 0x040003ED RID: 1005
		k_EControllerActionOrigin_LeftStick_Move,
		// Token: 0x040003EE RID: 1006
		k_EControllerActionOrigin_LeftStick_Click,
		// Token: 0x040003EF RID: 1007
		k_EControllerActionOrigin_LeftStick_DPadNorth,
		// Token: 0x040003F0 RID: 1008
		k_EControllerActionOrigin_LeftStick_DPadSouth,
		// Token: 0x040003F1 RID: 1009
		k_EControllerActionOrigin_LeftStick_DPadWest,
		// Token: 0x040003F2 RID: 1010
		k_EControllerActionOrigin_LeftStick_DPadEast,
		// Token: 0x040003F3 RID: 1011
		k_EControllerActionOrigin_Gyro_Move,
		// Token: 0x040003F4 RID: 1012
		k_EControllerActionOrigin_Gyro_Pitch,
		// Token: 0x040003F5 RID: 1013
		k_EControllerActionOrigin_Gyro_Yaw,
		// Token: 0x040003F6 RID: 1014
		k_EControllerActionOrigin_Gyro_Roll,
		// Token: 0x040003F7 RID: 1015
		k_EControllerActionOrigin_PS4_X,
		// Token: 0x040003F8 RID: 1016
		k_EControllerActionOrigin_PS4_Circle,
		// Token: 0x040003F9 RID: 1017
		k_EControllerActionOrigin_PS4_Triangle,
		// Token: 0x040003FA RID: 1018
		k_EControllerActionOrigin_PS4_Square,
		// Token: 0x040003FB RID: 1019
		k_EControllerActionOrigin_PS4_LeftBumper,
		// Token: 0x040003FC RID: 1020
		k_EControllerActionOrigin_PS4_RightBumper,
		// Token: 0x040003FD RID: 1021
		k_EControllerActionOrigin_PS4_Options,
		// Token: 0x040003FE RID: 1022
		k_EControllerActionOrigin_PS4_Share,
		// Token: 0x040003FF RID: 1023
		k_EControllerActionOrigin_PS4_LeftPad_Touch,
		// Token: 0x04000400 RID: 1024
		k_EControllerActionOrigin_PS4_LeftPad_Swipe,
		// Token: 0x04000401 RID: 1025
		k_EControllerActionOrigin_PS4_LeftPad_Click,
		// Token: 0x04000402 RID: 1026
		k_EControllerActionOrigin_PS4_LeftPad_DPadNorth,
		// Token: 0x04000403 RID: 1027
		k_EControllerActionOrigin_PS4_LeftPad_DPadSouth,
		// Token: 0x04000404 RID: 1028
		k_EControllerActionOrigin_PS4_LeftPad_DPadWest,
		// Token: 0x04000405 RID: 1029
		k_EControllerActionOrigin_PS4_LeftPad_DPadEast,
		// Token: 0x04000406 RID: 1030
		k_EControllerActionOrigin_PS4_RightPad_Touch,
		// Token: 0x04000407 RID: 1031
		k_EControllerActionOrigin_PS4_RightPad_Swipe,
		// Token: 0x04000408 RID: 1032
		k_EControllerActionOrigin_PS4_RightPad_Click,
		// Token: 0x04000409 RID: 1033
		k_EControllerActionOrigin_PS4_RightPad_DPadNorth,
		// Token: 0x0400040A RID: 1034
		k_EControllerActionOrigin_PS4_RightPad_DPadSouth,
		// Token: 0x0400040B RID: 1035
		k_EControllerActionOrigin_PS4_RightPad_DPadWest,
		// Token: 0x0400040C RID: 1036
		k_EControllerActionOrigin_PS4_RightPad_DPadEast,
		// Token: 0x0400040D RID: 1037
		k_EControllerActionOrigin_PS4_CenterPad_Touch,
		// Token: 0x0400040E RID: 1038
		k_EControllerActionOrigin_PS4_CenterPad_Swipe,
		// Token: 0x0400040F RID: 1039
		k_EControllerActionOrigin_PS4_CenterPad_Click,
		// Token: 0x04000410 RID: 1040
		k_EControllerActionOrigin_PS4_CenterPad_DPadNorth,
		// Token: 0x04000411 RID: 1041
		k_EControllerActionOrigin_PS4_CenterPad_DPadSouth,
		// Token: 0x04000412 RID: 1042
		k_EControllerActionOrigin_PS4_CenterPad_DPadWest,
		// Token: 0x04000413 RID: 1043
		k_EControllerActionOrigin_PS4_CenterPad_DPadEast,
		// Token: 0x04000414 RID: 1044
		k_EControllerActionOrigin_PS4_LeftTrigger_Pull,
		// Token: 0x04000415 RID: 1045
		k_EControllerActionOrigin_PS4_LeftTrigger_Click,
		// Token: 0x04000416 RID: 1046
		k_EControllerActionOrigin_PS4_RightTrigger_Pull,
		// Token: 0x04000417 RID: 1047
		k_EControllerActionOrigin_PS4_RightTrigger_Click,
		// Token: 0x04000418 RID: 1048
		k_EControllerActionOrigin_PS4_LeftStick_Move,
		// Token: 0x04000419 RID: 1049
		k_EControllerActionOrigin_PS4_LeftStick_Click,
		// Token: 0x0400041A RID: 1050
		k_EControllerActionOrigin_PS4_LeftStick_DPadNorth,
		// Token: 0x0400041B RID: 1051
		k_EControllerActionOrigin_PS4_LeftStick_DPadSouth,
		// Token: 0x0400041C RID: 1052
		k_EControllerActionOrigin_PS4_LeftStick_DPadWest,
		// Token: 0x0400041D RID: 1053
		k_EControllerActionOrigin_PS4_LeftStick_DPadEast,
		// Token: 0x0400041E RID: 1054
		k_EControllerActionOrigin_PS4_RightStick_Move,
		// Token: 0x0400041F RID: 1055
		k_EControllerActionOrigin_PS4_RightStick_Click,
		// Token: 0x04000420 RID: 1056
		k_EControllerActionOrigin_PS4_RightStick_DPadNorth,
		// Token: 0x04000421 RID: 1057
		k_EControllerActionOrigin_PS4_RightStick_DPadSouth,
		// Token: 0x04000422 RID: 1058
		k_EControllerActionOrigin_PS4_RightStick_DPadWest,
		// Token: 0x04000423 RID: 1059
		k_EControllerActionOrigin_PS4_RightStick_DPadEast,
		// Token: 0x04000424 RID: 1060
		k_EControllerActionOrigin_PS4_DPad_North,
		// Token: 0x04000425 RID: 1061
		k_EControllerActionOrigin_PS4_DPad_South,
		// Token: 0x04000426 RID: 1062
		k_EControllerActionOrigin_PS4_DPad_West,
		// Token: 0x04000427 RID: 1063
		k_EControllerActionOrigin_PS4_DPad_East,
		// Token: 0x04000428 RID: 1064
		k_EControllerActionOrigin_PS4_Gyro_Move,
		// Token: 0x04000429 RID: 1065
		k_EControllerActionOrigin_PS4_Gyro_Pitch,
		// Token: 0x0400042A RID: 1066
		k_EControllerActionOrigin_PS4_Gyro_Yaw,
		// Token: 0x0400042B RID: 1067
		k_EControllerActionOrigin_PS4_Gyro_Roll,
		// Token: 0x0400042C RID: 1068
		k_EControllerActionOrigin_XBoxOne_A,
		// Token: 0x0400042D RID: 1069
		k_EControllerActionOrigin_XBoxOne_B,
		// Token: 0x0400042E RID: 1070
		k_EControllerActionOrigin_XBoxOne_X,
		// Token: 0x0400042F RID: 1071
		k_EControllerActionOrigin_XBoxOne_Y,
		// Token: 0x04000430 RID: 1072
		k_EControllerActionOrigin_XBoxOne_LeftBumper,
		// Token: 0x04000431 RID: 1073
		k_EControllerActionOrigin_XBoxOne_RightBumper,
		// Token: 0x04000432 RID: 1074
		k_EControllerActionOrigin_XBoxOne_Menu,
		// Token: 0x04000433 RID: 1075
		k_EControllerActionOrigin_XBoxOne_View,
		// Token: 0x04000434 RID: 1076
		k_EControllerActionOrigin_XBoxOne_LeftTrigger_Pull,
		// Token: 0x04000435 RID: 1077
		k_EControllerActionOrigin_XBoxOne_LeftTrigger_Click,
		// Token: 0x04000436 RID: 1078
		k_EControllerActionOrigin_XBoxOne_RightTrigger_Pull,
		// Token: 0x04000437 RID: 1079
		k_EControllerActionOrigin_XBoxOne_RightTrigger_Click,
		// Token: 0x04000438 RID: 1080
		k_EControllerActionOrigin_XBoxOne_LeftStick_Move,
		// Token: 0x04000439 RID: 1081
		k_EControllerActionOrigin_XBoxOne_LeftStick_Click,
		// Token: 0x0400043A RID: 1082
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadNorth,
		// Token: 0x0400043B RID: 1083
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadSouth,
		// Token: 0x0400043C RID: 1084
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadWest,
		// Token: 0x0400043D RID: 1085
		k_EControllerActionOrigin_XBoxOne_LeftStick_DPadEast,
		// Token: 0x0400043E RID: 1086
		k_EControllerActionOrigin_XBoxOne_RightStick_Move,
		// Token: 0x0400043F RID: 1087
		k_EControllerActionOrigin_XBoxOne_RightStick_Click,
		// Token: 0x04000440 RID: 1088
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadNorth,
		// Token: 0x04000441 RID: 1089
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadSouth,
		// Token: 0x04000442 RID: 1090
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadWest,
		// Token: 0x04000443 RID: 1091
		k_EControllerActionOrigin_XBoxOne_RightStick_DPadEast,
		// Token: 0x04000444 RID: 1092
		k_EControllerActionOrigin_XBoxOne_DPad_North,
		// Token: 0x04000445 RID: 1093
		k_EControllerActionOrigin_XBoxOne_DPad_South,
		// Token: 0x04000446 RID: 1094
		k_EControllerActionOrigin_XBoxOne_DPad_West,
		// Token: 0x04000447 RID: 1095
		k_EControllerActionOrigin_XBoxOne_DPad_East,
		// Token: 0x04000448 RID: 1096
		k_EControllerActionOrigin_XBox360_A,
		// Token: 0x04000449 RID: 1097
		k_EControllerActionOrigin_XBox360_B,
		// Token: 0x0400044A RID: 1098
		k_EControllerActionOrigin_XBox360_X,
		// Token: 0x0400044B RID: 1099
		k_EControllerActionOrigin_XBox360_Y,
		// Token: 0x0400044C RID: 1100
		k_EControllerActionOrigin_XBox360_LeftBumper,
		// Token: 0x0400044D RID: 1101
		k_EControllerActionOrigin_XBox360_RightBumper,
		// Token: 0x0400044E RID: 1102
		k_EControllerActionOrigin_XBox360_Start,
		// Token: 0x0400044F RID: 1103
		k_EControllerActionOrigin_XBox360_Back,
		// Token: 0x04000450 RID: 1104
		k_EControllerActionOrigin_XBox360_LeftTrigger_Pull,
		// Token: 0x04000451 RID: 1105
		k_EControllerActionOrigin_XBox360_LeftTrigger_Click,
		// Token: 0x04000452 RID: 1106
		k_EControllerActionOrigin_XBox360_RightTrigger_Pull,
		// Token: 0x04000453 RID: 1107
		k_EControllerActionOrigin_XBox360_RightTrigger_Click,
		// Token: 0x04000454 RID: 1108
		k_EControllerActionOrigin_XBox360_LeftStick_Move,
		// Token: 0x04000455 RID: 1109
		k_EControllerActionOrigin_XBox360_LeftStick_Click,
		// Token: 0x04000456 RID: 1110
		k_EControllerActionOrigin_XBox360_LeftStick_DPadNorth,
		// Token: 0x04000457 RID: 1111
		k_EControllerActionOrigin_XBox360_LeftStick_DPadSouth,
		// Token: 0x04000458 RID: 1112
		k_EControllerActionOrigin_XBox360_LeftStick_DPadWest,
		// Token: 0x04000459 RID: 1113
		k_EControllerActionOrigin_XBox360_LeftStick_DPadEast,
		// Token: 0x0400045A RID: 1114
		k_EControllerActionOrigin_XBox360_RightStick_Move,
		// Token: 0x0400045B RID: 1115
		k_EControllerActionOrigin_XBox360_RightStick_Click,
		// Token: 0x0400045C RID: 1116
		k_EControllerActionOrigin_XBox360_RightStick_DPadNorth,
		// Token: 0x0400045D RID: 1117
		k_EControllerActionOrigin_XBox360_RightStick_DPadSouth,
		// Token: 0x0400045E RID: 1118
		k_EControllerActionOrigin_XBox360_RightStick_DPadWest,
		// Token: 0x0400045F RID: 1119
		k_EControllerActionOrigin_XBox360_RightStick_DPadEast,
		// Token: 0x04000460 RID: 1120
		k_EControllerActionOrigin_XBox360_DPad_North,
		// Token: 0x04000461 RID: 1121
		k_EControllerActionOrigin_XBox360_DPad_South,
		// Token: 0x04000462 RID: 1122
		k_EControllerActionOrigin_XBox360_DPad_West,
		// Token: 0x04000463 RID: 1123
		k_EControllerActionOrigin_XBox360_DPad_East,
		// Token: 0x04000464 RID: 1124
		k_EControllerActionOrigin_SteamV2_A,
		// Token: 0x04000465 RID: 1125
		k_EControllerActionOrigin_SteamV2_B,
		// Token: 0x04000466 RID: 1126
		k_EControllerActionOrigin_SteamV2_X,
		// Token: 0x04000467 RID: 1127
		k_EControllerActionOrigin_SteamV2_Y,
		// Token: 0x04000468 RID: 1128
		k_EControllerActionOrigin_SteamV2_LeftBumper,
		// Token: 0x04000469 RID: 1129
		k_EControllerActionOrigin_SteamV2_RightBumper,
		// Token: 0x0400046A RID: 1130
		k_EControllerActionOrigin_SteamV2_LeftGrip_Lower,
		// Token: 0x0400046B RID: 1131
		k_EControllerActionOrigin_SteamV2_LeftGrip_Upper,
		// Token: 0x0400046C RID: 1132
		k_EControllerActionOrigin_SteamV2_RightGrip_Lower,
		// Token: 0x0400046D RID: 1133
		k_EControllerActionOrigin_SteamV2_RightGrip_Upper,
		// Token: 0x0400046E RID: 1134
		k_EControllerActionOrigin_SteamV2_LeftBumper_Pressure,
		// Token: 0x0400046F RID: 1135
		k_EControllerActionOrigin_SteamV2_RightBumper_Pressure,
		// Token: 0x04000470 RID: 1136
		k_EControllerActionOrigin_SteamV2_LeftGrip_Pressure,
		// Token: 0x04000471 RID: 1137
		k_EControllerActionOrigin_SteamV2_RightGrip_Pressure,
		// Token: 0x04000472 RID: 1138
		k_EControllerActionOrigin_SteamV2_LeftGrip_Upper_Pressure,
		// Token: 0x04000473 RID: 1139
		k_EControllerActionOrigin_SteamV2_RightGrip_Upper_Pressure,
		// Token: 0x04000474 RID: 1140
		k_EControllerActionOrigin_SteamV2_Start,
		// Token: 0x04000475 RID: 1141
		k_EControllerActionOrigin_SteamV2_Back,
		// Token: 0x04000476 RID: 1142
		k_EControllerActionOrigin_SteamV2_LeftPad_Touch,
		// Token: 0x04000477 RID: 1143
		k_EControllerActionOrigin_SteamV2_LeftPad_Swipe,
		// Token: 0x04000478 RID: 1144
		k_EControllerActionOrigin_SteamV2_LeftPad_Click,
		// Token: 0x04000479 RID: 1145
		k_EControllerActionOrigin_SteamV2_LeftPad_Pressure,
		// Token: 0x0400047A RID: 1146
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadNorth,
		// Token: 0x0400047B RID: 1147
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadSouth,
		// Token: 0x0400047C RID: 1148
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadWest,
		// Token: 0x0400047D RID: 1149
		k_EControllerActionOrigin_SteamV2_LeftPad_DPadEast,
		// Token: 0x0400047E RID: 1150
		k_EControllerActionOrigin_SteamV2_RightPad_Touch,
		// Token: 0x0400047F RID: 1151
		k_EControllerActionOrigin_SteamV2_RightPad_Swipe,
		// Token: 0x04000480 RID: 1152
		k_EControllerActionOrigin_SteamV2_RightPad_Click,
		// Token: 0x04000481 RID: 1153
		k_EControllerActionOrigin_SteamV2_RightPad_Pressure,
		// Token: 0x04000482 RID: 1154
		k_EControllerActionOrigin_SteamV2_RightPad_DPadNorth,
		// Token: 0x04000483 RID: 1155
		k_EControllerActionOrigin_SteamV2_RightPad_DPadSouth,
		// Token: 0x04000484 RID: 1156
		k_EControllerActionOrigin_SteamV2_RightPad_DPadWest,
		// Token: 0x04000485 RID: 1157
		k_EControllerActionOrigin_SteamV2_RightPad_DPadEast,
		// Token: 0x04000486 RID: 1158
		k_EControllerActionOrigin_SteamV2_LeftTrigger_Pull,
		// Token: 0x04000487 RID: 1159
		k_EControllerActionOrigin_SteamV2_LeftTrigger_Click,
		// Token: 0x04000488 RID: 1160
		k_EControllerActionOrigin_SteamV2_RightTrigger_Pull,
		// Token: 0x04000489 RID: 1161
		k_EControllerActionOrigin_SteamV2_RightTrigger_Click,
		// Token: 0x0400048A RID: 1162
		k_EControllerActionOrigin_SteamV2_LeftStick_Move,
		// Token: 0x0400048B RID: 1163
		k_EControllerActionOrigin_SteamV2_LeftStick_Click,
		// Token: 0x0400048C RID: 1164
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadNorth,
		// Token: 0x0400048D RID: 1165
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadSouth,
		// Token: 0x0400048E RID: 1166
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadWest,
		// Token: 0x0400048F RID: 1167
		k_EControllerActionOrigin_SteamV2_LeftStick_DPadEast,
		// Token: 0x04000490 RID: 1168
		k_EControllerActionOrigin_SteamV2_Gyro_Move,
		// Token: 0x04000491 RID: 1169
		k_EControllerActionOrigin_SteamV2_Gyro_Pitch,
		// Token: 0x04000492 RID: 1170
		k_EControllerActionOrigin_SteamV2_Gyro_Yaw,
		// Token: 0x04000493 RID: 1171
		k_EControllerActionOrigin_SteamV2_Gyro_Roll,
		// Token: 0x04000494 RID: 1172
		k_EControllerActionOrigin_Switch_A,
		// Token: 0x04000495 RID: 1173
		k_EControllerActionOrigin_Switch_B,
		// Token: 0x04000496 RID: 1174
		k_EControllerActionOrigin_Switch_X,
		// Token: 0x04000497 RID: 1175
		k_EControllerActionOrigin_Switch_Y,
		// Token: 0x04000498 RID: 1176
		k_EControllerActionOrigin_Switch_LeftBumper,
		// Token: 0x04000499 RID: 1177
		k_EControllerActionOrigin_Switch_RightBumper,
		// Token: 0x0400049A RID: 1178
		k_EControllerActionOrigin_Switch_Plus,
		// Token: 0x0400049B RID: 1179
		k_EControllerActionOrigin_Switch_Minus,
		// Token: 0x0400049C RID: 1180
		k_EControllerActionOrigin_Switch_Capture,
		// Token: 0x0400049D RID: 1181
		k_EControllerActionOrigin_Switch_LeftTrigger_Pull,
		// Token: 0x0400049E RID: 1182
		k_EControllerActionOrigin_Switch_LeftTrigger_Click,
		// Token: 0x0400049F RID: 1183
		k_EControllerActionOrigin_Switch_RightTrigger_Pull,
		// Token: 0x040004A0 RID: 1184
		k_EControllerActionOrigin_Switch_RightTrigger_Click,
		// Token: 0x040004A1 RID: 1185
		k_EControllerActionOrigin_Switch_LeftStick_Move,
		// Token: 0x040004A2 RID: 1186
		k_EControllerActionOrigin_Switch_LeftStick_Click,
		// Token: 0x040004A3 RID: 1187
		k_EControllerActionOrigin_Switch_LeftStick_DPadNorth,
		// Token: 0x040004A4 RID: 1188
		k_EControllerActionOrigin_Switch_LeftStick_DPadSouth,
		// Token: 0x040004A5 RID: 1189
		k_EControllerActionOrigin_Switch_LeftStick_DPadWest,
		// Token: 0x040004A6 RID: 1190
		k_EControllerActionOrigin_Switch_LeftStick_DPadEast,
		// Token: 0x040004A7 RID: 1191
		k_EControllerActionOrigin_Switch_RightStick_Move,
		// Token: 0x040004A8 RID: 1192
		k_EControllerActionOrigin_Switch_RightStick_Click,
		// Token: 0x040004A9 RID: 1193
		k_EControllerActionOrigin_Switch_RightStick_DPadNorth,
		// Token: 0x040004AA RID: 1194
		k_EControllerActionOrigin_Switch_RightStick_DPadSouth,
		// Token: 0x040004AB RID: 1195
		k_EControllerActionOrigin_Switch_RightStick_DPadWest,
		// Token: 0x040004AC RID: 1196
		k_EControllerActionOrigin_Switch_RightStick_DPadEast,
		// Token: 0x040004AD RID: 1197
		k_EControllerActionOrigin_Switch_DPad_North,
		// Token: 0x040004AE RID: 1198
		k_EControllerActionOrigin_Switch_DPad_South,
		// Token: 0x040004AF RID: 1199
		k_EControllerActionOrigin_Switch_DPad_West,
		// Token: 0x040004B0 RID: 1200
		k_EControllerActionOrigin_Switch_DPad_East,
		// Token: 0x040004B1 RID: 1201
		k_EControllerActionOrigin_Switch_ProGyro_Move,
		// Token: 0x040004B2 RID: 1202
		k_EControllerActionOrigin_Switch_ProGyro_Pitch,
		// Token: 0x040004B3 RID: 1203
		k_EControllerActionOrigin_Switch_ProGyro_Yaw,
		// Token: 0x040004B4 RID: 1204
		k_EControllerActionOrigin_Switch_ProGyro_Roll,
		// Token: 0x040004B5 RID: 1205
		k_EControllerActionOrigin_Switch_RightGyro_Move,
		// Token: 0x040004B6 RID: 1206
		k_EControllerActionOrigin_Switch_RightGyro_Pitch,
		// Token: 0x040004B7 RID: 1207
		k_EControllerActionOrigin_Switch_RightGyro_Yaw,
		// Token: 0x040004B8 RID: 1208
		k_EControllerActionOrigin_Switch_RightGyro_Roll,
		// Token: 0x040004B9 RID: 1209
		k_EControllerActionOrigin_Switch_LeftGyro_Move,
		// Token: 0x040004BA RID: 1210
		k_EControllerActionOrigin_Switch_LeftGyro_Pitch,
		// Token: 0x040004BB RID: 1211
		k_EControllerActionOrigin_Switch_LeftGyro_Yaw,
		// Token: 0x040004BC RID: 1212
		k_EControllerActionOrigin_Switch_LeftGyro_Roll,
		// Token: 0x040004BD RID: 1213
		k_EControllerActionOrigin_Switch_LeftGrip_Lower,
		// Token: 0x040004BE RID: 1214
		k_EControllerActionOrigin_Switch_LeftGrip_Upper,
		// Token: 0x040004BF RID: 1215
		k_EControllerActionOrigin_Switch_RightGrip_Lower,
		// Token: 0x040004C0 RID: 1216
		k_EControllerActionOrigin_Switch_RightGrip_Upper,
		// Token: 0x040004C1 RID: 1217
		k_EControllerActionOrigin_PS4_DPad_Move,
		// Token: 0x040004C2 RID: 1218
		k_EControllerActionOrigin_XBoxOne_DPad_Move,
		// Token: 0x040004C3 RID: 1219
		k_EControllerActionOrigin_XBox360_DPad_Move,
		// Token: 0x040004C4 RID: 1220
		k_EControllerActionOrigin_Switch_DPad_Move,
		// Token: 0x040004C5 RID: 1221
		k_EControllerActionOrigin_Count,
		// Token: 0x040004C6 RID: 1222
		k_EControllerActionOrigin_MaximumPossibleValue = 32767
	}
}
