using System;
using System.Runtime.Serialization;

namespace System.Globalization
{
	/// <summary>The exception thrown when a method is invoked which attempts to construct a culture that is not available on the machine.</summary>
	// Token: 0x02000686 RID: 1670
	[Serializable]
	public class CultureNotFoundException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class with its message string set to a system-supplied message.</summary>
		// Token: 0x0600350E RID: 13582 RVA: 0x000C86EA File Offset: 0x000C68EA
		public CultureNotFoundException()
			: base(CultureNotFoundException.DefaultMessage)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class with a specified error message and the name of the parameter that is the cause this exception.</summary>
		/// <param name="paramName">The name of the parameter that is the cause of the current exception.</param>
		/// <param name="message">The error message to display with this exception.</param>
		// Token: 0x0600350F RID: 13583 RVA: 0x000C86F7 File Offset: 0x000C68F7
		public CultureNotFoundException(string paramName, string message)
			: base(message, paramName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06003510 RID: 13584 RVA: 0x000C8704 File Offset: 0x000C6904
		protected CultureNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._invalidCultureId = (int?)info.GetValue("InvalidCultureId", typeof(int?));
			this._invalidCultureName = (string)info.GetValue("InvalidCultureName", typeof(string));
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the parameter name and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is null.</exception>
		// Token: 0x06003511 RID: 13585 RVA: 0x000C875C File Offset: 0x000C695C
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("InvalidCultureId", this._invalidCultureId, typeof(int?));
			info.AddValue("InvalidCultureName", this._invalidCultureName, typeof(string));
		}

		/// <summary>Gets the Culture ID that cannot be found.</summary>
		/// <returns>The invalid Culture ID.</returns>
		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x000C87AC File Offset: 0x000C69AC
		public virtual int? InvalidCultureId
		{
			get
			{
				return this._invalidCultureId;
			}
		}

		/// <summary>Gets the Culture Name that cannot be found.</summary>
		/// <returns>The invalid Culture Name.</returns>
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06003513 RID: 13587 RVA: 0x000C87B4 File Offset: 0x000C69B4
		public virtual string InvalidCultureName
		{
			get
			{
				return this._invalidCultureName;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x000C87BC File Offset: 0x000C69BC
		private static string DefaultMessage
		{
			get
			{
				return "Culture is not supported.";
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06003515 RID: 13589 RVA: 0x000C87C4 File Offset: 0x000C69C4
		private string FormatedInvalidCultureId
		{
			get
			{
				if (this.InvalidCultureId == null)
				{
					return this.InvalidCultureName;
				}
				return string.Format(CultureInfo.InvariantCulture, "{0} (0x{0:x4})", this.InvalidCultureId.Value);
			}
		}

		/// <summary>Gets the error message that explains the reason for the exception.</summary>
		/// <returns>A text string describing the details of the exception.</returns>
		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x000C880C File Offset: 0x000C6A0C
		public override string Message
		{
			get
			{
				string message = base.Message;
				if (this._invalidCultureId == null && this._invalidCultureName == null)
				{
					return message;
				}
				string text = SR.Format("{0} is an invalid culture identifier.", this.FormatedInvalidCultureId);
				if (message == null)
				{
					return text;
				}
				return message + Environment.NewLine + text;
			}
		}

		// Token: 0x04001C5E RID: 7262
		private string _invalidCultureName;

		// Token: 0x04001C5F RID: 7263
		private int? _invalidCultureId;
	}
}
