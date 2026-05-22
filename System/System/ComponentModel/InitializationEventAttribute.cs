using System;

namespace System.ComponentModel
{
	/// <summary>Specifies which event is raised on initialization. This class cannot be inherited.</summary>
	// Token: 0x02000295 RID: 661
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class InitializationEventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InitializationEventAttribute" /> class.</summary>
		/// <param name="eventName">The name of the initialization event.</param>
		// Token: 0x06000FC7 RID: 4039 RVA: 0x00043023 File Offset: 0x00041223
		public InitializationEventAttribute(string eventName)
		{
			this.EventName = eventName;
		}

		/// <summary>Gets the name of the initialization event.</summary>
		/// <returns>The name of the initialization event.</returns>
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00043032 File Offset: 0x00041232
		public string EventName { get; }
	}
}
