using System;

// Token: 0x020000A7 RID: 167
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class ToggleGroupProperty : global::System.Attribute
{
	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060004DF RID: 1247 RVA: 0x00014F7F File Offset: 0x0001317F
	// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00014F87 File Offset: 0x00013187
	public int NbOfProperties { get; protected set; }

	// Token: 0x060004E1 RID: 1249 RVA: 0x00014F90 File Offset: 0x00013190
	public ToggleGroupProperty(int nbOfProperties)
	{
		this.NbOfProperties = nbOfProperties;
	}
}
