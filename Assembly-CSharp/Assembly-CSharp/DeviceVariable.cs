using System;

// Token: 0x02000180 RID: 384
public class DeviceVariable<T>
{
	// Token: 0x06001140 RID: 4416 RVA: 0x000631BA File Offset: 0x000613BA
	public DeviceVariable(params T[] list)
	{
		this.variables = list;
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x000631C9 File Offset: 0x000613C9
	public static implicit operator T(DeviceVariable<T> deviceVariable)
	{
		return deviceVariable.variables[Main.IsMobile ? 1 : 0];
	}

	// Token: 0x040009EE RID: 2542
	private T[] variables;
}
