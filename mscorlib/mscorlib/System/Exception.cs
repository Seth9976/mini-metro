using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>Represents errors that occur during application execution.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000191 RID: 401
	[ComVisible(true)]
	[Serializable]
	[StructLayout(0)]
	public class Exception : ISerializable
	{
		// Token: 0x06000EB1 RID: 3761 RVA: 0x0003EA1B File Offset: 0x0003CC1B
		private void Init()
		{
			this._message = null;
			this._stackTrace = null;
			this._dynamicMethods = null;
			this.HResult = -2146233088;
			this._safeSerializationManager = new SafeSerializationManager();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class.</summary>
		// Token: 0x06000EB2 RID: 3762 RVA: 0x0003EA48 File Offset: 0x0003CC48
		public Exception()
		{
			this.Init();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x06000EB3 RID: 3763 RVA: 0x0003EA56 File Offset: 0x0003CC56
		public Exception(string message)
		{
			this.Init();
			this._message = message;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. </param>
		// Token: 0x06000EB4 RID: 3764 RVA: 0x0003EA6B File Offset: 0x0003CC6B
		public Exception(string message, Exception innerException)
		{
			this.Init();
			this._message = message;
			this._innerException = innerException;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination. </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x0003EA88 File Offset: 0x0003CC88
		protected Exception(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this._className = info.GetString("ClassName");
			this._message = info.GetString("Message");
			this._data = (IDictionary)info.GetValueNoThrow("Data", typeof(IDictionary));
			this._innerException = (Exception)info.GetValue("InnerException", typeof(Exception));
			this._helpURL = info.GetString("HelpURL");
			this._stackTraceString = info.GetString("StackTraceString");
			this._remoteStackTraceString = info.GetString("RemoteStackTraceString");
			this._remoteStackIndex = info.GetInt32("RemoteStackIndex");
			this.HResult = info.GetInt32("HResult");
			this._source = info.GetString("Source");
			this._safeSerializationManager = info.GetValueNoThrow("SafeSerializationManager", typeof(SafeSerializationManager)) as SafeSerializationManager;
			if (this._className == null || this.HResult == 0)
			{
				throw new SerializationException(Environment.GetResourceString("Insufficient state to return the real object."));
			}
			if (context.State == StreamingContextStates.CrossAppDomain)
			{
				this._remoteStackTraceString += this._stackTraceString;
				this._stackTraceString = null;
			}
		}

		/// <summary>Gets a message that describes the current exception.</summary>
		/// <returns>The error message that explains the reason for the exception, or an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x0003EBDD File Offset: 0x0003CDDD
		public virtual string Message
		{
			get
			{
				if (this._message == null)
				{
					if (this._className == null)
					{
						this._className = this.GetClassName();
					}
					return Environment.GetResourceString("Exception of type '{0}' was thrown.", new object[] { this._className });
				}
				return this._message;
			}
		}

		/// <summary>Gets a collection of key/value pairs that provide additional user-defined information about the exception.</summary>
		/// <returns>An object that implements the <see cref="T:System.Collections.IDictionary" /> interface and contains a collection of user-defined key/value pairs. The default is an empty collection.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0003EC1B File Offset: 0x0003CE1B
		public virtual IDictionary Data
		{
			get
			{
				if (this._data == null)
				{
					this._data = new ListDictionaryInternal();
				}
				return this._data;
			}
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0003EC36 File Offset: 0x0003CE36
		private string GetClassName()
		{
			if (this._className == null)
			{
				this._className = this.GetType().ToString();
			}
			return this._className;
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> instance that caused the current exception.</summary>
		/// <returns>An instance of Exception that describes the error that caused the current exception. The InnerException property returns the same value as was passed into the constructor, or a null reference (Nothing in Visual Basic) if the inner exception value was not supplied to the constructor. This property is read-only.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0003EC57 File Offset: 0x0003CE57
		public Exception InnerException
		{
			get
			{
				return this._innerException;
			}
		}

		/// <summary>Gets a string representation of the immediate frames on the call stack.</summary>
		/// <returns>A string that describes the immediate frames of the call stack.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0003EC5F File Offset: 0x0003CE5F
		public virtual string StackTrace
		{
			get
			{
				return this.GetStackTrace(true);
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0003EC68 File Offset: 0x0003CE68
		private string GetStackTrace(bool needFileInfo)
		{
			string text = this._stackTraceString;
			string text2 = this._remoteStackTraceString;
			if (!needFileInfo)
			{
				text = this.StripFileInfo(text, false);
				text2 = this.StripFileInfo(text2, true);
			}
			if (text != null)
			{
				return text2 + text;
			}
			if (this._stackTrace == null)
			{
				return text2;
			}
			string stackTrace = Environment.GetStackTrace(this, needFileInfo);
			return text2 + stackTrace;
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0003ECBC File Offset: 0x0003CEBC
		internal void SetErrorCode(int hr)
		{
			this.HResult = hr;
		}

		/// <summary>Gets or sets a link to the help file associated with this exception.</summary>
		/// <returns>The Uniform Resource Name (URN) or Uniform Resource Locator (URL).</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0003ECC5 File Offset: 0x0003CEC5
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0003ECCD File Offset: 0x0003CECD
		public virtual string HelpLink
		{
			get
			{
				return this._helpURL;
			}
			set
			{
				this._helpURL = value;
			}
		}

		/// <summary>Gets or sets the name of the application or the object that causes the error.</summary>
		/// <returns>The name of the application or the object that causes the error.</returns>
		/// <exception cref="T:System.ArgumentException">The object must be a runtime <see cref="N:System.Reflection" /> object</exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x0003ED35 File Offset: 0x0003CF35
		public virtual string Source
		{
			get
			{
				if (this._source == null)
				{
					StackTrace stackTrace = new StackTrace(this, true);
					if (stackTrace.FrameCount > 0)
					{
						MethodBase method = stackTrace.GetFrame(0).GetMethod();
						if (method != null)
						{
							this._source = method.DeclaringType.Assembly.GetName().Name;
						}
					}
				}
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		/// <summary>Creates and returns a string representation of the current exception.</summary>
		/// <returns>A string representation of the current exception.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06000EC1 RID: 3777 RVA: 0x0003ED3E File Offset: 0x0003CF3E
		public override string ToString()
		{
			return this.ToString(true, true);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0003ED48 File Offset: 0x0003CF48
		private string ToString(bool needFileLineInfo, bool needMessage)
		{
			string text = (needMessage ? this.Message : null);
			string text2;
			if (text == null || text.Length <= 0)
			{
				text2 = this.GetClassName();
			}
			else
			{
				text2 = this.GetClassName() + ": " + text;
			}
			if (this._innerException != null)
			{
				text2 = string.Concat(new string[]
				{
					text2,
					" ---> ",
					this._innerException.ToString(needFileLineInfo, needMessage),
					Environment.NewLine,
					"   ",
					Environment.GetResourceString("--- End of inner exception stack trace ---")
				});
			}
			string stackTrace = this.GetStackTrace(needFileLineInfo);
			if (stackTrace != null)
			{
				text2 = text2 + Environment.NewLine + stackTrace;
			}
			return text2;
		}

		/// <summary>When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination. </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (Nothing in Visual Basic). </exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="*AllFiles*" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="SerializationFormatter" />
		/// </PermissionSet>
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003EDF0 File Offset: 0x0003CFF0
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			string text = this._stackTraceString;
			if (this._stackTrace != null && text == null)
			{
				text = Environment.GetStackTrace(this, true);
			}
			if (this._source == null)
			{
				this._source = this.Source;
			}
			info.AddValue("ClassName", this.GetClassName(), typeof(string));
			info.AddValue("Message", this._message, typeof(string));
			info.AddValue("Data", this._data, typeof(IDictionary));
			info.AddValue("InnerException", this._innerException, typeof(Exception));
			info.AddValue("HelpURL", this._helpURL, typeof(string));
			info.AddValue("StackTraceString", text, typeof(string));
			info.AddValue("RemoteStackTraceString", this._remoteStackTraceString, typeof(string));
			info.AddValue("RemoteStackIndex", this._remoteStackIndex, typeof(int));
			info.AddValue("ExceptionMethod", null);
			info.AddValue("HResult", this.HResult);
			info.AddValue("Source", this._source, typeof(string));
			if (this._safeSerializationManager != null && this._safeSerializationManager.IsActive)
			{
				info.AddValue("SafeSerializationManager", this._safeSerializationManager, typeof(SafeSerializationManager));
				this._safeSerializationManager.CompleteSerialization(this, info, context);
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0003EF87 File Offset: 0x0003D187
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
			this._stackTrace = null;
			if (this._safeSerializationManager == null)
			{
				this._safeSerializationManager = new SafeSerializationManager();
				return;
			}
			this._safeSerializationManager.CompleteDeserialization(this);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003EFB0 File Offset: 0x0003D1B0
		private string StripFileInfo(string stackTrace, bool isRemoteStackTrace)
		{
			return stackTrace;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003EFB3 File Offset: 0x0003D1B3
		internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo)
		{
			this.captured_traces = (StackTrace[])exceptionDispatchInfo.BinaryStackTraceArray;
			this._stackTrace = null;
			this._stackTraceString = null;
		}

		/// <summary>Gets or sets HRESULT, a coded numerical value that is assigned to a specific exception.</summary>
		/// <returns>The HRESULT value.</returns>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0003EFD4 File Offset: 0x0003D1D4
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x0003EFDC File Offset: 0x0003D1DC
		public int HResult
		{
			get
			{
				return this._HResult;
			}
			protected set
			{
				this._HResult = value;
			}
		}

		/// <summary>Gets the runtime type of the current instance.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the exact runtime type of the current instance.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000EC9 RID: 3785 RVA: 0x00032B50 File Offset: 0x00030D50
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0003EFE5 File Offset: 0x0003D1E5
		internal static string GetMessageFromNativeResources(Exception.ExceptionMessageKind kind)
		{
			switch (kind)
			{
			case Exception.ExceptionMessageKind.ThreadAbort:
				return "Thread was being aborted.";
			case Exception.ExceptionMessageKind.ThreadInterrupted:
				return "Thread was interrupted from a waiting state.";
			case Exception.ExceptionMessageKind.OutOfMemory:
				return "Insufficient memory to continue the execution of the program.";
			default:
				return "";
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x0003F014 File Offset: 0x0003D214
		internal void SetMessage(string s)
		{
			this._message = s;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0003F020 File Offset: 0x0003D220
		internal Exception FixRemotingException()
		{
			string text = string.Format((this._remoteStackIndex == 0) ? "{0}{0}Server stack trace: {0}{1}{0}{0}Exception rethrown at [{2}]: {0}" : "{1}{0}{0}Exception rethrown at [{2}]: {0}", Environment.NewLine, this.StackTrace, this._remoteStackIndex);
			this._remoteStackTraceString = text;
			this._remoteStackIndex++;
			this._stackTraceString = null;
			return this;
		}

		// Token: 0x04000610 RID: 1552
		[OptionalField]
		private static object s_EDILock = new object();

		// Token: 0x04000611 RID: 1553
		private string _className;

		// Token: 0x04000612 RID: 1554
		internal string _message;

		// Token: 0x04000613 RID: 1555
		private IDictionary _data;

		// Token: 0x04000614 RID: 1556
		private Exception _innerException;

		// Token: 0x04000615 RID: 1557
		private string _helpURL;

		// Token: 0x04000616 RID: 1558
		private object _stackTrace;

		// Token: 0x04000617 RID: 1559
		private string _stackTraceString;

		// Token: 0x04000618 RID: 1560
		private string _remoteStackTraceString;

		// Token: 0x04000619 RID: 1561
		private int _remoteStackIndex;

		// Token: 0x0400061A RID: 1562
		private object _dynamicMethods;

		// Token: 0x0400061B RID: 1563
		internal int _HResult;

		// Token: 0x0400061C RID: 1564
		private string _source;

		// Token: 0x0400061D RID: 1565
		[OptionalField(VersionAdded = 4)]
		private SafeSerializationManager _safeSerializationManager;

		// Token: 0x0400061E RID: 1566
		internal StackTrace[] captured_traces;

		// Token: 0x0400061F RID: 1567
		private IntPtr[] native_trace_ips;

		// Token: 0x04000620 RID: 1568
		private int caught_in_unmanaged;

		// Token: 0x04000621 RID: 1569
		private const int _COMPlusExceptionCode = -532462766;

		// Token: 0x02000192 RID: 402
		internal enum ExceptionMessageKind
		{
			// Token: 0x04000623 RID: 1571
			ThreadAbort = 1,
			// Token: 0x04000624 RID: 1572
			ThreadInterrupted,
			// Token: 0x04000625 RID: 1573
			OutOfMemory
		}
	}
}
