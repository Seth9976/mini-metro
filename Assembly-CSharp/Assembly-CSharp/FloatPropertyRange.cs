using System;

// Token: 0x020000A5 RID: 165
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class FloatPropertyRange : global::System.Attribute
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00014F0F File Offset: 0x0001310F
	// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00014F17 File Offset: 0x00013117
	public float Min { get; protected set; }

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00014F20 File Offset: 0x00013120
	// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00014F28 File Offset: 0x00013128
	public float Max { get; protected set; }

	// Token: 0x060004D9 RID: 1241 RVA: 0x00014F31 File Offset: 0x00013131
	public FloatPropertyRange(float min, float max)
	{
		this.Min = min;
		this.Max = max;
	}
}
