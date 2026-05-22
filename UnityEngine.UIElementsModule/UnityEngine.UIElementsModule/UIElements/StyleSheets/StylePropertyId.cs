using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000400 RID: 1024
	internal enum StylePropertyId
	{
		// Token: 0x04000F23 RID: 3875
		Unknown,
		// Token: 0x04000F24 RID: 3876
		Custom = -1,
		// Token: 0x04000F25 RID: 3877
		AlignContent = 131072,
		// Token: 0x04000F26 RID: 3878
		AlignItems,
		// Token: 0x04000F27 RID: 3879
		AlignSelf,
		// Token: 0x04000F28 RID: 3880
		All = 262144,
		// Token: 0x04000F29 RID: 3881
		BackgroundColor = 458752,
		// Token: 0x04000F2A RID: 3882
		BackgroundImage,
		// Token: 0x04000F2B RID: 3883
		BackgroundPosition = 262145,
		// Token: 0x04000F2C RID: 3884
		BackgroundPositionX = 458754,
		// Token: 0x04000F2D RID: 3885
		BackgroundPositionY,
		// Token: 0x04000F2E RID: 3886
		BackgroundRepeat,
		// Token: 0x04000F2F RID: 3887
		BackgroundSize,
		// Token: 0x04000F30 RID: 3888
		BorderBottomColor,
		// Token: 0x04000F31 RID: 3889
		BorderBottomLeftRadius,
		// Token: 0x04000F32 RID: 3890
		BorderBottomRightRadius,
		// Token: 0x04000F33 RID: 3891
		BorderBottomWidth = 131075,
		// Token: 0x04000F34 RID: 3892
		BorderColor = 262146,
		// Token: 0x04000F35 RID: 3893
		BorderLeftColor = 458761,
		// Token: 0x04000F36 RID: 3894
		BorderLeftWidth = 131076,
		// Token: 0x04000F37 RID: 3895
		BorderRadius = 262147,
		// Token: 0x04000F38 RID: 3896
		BorderRightColor = 458762,
		// Token: 0x04000F39 RID: 3897
		BorderRightWidth = 131077,
		// Token: 0x04000F3A RID: 3898
		BorderTopColor = 458763,
		// Token: 0x04000F3B RID: 3899
		BorderTopLeftRadius,
		// Token: 0x04000F3C RID: 3900
		BorderTopRightRadius,
		// Token: 0x04000F3D RID: 3901
		BorderTopWidth = 131078,
		// Token: 0x04000F3E RID: 3902
		BorderWidth = 262148,
		// Token: 0x04000F3F RID: 3903
		Bottom = 131079,
		// Token: 0x04000F40 RID: 3904
		Color = 65536,
		// Token: 0x04000F41 RID: 3905
		Cursor = 196608,
		// Token: 0x04000F42 RID: 3906
		Display = 131080,
		// Token: 0x04000F43 RID: 3907
		Flex = 262149,
		// Token: 0x04000F44 RID: 3908
		FlexBasis = 131081,
		// Token: 0x04000F45 RID: 3909
		FlexDirection,
		// Token: 0x04000F46 RID: 3910
		FlexGrow,
		// Token: 0x04000F47 RID: 3911
		FlexShrink,
		// Token: 0x04000F48 RID: 3912
		FlexWrap,
		// Token: 0x04000F49 RID: 3913
		FontSize = 65537,
		// Token: 0x04000F4A RID: 3914
		Height = 131086,
		// Token: 0x04000F4B RID: 3915
		JustifyContent,
		// Token: 0x04000F4C RID: 3916
		Left,
		// Token: 0x04000F4D RID: 3917
		LetterSpacing = 65538,
		// Token: 0x04000F4E RID: 3918
		Margin = 262150,
		// Token: 0x04000F4F RID: 3919
		MarginBottom = 131089,
		// Token: 0x04000F50 RID: 3920
		MarginLeft,
		// Token: 0x04000F51 RID: 3921
		MarginRight,
		// Token: 0x04000F52 RID: 3922
		MarginTop,
		// Token: 0x04000F53 RID: 3923
		MaxHeight,
		// Token: 0x04000F54 RID: 3924
		MaxWidth,
		// Token: 0x04000F55 RID: 3925
		MinHeight,
		// Token: 0x04000F56 RID: 3926
		MinWidth,
		// Token: 0x04000F57 RID: 3927
		Opacity = 458766,
		// Token: 0x04000F58 RID: 3928
		Overflow,
		// Token: 0x04000F59 RID: 3929
		Padding = 262151,
		// Token: 0x04000F5A RID: 3930
		PaddingBottom = 131097,
		// Token: 0x04000F5B RID: 3931
		PaddingLeft,
		// Token: 0x04000F5C RID: 3932
		PaddingRight,
		// Token: 0x04000F5D RID: 3933
		PaddingTop,
		// Token: 0x04000F5E RID: 3934
		Position,
		// Token: 0x04000F5F RID: 3935
		Right,
		// Token: 0x04000F60 RID: 3936
		Rotate = 327680,
		// Token: 0x04000F61 RID: 3937
		Scale,
		// Token: 0x04000F62 RID: 3938
		TextOverflow = 196609,
		// Token: 0x04000F63 RID: 3939
		TextShadow = 65539,
		// Token: 0x04000F64 RID: 3940
		Top = 131103,
		// Token: 0x04000F65 RID: 3941
		TransformOrigin = 327682,
		// Token: 0x04000F66 RID: 3942
		Transition = 262152,
		// Token: 0x04000F67 RID: 3943
		TransitionDelay = 393216,
		// Token: 0x04000F68 RID: 3944
		TransitionDuration,
		// Token: 0x04000F69 RID: 3945
		TransitionProperty,
		// Token: 0x04000F6A RID: 3946
		TransitionTimingFunction,
		// Token: 0x04000F6B RID: 3947
		Translate = 327683,
		// Token: 0x04000F6C RID: 3948
		UnityBackgroundImageTintColor = 196610,
		// Token: 0x04000F6D RID: 3949
		UnityBackgroundScaleMode = 262153,
		// Token: 0x04000F6E RID: 3950
		UnityFont = 65540,
		// Token: 0x04000F6F RID: 3951
		UnityFontDefinition,
		// Token: 0x04000F70 RID: 3952
		UnityFontStyleAndWeight,
		// Token: 0x04000F71 RID: 3953
		UnityOverflowClipBox = 196611,
		// Token: 0x04000F72 RID: 3954
		UnityParagraphSpacing = 65543,
		// Token: 0x04000F73 RID: 3955
		UnitySliceBottom = 196612,
		// Token: 0x04000F74 RID: 3956
		UnitySliceLeft,
		// Token: 0x04000F75 RID: 3957
		UnitySliceRight,
		// Token: 0x04000F76 RID: 3958
		UnitySliceScale,
		// Token: 0x04000F77 RID: 3959
		UnitySliceTop,
		// Token: 0x04000F78 RID: 3960
		UnityTextAlign = 65544,
		// Token: 0x04000F79 RID: 3961
		UnityTextOutline = 262154,
		// Token: 0x04000F7A RID: 3962
		UnityTextOutlineColor = 65545,
		// Token: 0x04000F7B RID: 3963
		UnityTextOutlineWidth,
		// Token: 0x04000F7C RID: 3964
		UnityTextOverflowPosition = 196617,
		// Token: 0x04000F7D RID: 3965
		Visibility = 65547,
		// Token: 0x04000F7E RID: 3966
		WhiteSpace,
		// Token: 0x04000F7F RID: 3967
		Width = 131104,
		// Token: 0x04000F80 RID: 3968
		WordSpacing = 65549
	}
}
