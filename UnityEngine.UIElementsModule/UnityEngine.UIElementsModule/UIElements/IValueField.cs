using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000118 RID: 280
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public interface IValueField<T>
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060007E0 RID: 2016
		// (set) Token: 0x060007E1 RID: 2017
		T value { get; set; }

		// Token: 0x060007E2 RID: 2018
		void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, T startValue);

		// Token: 0x060007E3 RID: 2019
		void StartDragging();

		// Token: 0x060007E4 RID: 2020
		void StopDragging();
	}
}
