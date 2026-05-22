using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Specifies the operational state of a network interface.</summary>
	// Token: 0x02000567 RID: 1383
	public enum OperationalStatus
	{
		/// <summary>The network interface is up; it can transmit data packets.</summary>
		// Token: 0x040017E7 RID: 6119
		Up = 1,
		/// <summary>The network interface is unable to transmit data packets.</summary>
		// Token: 0x040017E8 RID: 6120
		Down,
		/// <summary>The network interface is running tests.</summary>
		// Token: 0x040017E9 RID: 6121
		Testing,
		/// <summary>The network interface status is not known.</summary>
		// Token: 0x040017EA RID: 6122
		Unknown,
		/// <summary>The network interface is not in a condition to transmit data packets; it is waiting for an external event.</summary>
		// Token: 0x040017EB RID: 6123
		Dormant,
		/// <summary>The network interface is unable to transmit data packets because of a missing component, typically a hardware component.</summary>
		// Token: 0x040017EC RID: 6124
		NotPresent,
		/// <summary>The network interface is unable to transmit data packets because it runs on top of one or more other interfaces, and at least one of these "lower layer" interfaces is down.</summary>
		// Token: 0x040017ED RID: 6125
		LowerLayerDown
	}
}
