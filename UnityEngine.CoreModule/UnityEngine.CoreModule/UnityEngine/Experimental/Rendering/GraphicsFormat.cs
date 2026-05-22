using System;
using System.ComponentModel;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x020002A8 RID: 680
	public enum GraphicsFormat
	{
		// Token: 0x04000806 RID: 2054
		None,
		// Token: 0x04000807 RID: 2055
		R8_SRGB,
		// Token: 0x04000808 RID: 2056
		R8G8_SRGB,
		// Token: 0x04000809 RID: 2057
		R8G8B8_SRGB,
		// Token: 0x0400080A RID: 2058
		R8G8B8A8_SRGB,
		// Token: 0x0400080B RID: 2059
		R8_UNorm,
		// Token: 0x0400080C RID: 2060
		R8G8_UNorm,
		// Token: 0x0400080D RID: 2061
		R8G8B8_UNorm,
		// Token: 0x0400080E RID: 2062
		R8G8B8A8_UNorm,
		// Token: 0x0400080F RID: 2063
		R8_SNorm,
		// Token: 0x04000810 RID: 2064
		R8G8_SNorm,
		// Token: 0x04000811 RID: 2065
		R8G8B8_SNorm,
		// Token: 0x04000812 RID: 2066
		R8G8B8A8_SNorm,
		// Token: 0x04000813 RID: 2067
		R8_UInt,
		// Token: 0x04000814 RID: 2068
		R8G8_UInt,
		// Token: 0x04000815 RID: 2069
		R8G8B8_UInt,
		// Token: 0x04000816 RID: 2070
		R8G8B8A8_UInt,
		// Token: 0x04000817 RID: 2071
		R8_SInt,
		// Token: 0x04000818 RID: 2072
		R8G8_SInt,
		// Token: 0x04000819 RID: 2073
		R8G8B8_SInt,
		// Token: 0x0400081A RID: 2074
		R8G8B8A8_SInt,
		// Token: 0x0400081B RID: 2075
		R16_UNorm,
		// Token: 0x0400081C RID: 2076
		R16G16_UNorm,
		// Token: 0x0400081D RID: 2077
		R16G16B16_UNorm,
		// Token: 0x0400081E RID: 2078
		R16G16B16A16_UNorm,
		// Token: 0x0400081F RID: 2079
		R16_SNorm,
		// Token: 0x04000820 RID: 2080
		R16G16_SNorm,
		// Token: 0x04000821 RID: 2081
		R16G16B16_SNorm,
		// Token: 0x04000822 RID: 2082
		R16G16B16A16_SNorm,
		// Token: 0x04000823 RID: 2083
		R16_UInt,
		// Token: 0x04000824 RID: 2084
		R16G16_UInt,
		// Token: 0x04000825 RID: 2085
		R16G16B16_UInt,
		// Token: 0x04000826 RID: 2086
		R16G16B16A16_UInt,
		// Token: 0x04000827 RID: 2087
		R16_SInt,
		// Token: 0x04000828 RID: 2088
		R16G16_SInt,
		// Token: 0x04000829 RID: 2089
		R16G16B16_SInt,
		// Token: 0x0400082A RID: 2090
		R16G16B16A16_SInt,
		// Token: 0x0400082B RID: 2091
		R32_UInt,
		// Token: 0x0400082C RID: 2092
		R32G32_UInt,
		// Token: 0x0400082D RID: 2093
		R32G32B32_UInt,
		// Token: 0x0400082E RID: 2094
		R32G32B32A32_UInt,
		// Token: 0x0400082F RID: 2095
		R32_SInt,
		// Token: 0x04000830 RID: 2096
		R32G32_SInt,
		// Token: 0x04000831 RID: 2097
		R32G32B32_SInt,
		// Token: 0x04000832 RID: 2098
		R32G32B32A32_SInt,
		// Token: 0x04000833 RID: 2099
		R16_SFloat,
		// Token: 0x04000834 RID: 2100
		R16G16_SFloat,
		// Token: 0x04000835 RID: 2101
		R16G16B16_SFloat,
		// Token: 0x04000836 RID: 2102
		R16G16B16A16_SFloat,
		// Token: 0x04000837 RID: 2103
		R32_SFloat,
		// Token: 0x04000838 RID: 2104
		R32G32_SFloat,
		// Token: 0x04000839 RID: 2105
		R32G32B32_SFloat,
		// Token: 0x0400083A RID: 2106
		R32G32B32A32_SFloat,
		// Token: 0x0400083B RID: 2107
		B8G8R8_SRGB = 56,
		// Token: 0x0400083C RID: 2108
		B8G8R8A8_SRGB,
		// Token: 0x0400083D RID: 2109
		B8G8R8_UNorm,
		// Token: 0x0400083E RID: 2110
		B8G8R8A8_UNorm,
		// Token: 0x0400083F RID: 2111
		B8G8R8_SNorm,
		// Token: 0x04000840 RID: 2112
		B8G8R8A8_SNorm,
		// Token: 0x04000841 RID: 2113
		B8G8R8_UInt,
		// Token: 0x04000842 RID: 2114
		B8G8R8A8_UInt,
		// Token: 0x04000843 RID: 2115
		B8G8R8_SInt,
		// Token: 0x04000844 RID: 2116
		B8G8R8A8_SInt,
		// Token: 0x04000845 RID: 2117
		R4G4B4A4_UNormPack16,
		// Token: 0x04000846 RID: 2118
		B4G4R4A4_UNormPack16,
		// Token: 0x04000847 RID: 2119
		R5G6B5_UNormPack16,
		// Token: 0x04000848 RID: 2120
		B5G6R5_UNormPack16,
		// Token: 0x04000849 RID: 2121
		R5G5B5A1_UNormPack16,
		// Token: 0x0400084A RID: 2122
		B5G5R5A1_UNormPack16,
		// Token: 0x0400084B RID: 2123
		A1R5G5B5_UNormPack16,
		// Token: 0x0400084C RID: 2124
		E5B9G9R9_UFloatPack32,
		// Token: 0x0400084D RID: 2125
		B10G11R11_UFloatPack32,
		// Token: 0x0400084E RID: 2126
		A2B10G10R10_UNormPack32,
		// Token: 0x0400084F RID: 2127
		A2B10G10R10_UIntPack32,
		// Token: 0x04000850 RID: 2128
		A2B10G10R10_SIntPack32,
		// Token: 0x04000851 RID: 2129
		A2R10G10B10_UNormPack32,
		// Token: 0x04000852 RID: 2130
		A2R10G10B10_UIntPack32,
		// Token: 0x04000853 RID: 2131
		A2R10G10B10_SIntPack32,
		// Token: 0x04000854 RID: 2132
		A2R10G10B10_XRSRGBPack32,
		// Token: 0x04000855 RID: 2133
		A2R10G10B10_XRUNormPack32,
		// Token: 0x04000856 RID: 2134
		R10G10B10_XRSRGBPack32,
		// Token: 0x04000857 RID: 2135
		R10G10B10_XRUNormPack32,
		// Token: 0x04000858 RID: 2136
		A10R10G10B10_XRSRGBPack32,
		// Token: 0x04000859 RID: 2137
		A10R10G10B10_XRUNormPack32,
		// Token: 0x0400085A RID: 2138
		D16_UNorm = 90,
		// Token: 0x0400085B RID: 2139
		D24_UNorm,
		// Token: 0x0400085C RID: 2140
		D24_UNorm_S8_UInt,
		// Token: 0x0400085D RID: 2141
		D32_SFloat,
		// Token: 0x0400085E RID: 2142
		D32_SFloat_S8_UInt,
		// Token: 0x0400085F RID: 2143
		S8_UInt,
		// Token: 0x04000860 RID: 2144
		[Obsolete("Enum member GraphicsFormat.RGB_DXT1_SRGB has been deprecated. Use GraphicsFormat.RGBA_DXT1_SRGB instead (UnityUpgradable) -> RGBA_DXT1_SRGB", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		RGB_DXT1_SRGB,
		// Token: 0x04000861 RID: 2145
		RGBA_DXT1_SRGB = 96,
		// Token: 0x04000862 RID: 2146
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member GraphicsFormat.RGB_DXT1_UNorm has been deprecated. Use GraphicsFormat.RGBA_DXT1_UNorm instead (UnityUpgradable) -> RGBA_DXT1_UNorm", true)]
		RGB_DXT1_UNorm,
		// Token: 0x04000863 RID: 2147
		RGBA_DXT1_UNorm = 97,
		// Token: 0x04000864 RID: 2148
		RGBA_DXT3_SRGB,
		// Token: 0x04000865 RID: 2149
		RGBA_DXT3_UNorm,
		// Token: 0x04000866 RID: 2150
		RGBA_DXT5_SRGB,
		// Token: 0x04000867 RID: 2151
		RGBA_DXT5_UNorm,
		// Token: 0x04000868 RID: 2152
		R_BC4_UNorm,
		// Token: 0x04000869 RID: 2153
		R_BC4_SNorm,
		// Token: 0x0400086A RID: 2154
		RG_BC5_UNorm,
		// Token: 0x0400086B RID: 2155
		RG_BC5_SNorm,
		// Token: 0x0400086C RID: 2156
		RGB_BC6H_UFloat,
		// Token: 0x0400086D RID: 2157
		RGB_BC6H_SFloat,
		// Token: 0x0400086E RID: 2158
		RGBA_BC7_SRGB,
		// Token: 0x0400086F RID: 2159
		RGBA_BC7_UNorm,
		// Token: 0x04000870 RID: 2160
		RGB_PVRTC_2Bpp_SRGB,
		// Token: 0x04000871 RID: 2161
		RGB_PVRTC_2Bpp_UNorm,
		// Token: 0x04000872 RID: 2162
		RGB_PVRTC_4Bpp_SRGB,
		// Token: 0x04000873 RID: 2163
		RGB_PVRTC_4Bpp_UNorm,
		// Token: 0x04000874 RID: 2164
		RGBA_PVRTC_2Bpp_SRGB,
		// Token: 0x04000875 RID: 2165
		RGBA_PVRTC_2Bpp_UNorm,
		// Token: 0x04000876 RID: 2166
		RGBA_PVRTC_4Bpp_SRGB,
		// Token: 0x04000877 RID: 2167
		RGBA_PVRTC_4Bpp_UNorm,
		// Token: 0x04000878 RID: 2168
		RGB_ETC_UNorm,
		// Token: 0x04000879 RID: 2169
		RGB_ETC2_SRGB,
		// Token: 0x0400087A RID: 2170
		RGB_ETC2_UNorm,
		// Token: 0x0400087B RID: 2171
		RGB_A1_ETC2_SRGB,
		// Token: 0x0400087C RID: 2172
		RGB_A1_ETC2_UNorm,
		// Token: 0x0400087D RID: 2173
		RGBA_ETC2_SRGB,
		// Token: 0x0400087E RID: 2174
		RGBA_ETC2_UNorm,
		// Token: 0x0400087F RID: 2175
		R_EAC_UNorm,
		// Token: 0x04000880 RID: 2176
		R_EAC_SNorm,
		// Token: 0x04000881 RID: 2177
		RG_EAC_UNorm,
		// Token: 0x04000882 RID: 2178
		RG_EAC_SNorm,
		// Token: 0x04000883 RID: 2179
		RGBA_ASTC4X4_SRGB,
		// Token: 0x04000884 RID: 2180
		RGBA_ASTC4X4_UNorm,
		// Token: 0x04000885 RID: 2181
		RGBA_ASTC5X5_SRGB,
		// Token: 0x04000886 RID: 2182
		RGBA_ASTC5X5_UNorm,
		// Token: 0x04000887 RID: 2183
		RGBA_ASTC6X6_SRGB,
		// Token: 0x04000888 RID: 2184
		RGBA_ASTC6X6_UNorm,
		// Token: 0x04000889 RID: 2185
		RGBA_ASTC8X8_SRGB,
		// Token: 0x0400088A RID: 2186
		RGBA_ASTC8X8_UNorm,
		// Token: 0x0400088B RID: 2187
		RGBA_ASTC10X10_SRGB,
		// Token: 0x0400088C RID: 2188
		RGBA_ASTC10X10_UNorm,
		// Token: 0x0400088D RID: 2189
		RGBA_ASTC12X12_SRGB,
		// Token: 0x0400088E RID: 2190
		RGBA_ASTC12X12_UNorm,
		// Token: 0x0400088F RID: 2191
		YUV2,
		// Token: 0x04000890 RID: 2192
		[Obsolete("Enum member GraphicsFormat.DepthAuto has been deprecated. Use GraphicsFormat.None as a color format to indicate depth only rendering and DefaultFormat to get the default depth buffer format.", false)]
		DepthAuto,
		// Token: 0x04000891 RID: 2193
		[Obsolete("Enum member GraphicsFormat.ShadowAuto has been deprecated. Use GraphicsFormat.None as a color format to indicate depth only rendering and DefaultFormat to get the default shadow buffer format.", false)]
		ShadowAuto,
		// Token: 0x04000892 RID: 2194
		[Obsolete("Enum member GraphicsFormat.VideoAuto has been deprecated. Use DefaultFormat instead.", false)]
		VideoAuto,
		// Token: 0x04000893 RID: 2195
		RGBA_ASTC4X4_UFloat,
		// Token: 0x04000894 RID: 2196
		RGBA_ASTC5X5_UFloat,
		// Token: 0x04000895 RID: 2197
		RGBA_ASTC6X6_UFloat,
		// Token: 0x04000896 RID: 2198
		RGBA_ASTC8X8_UFloat,
		// Token: 0x04000897 RID: 2199
		RGBA_ASTC10X10_UFloat,
		// Token: 0x04000898 RID: 2200
		RGBA_ASTC12X12_UFloat,
		// Token: 0x04000899 RID: 2201
		D16_UNorm_S8_UInt
	}
}
