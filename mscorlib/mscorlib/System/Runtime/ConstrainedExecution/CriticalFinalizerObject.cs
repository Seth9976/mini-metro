using System;

namespace System.Runtime.ConstrainedExecution
{
	/// <summary>Ensures that all finalization code in derived classes is marked as critical.</summary>
	// Token: 0x02000574 RID: 1396
	public abstract class CriticalFinalizerObject
	{
		// Token: 0x06002B3B RID: 11067 RVA: 0x000AA104 File Offset: 0x000A8304
		~CriticalFinalizerObject()
		{
		}
	}
}
