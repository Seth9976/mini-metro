using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the known, but unreferenced, object found in an encoded SOAP XML stream during deserialization.</summary>
	// Token: 0x02000198 RID: 408
	public class UnreferencedObjectEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.UnreferencedObjectEventArgs" /> class.</summary>
		/// <param name="o">The unreferenced object. </param>
		/// <param name="id">A unique string used to identify the unreferenced object. </param>
		// Token: 0x0600161E RID: 5662 RVA: 0x00080DD8 File Offset: 0x0007EFD8
		public UnreferencedObjectEventArgs(object o, string id)
		{
			this.o = o;
			this.id = id;
		}

		/// <summary>Gets the deserialized, but unreferenced, object.</summary>
		/// <returns>The deserialized, but unreferenced, object.</returns>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x00080DEE File Offset: 0x0007EFEE
		public object UnreferencedObject
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the ID of the object.</summary>
		/// <returns>The ID of the object.</returns>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x00080DF6 File Offset: 0x0007EFF6
		public string UnreferencedId
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04000859 RID: 2137
		private object o;

		// Token: 0x0400085A RID: 2138
		private string id;
	}
}
