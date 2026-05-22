using System;

namespace System.Configuration
{
	/// <summary>Specifies a name for application settings property group. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000157 RID: 343
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SettingsGroupNameAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingsGroupNameAttribute" /> class.</summary>
		/// <param name="groupName">A <see cref="T:System.String" /> containing the name of the application settings property group.</param>
		// Token: 0x060006EA RID: 1770 RVA: 0x0002124A File Offset: 0x0001F44A
		public SettingsGroupNameAttribute(string groupName)
		{
			this.group_name = groupName;
		}

		/// <summary>Gets the name of the application settings property group.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the application settings property group.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00021259 File Offset: 0x0001F459
		public string GroupName
		{
			get
			{
				return this.group_name;
			}
		}

		// Token: 0x040005A5 RID: 1445
		private string group_name;
	}
}
