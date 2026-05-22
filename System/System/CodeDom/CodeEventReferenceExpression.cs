using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an event.</summary>
	// Token: 0x0200023F RID: 575
	[Serializable]
	public class CodeEventReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> class.</summary>
		// Token: 0x06000DAE RID: 3502 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeEventReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> class using the specified target object and event name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the event. </param>
		/// <param name="eventName">The name of the event to reference. </param>
		// Token: 0x06000DAF RID: 3503 RVA: 0x0003F2F8 File Offset: 0x0003D4F8
		public CodeEventReferenceExpression(CodeExpression targetObject, string eventName)
		{
			this.TargetObject = targetObject;
			this._eventName = eventName;
		}

		/// <summary>Gets or sets the object that contains the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the event.</returns>
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0003F30E File Offset: 0x0003D50E
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x0003F316 File Offset: 0x0003D516
		public CodeExpression TargetObject { get; set; }

		/// <summary>Gets or sets the name of the event.</summary>
		/// <returns>The name of the event.</returns>
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0003F31F File Offset: 0x0003D51F
		public string EventName
		{
			get
			{
				return this._eventName ?? string.Empty;
			}
		}

		// Token: 0x040009C5 RID: 2501
		private string _eventName;
	}
}
