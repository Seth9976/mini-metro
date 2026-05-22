using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Diagnostics
{
	/// <summary>Provides information about a <see cref="T:System.Diagnostics.StackFrame" />, which represents a function call on the call stack for the current thread.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020006DF RID: 1759
	[ComVisible(true)]
	[MonoTODO("Serialized objects are not compatible with MS.NET")]
	[Serializable]
	[StructLayout(0)]
	public class StackFrame
	{
		// Token: 0x060038BD RID: 14525
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column);

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackFrame" /> class.</summary>
		// Token: 0x060038BE RID: 14526 RVA: 0x000DC6C4 File Offset: 0x000DA8C4
		public StackFrame()
		{
			bool flag = StackFrame.get_frame_info(2, false, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackFrame" /> class that corresponds to a frame above the current stack frame, optionally capturing source information.</summary>
		/// <param name="skipFrames">The number of frames up the stack to skip. </param>
		/// <param name="fNeedFileInfo">true to capture the file name, line number, and column number of the stack frame; otherwise, false. </param>
		// Token: 0x060038BF RID: 14527 RVA: 0x000DC714 File Offset: 0x000DA914
		[MethodImpl(MethodImplOptions.NoInlining)]
		public StackFrame(int skipFrames, bool fNeedFileInfo)
		{
			bool flag = StackFrame.get_frame_info(skipFrames + 2, fNeedFileInfo, out this.methodBase, out this.ilOffset, out this.nativeOffset, out this.fileName, out this.lineNumber, out this.columnNumber);
		}

		/// <summary>Gets the line number in the file that contains the code that is executing. This information is typically extracted from the debugging symbols for the executable.</summary>
		/// <returns>The file line number, or 0 (zero) if the file line number cannot be determined.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060038C0 RID: 14528 RVA: 0x000DC763 File Offset: 0x000DA963
		public virtual int GetFileLineNumber()
		{
			return this.lineNumber;
		}

		/// <summary>Gets the column number in the file that contains the code that is executing. This information is typically extracted from the debugging symbols for the executable.</summary>
		/// <returns>The file column number, or 0 (zero) if the file column number cannot be determined.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060038C1 RID: 14529 RVA: 0x000DC76B File Offset: 0x000DA96B
		public virtual int GetFileColumnNumber()
		{
			return this.columnNumber;
		}

		/// <summary>Gets the file name that contains the code that is executing. This information is typically extracted from the debugging symbols for the executable.</summary>
		/// <returns>The file name, or null if the file name cannot be determined.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x060038C2 RID: 14530 RVA: 0x000DC773 File Offset: 0x000DA973
		public virtual string GetFileName()
		{
			return this.fileName;
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000DC77C File Offset: 0x000DA97C
		internal string GetSecureFileName()
		{
			string text = "<filename unknown>";
			if (this.fileName == null)
			{
				return text;
			}
			try
			{
				text = this.GetFileName();
			}
			catch (SecurityException)
			{
			}
			return text;
		}

		/// <summary>Gets the offset from the start of the Microsoft intermediate language (MSIL) code for the method that is executing. This offset might be an approximation depending on whether or not the just-in-time (JIT) compiler is generating debugging code. The generation of this debugging information is controlled by the <see cref="T:System.Diagnostics.DebuggableAttribute" />.</summary>
		/// <returns>The offset from the start of the MSIL code for the method that is executing.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060038C4 RID: 14532 RVA: 0x000DC7B8 File Offset: 0x000DA9B8
		public virtual int GetILOffset()
		{
			return this.ilOffset;
		}

		/// <summary>Gets the method in which the frame is executing.</summary>
		/// <returns>The method in which the frame is executing.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060038C5 RID: 14533 RVA: 0x000DC7C0 File Offset: 0x000DA9C0
		public virtual MethodBase GetMethod()
		{
			return this.methodBase;
		}

		/// <summary>Gets the offset from the start of the native just-in-time (JIT)-compiled code for the method that is being executed. The generation of this debugging information is controlled by the <see cref="T:System.Diagnostics.DebuggableAttribute" /> class.</summary>
		/// <returns>The offset from the start of the JIT-compiled code for the method that is being executed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060038C6 RID: 14534 RVA: 0x000DC7C8 File Offset: 0x000DA9C8
		public virtual int GetNativeOffset()
		{
			return this.nativeOffset;
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000DC7D0 File Offset: 0x000DA9D0
		internal long GetMethodAddress()
		{
			return this.methodAddress;
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000DC7D8 File Offset: 0x000DA9D8
		internal uint GetMethodIndex()
		{
			return this.methodIndex;
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x000DC7E0 File Offset: 0x000DA9E0
		internal string GetInternalMethodName()
		{
			return this.internalMethodName;
		}

		/// <summary>Builds a readable representation of the stack trace.</summary>
		/// <returns>A readable representation of the stack trace.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x060038CA RID: 14538 RVA: 0x000DC7E8 File Offset: 0x000DA9E8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.methodBase == null)
			{
				stringBuilder.Append(Locale.GetText("<unknown method>"));
			}
			else
			{
				stringBuilder.Append(this.methodBase.Name);
			}
			stringBuilder.Append(Locale.GetText(" at "));
			if (this.ilOffset == -1)
			{
				stringBuilder.Append(Locale.GetText("<unknown offset>"));
			}
			else
			{
				stringBuilder.Append(Locale.GetText("offset "));
				stringBuilder.Append(this.ilOffset);
			}
			stringBuilder.Append(Locale.GetText(" in file:line:column "));
			stringBuilder.Append(this.GetSecureFileName());
			stringBuilder.AppendFormat(":{0}:{1}", this.lineNumber, this.columnNumber);
			return stringBuilder.ToString();
		}

		/// <summary>Defines the value that is returned from the <see cref="M:System.Diagnostics.StackFrame.GetNativeOffset" /> or <see cref="M:System.Diagnostics.StackFrame.GetILOffset" /> method when the native or Microsoft intermediate language (MSIL) offset is unknown. This field is constant.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04001F23 RID: 7971
		public const int OFFSET_UNKNOWN = -1;

		// Token: 0x04001F24 RID: 7972
		private int ilOffset = -1;

		// Token: 0x04001F25 RID: 7973
		private int nativeOffset = -1;

		// Token: 0x04001F26 RID: 7974
		private long methodAddress;

		// Token: 0x04001F27 RID: 7975
		private uint methodIndex;

		// Token: 0x04001F28 RID: 7976
		private MethodBase methodBase;

		// Token: 0x04001F29 RID: 7977
		private string fileName;

		// Token: 0x04001F2A RID: 7978
		private int lineNumber;

		// Token: 0x04001F2B RID: 7979
		private int columnNumber;

		// Token: 0x04001F2C RID: 7980
		private string internalMethodName;
	}
}
