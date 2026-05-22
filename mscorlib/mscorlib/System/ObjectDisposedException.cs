using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an operation is performed on a disposed object.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000122 RID: 290
	[Serializable]
	public class ObjectDisposedException : InvalidOperationException
	{
		// Token: 0x060009CF RID: 2511 RVA: 0x0002DE91 File Offset: 0x0002C091
		private ObjectDisposedException()
			: this(null, "Cannot access a disposed object.")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with a string containing the name of the disposed object.</summary>
		/// <param name="objectName">A string containing the name of the disposed object. </param>
		// Token: 0x060009D0 RID: 2512 RVA: 0x0002DE9F File Offset: 0x0002C09F
		public ObjectDisposedException(string objectName)
			: this(objectName, "Cannot access a disposed object.")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with the specified object name and message.</summary>
		/// <param name="objectName">The name of the disposed object. </param>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		// Token: 0x060009D1 RID: 2513 RVA: 0x0002DEAD File Offset: 0x0002C0AD
		public ObjectDisposedException(string objectName, string message)
			: base(message)
		{
			base.HResult = -2146232798;
			this._objectName = objectName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination. </param>
		// Token: 0x060009D2 RID: 2514 RVA: 0x0002DEC8 File Offset: 0x0002C0C8
		protected ObjectDisposedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._objectName = info.GetString("ObjectName");
		}

		/// <summary>Retrieves the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the parameter name and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="*AllFiles*" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0002DEE3 File Offset: 0x0002C0E3
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("ObjectName", this.ObjectName, typeof(string));
		}

		/// <summary>Gets the message that describes the error.</summary>
		/// <returns>A string that describes the error.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0002DF08 File Offset: 0x0002C108
		public override string Message
		{
			get
			{
				string objectName = this.ObjectName;
				if (objectName == null || objectName.Length == 0)
				{
					return base.Message;
				}
				string text = SR.Format("Object name: '{0}'.", objectName);
				return base.Message + Environment.NewLine + text;
			}
		}

		/// <summary>Gets the name of the disposed object.</summary>
		/// <returns>A string containing the name of the disposed object.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0002DF4B File Offset: 0x0002C14B
		public string ObjectName
		{
			get
			{
				if (this._objectName == null)
				{
					return string.Empty;
				}
				return this._objectName;
			}
		}

		// Token: 0x04000462 RID: 1122
		private string _objectName;
	}
}
