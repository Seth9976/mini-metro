using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000257 RID: 599
	[UsedByNativeCode]
	public enum GraphicsDeviceType
	{
		// Token: 0x0400066F RID: 1647
		[Obsolete("OpenGL2 is no longer supported in Unity 5.5+")]
		OpenGL2,
		// Token: 0x04000670 RID: 1648
		[Obsolete("Direct3D 9 is no longer supported in Unity 2017.2+")]
		Direct3D9,
		// Token: 0x04000671 RID: 1649
		Direct3D11,
		// Token: 0x04000672 RID: 1650
		[Obsolete("PS3 is no longer supported in Unity 5.5+")]
		PlayStation3,
		// Token: 0x04000673 RID: 1651
		Null,
		// Token: 0x04000674 RID: 1652
		[Obsolete("Xbox360 is no longer supported in Unity 5.5+")]
		Xbox360 = 6,
		// Token: 0x04000675 RID: 1653
		OpenGLES2 = 8,
		// Token: 0x04000676 RID: 1654
		OpenGLES3 = 11,
		// Token: 0x04000677 RID: 1655
		[Obsolete("PVita is no longer supported as of Unity 2018")]
		PlayStationVita,
		// Token: 0x04000678 RID: 1656
		PlayStation4,
		// Token: 0x04000679 RID: 1657
		XboxOne,
		// Token: 0x0400067A RID: 1658
		[Obsolete("PlayStationMobile is no longer supported in Unity 5.3+")]
		PlayStationMobile,
		// Token: 0x0400067B RID: 1659
		Metal,
		// Token: 0x0400067C RID: 1660
		OpenGLCore,
		// Token: 0x0400067D RID: 1661
		Direct3D12,
		// Token: 0x0400067E RID: 1662
		[Obsolete("Nintendo 3DS support is unavailable since 2018.1")]
		N3DS,
		// Token: 0x0400067F RID: 1663
		Vulkan = 21,
		// Token: 0x04000680 RID: 1664
		Switch,
		// Token: 0x04000681 RID: 1665
		XboxOneD3D12,
		// Token: 0x04000682 RID: 1666
		GameCoreXboxOne,
		// Token: 0x04000683 RID: 1667
		[Obsolete("GameCoreScarlett is deprecated, please use GameCoreXboxSeries (UnityUpgradable) -> GameCoreXboxSeries", false)]
		GameCoreScarlett = -1,
		// Token: 0x04000684 RID: 1668
		GameCoreXboxSeries = 25,
		// Token: 0x04000685 RID: 1669
		PlayStation5,
		// Token: 0x04000686 RID: 1670
		PlayStation5NGGC
	}
}
