using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Unity;

namespace System.Diagnostics
{
	/// <summary>Encapsulates a single record in the event log. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020001CA RID: 458
	[DesignTimeVisible(false)]
	[ToolboxItem(false)]
	[Serializable]
	public sealed class EventLogEntry : Component, ISerializable
	{
		// Token: 0x06000AE3 RID: 2787 RVA: 0x0003566C File Offset: 0x0003386C
		internal EventLogEntry(string category, short categoryNumber, int index, int eventID, string source, string message, string userName, string machineName, EventLogEntryType entryType, DateTime timeGenerated, DateTime timeWritten, byte[] data, string[] replacementStrings, long instanceId)
		{
			this.category = category;
			this.categoryNumber = categoryNumber;
			this.data = data;
			this.entryType = entryType;
			this.eventID = eventID;
			this.index = index;
			this.machineName = machineName;
			this.message = message;
			this.replacementStrings = replacementStrings;
			this.source = source;
			this.timeGenerated = timeGenerated;
			this.timeWritten = timeWritten;
			this.userName = userName;
			this.instanceId = instanceId;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x000356EC File Offset: 0x000338EC
		[MonoTODO]
		private EventLogEntry(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data. </param>
		/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization. </param>
		// Token: 0x06000AE5 RID: 2789 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO("Needs serialization support")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal EventLogEntry()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040007F7 RID: 2039
		private string category;

		// Token: 0x040007F8 RID: 2040
		private short categoryNumber;

		// Token: 0x040007F9 RID: 2041
		private byte[] data;

		// Token: 0x040007FA RID: 2042
		private EventLogEntryType entryType;

		// Token: 0x040007FB RID: 2043
		private int eventID;

		// Token: 0x040007FC RID: 2044
		private int index;

		// Token: 0x040007FD RID: 2045
		private string machineName;

		// Token: 0x040007FE RID: 2046
		private string message;

		// Token: 0x040007FF RID: 2047
		private string[] replacementStrings;

		// Token: 0x04000800 RID: 2048
		private string source;

		// Token: 0x04000801 RID: 2049
		private DateTime timeGenerated;

		// Token: 0x04000802 RID: 2050
		private DateTime timeWritten;

		// Token: 0x04000803 RID: 2051
		private string userName;

		// Token: 0x04000804 RID: 2052
		private long instanceId;
	}
}
