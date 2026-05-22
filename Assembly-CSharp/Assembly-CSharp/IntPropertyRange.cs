using System;

// Token: 0x020000A6 RID: 166
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class IntPropertyRange : global::System.Attribute
{
	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060004DA RID: 1242 RVA: 0x00014F47 File Offset: 0x00013147
	// (set) Token: 0x060004DB RID: 1243 RVA: 0x00014F4F File Offset: 0x0001314F
	public int Min { get; protected set; }

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060004DC RID: 1244 RVA: 0x00014F58 File Offset: 0x00013158
	// (set) Token: 0x060004DD RID: 1245 RVA: 0x00014F60 File Offset: 0x00013160
	public int Max { get; protected set; }

	// Token: 0x060004DE RID: 1246 RVA: 0x00014F69 File Offset: 0x00013169
	public IntPropertyRange(int min, int max)
	{
		this.Min = min;
		this.Max = max;
	}
}
