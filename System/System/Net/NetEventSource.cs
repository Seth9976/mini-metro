using System;
using System.Collections;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003EA RID: 1002
	internal sealed class NetEventSource : EventSource
	{
		// Token: 0x060019AC RID: 6572 RVA: 0x000674C2 File Offset: 0x000656C2
		[NonEvent]
		public static void Enter(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Enter(NetEventSource.IdOf(thisOrContextObject), memberName, (formattableString != null) ? NetEventSource.Format(formattableString) : "");
			}
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000674EC File Offset: 0x000656EC
		[NonEvent]
		public static void Enter(object thisOrContextObject, object arg0, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Enter(NetEventSource.IdOf(thisOrContextObject), memberName, string.Format("({0})", NetEventSource.Format(arg0)));
			}
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00067516 File Offset: 0x00065716
		[NonEvent]
		public static void Enter(object thisOrContextObject, object arg0, object arg1, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Enter(NetEventSource.IdOf(thisOrContextObject), memberName, string.Format("({0}, {1})", NetEventSource.Format(arg0), NetEventSource.Format(arg1)));
			}
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00067546 File Offset: 0x00065746
		[NonEvent]
		public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Enter(NetEventSource.IdOf(thisOrContextObject), memberName, string.Format("({0}, {1}, {2})", NetEventSource.Format(arg0), NetEventSource.Format(arg1), NetEventSource.Format(arg2)));
			}
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x0006757D File Offset: 0x0006577D
		[Event(1, Level = EventLevel.Informational, Keywords = (EventKeywords)4L)]
		private void Enter(string thisOrContextObject, string memberName, string parameters)
		{
			base.WriteEvent(1, thisOrContextObject, memberName ?? "(?)", parameters);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00067592 File Offset: 0x00065792
		[NonEvent]
		public static void Exit(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Exit(NetEventSource.IdOf(thisOrContextObject), memberName, (formattableString != null) ? NetEventSource.Format(formattableString) : "");
			}
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x000675BC File Offset: 0x000657BC
		[NonEvent]
		public static void Exit(object thisOrContextObject, object arg0, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Exit(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(arg0).ToString());
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x000675E1 File Offset: 0x000657E1
		[NonEvent]
		public static void Exit(object thisOrContextObject, object arg0, object arg1, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Exit(NetEventSource.IdOf(thisOrContextObject), memberName, string.Format("{0}, {1}", NetEventSource.Format(arg0), NetEventSource.Format(arg1)));
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00067611 File Offset: 0x00065811
		[Event(2, Level = EventLevel.Informational, Keywords = (EventKeywords)4L)]
		private void Exit(string thisOrContextObject, string memberName, string result)
		{
			base.WriteEvent(2, thisOrContextObject, memberName ?? "(?)", result);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00067626 File Offset: 0x00065826
		[NonEvent]
		public static void Info(object thisOrContextObject, FormattableString formattableString = null, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Info(NetEventSource.IdOf(thisOrContextObject), memberName, (formattableString != null) ? NetEventSource.Format(formattableString) : "");
			}
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00067650 File Offset: 0x00065850
		[NonEvent]
		public static void Info(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Info(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(message).ToString());
			}
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x00067675 File Offset: 0x00065875
		[Event(4, Level = EventLevel.Informational, Keywords = (EventKeywords)1L)]
		private void Info(string thisOrContextObject, string memberName, string message)
		{
			base.WriteEvent(4, thisOrContextObject, memberName ?? "(?)", message);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0006768A File Offset: 0x0006588A
		[NonEvent]
		public static void Error(object thisOrContextObject, FormattableString formattableString, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.ErrorMessage(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(formattableString));
			}
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000676AA File Offset: 0x000658AA
		[NonEvent]
		public static void Error(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.ErrorMessage(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(message).ToString());
			}
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000676CF File Offset: 0x000658CF
		[Event(5, Level = EventLevel.Warning, Keywords = (EventKeywords)1L)]
		private void ErrorMessage(string thisOrContextObject, string memberName, string message)
		{
			base.WriteEvent(5, thisOrContextObject, memberName ?? "(?)", message);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000676E4 File Offset: 0x000658E4
		[NonEvent]
		public static void Fail(object thisOrContextObject, FormattableString formattableString, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.CriticalFailure(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(formattableString));
			}
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00067704 File Offset: 0x00065904
		[NonEvent]
		public static void Fail(object thisOrContextObject, object message, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.CriticalFailure(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.Format(message).ToString());
			}
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x00067729 File Offset: 0x00065929
		[Event(6, Level = EventLevel.Critical, Keywords = (EventKeywords)2L)]
		private void CriticalFailure(string thisOrContextObject, string memberName, string message)
		{
			base.WriteEvent(6, thisOrContextObject, memberName ?? "(?)", message);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x0006773E File Offset: 0x0006593E
		[NonEvent]
		public static void DumpBuffer(object thisOrContextObject, byte[] buffer, [CallerMemberName] string memberName = null)
		{
			NetEventSource.DumpBuffer(thisOrContextObject, buffer, 0, buffer.Length, memberName);
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x0006774C File Offset: 0x0006594C
		[NonEvent]
		public static void DumpBuffer(object thisOrContextObject, byte[] buffer, int offset, int count, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				if (offset < 0 || offset > buffer.Length - count)
				{
					NetEventSource.Fail(thisOrContextObject, FormattableStringFactory.Create("Invalid {0} Args. Length={1}, Offset={2}, Count={3}", new object[] { "DumpBuffer", buffer.Length, offset, count }), memberName);
					return;
				}
				count = Math.Min(count, 1024);
				byte[] array = buffer;
				if (offset != 0 || count != buffer.Length)
				{
					array = new byte[count];
					Buffer.BlockCopy(buffer, offset, array, 0, count);
				}
				NetEventSource.Log.DumpBuffer(NetEventSource.IdOf(thisOrContextObject), memberName, array);
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000677EC File Offset: 0x000659EC
		[NonEvent]
		public unsafe static void DumpBuffer(object thisOrContextObject, IntPtr bufferPtr, int count, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				byte[] array = new byte[Math.Min(count, 1024)];
				byte[] array2;
				byte* ptr;
				if ((array2 = array) == null || array2.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array2[0];
				}
				Buffer.MemoryCopy((void*)bufferPtr, (void*)ptr, (long)array.Length, (long)array.Length);
				array2 = null;
				NetEventSource.Log.DumpBuffer(NetEventSource.IdOf(thisOrContextObject), memberName, array);
			}
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x00067851 File Offset: 0x00065A51
		[Event(7, Level = EventLevel.Verbose, Keywords = (EventKeywords)2L)]
		private void DumpBuffer(string thisOrContextObject, string memberName, byte[] buffer)
		{
			this.WriteEvent(7, thisOrContextObject, memberName ?? "(?)", buffer);
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00067866 File Offset: 0x00065A66
		[NonEvent]
		public static void Associate(object first, object second, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Associate(NetEventSource.IdOf(first), memberName, NetEventSource.IdOf(first), NetEventSource.IdOf(second));
			}
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x0006788C File Offset: 0x00065A8C
		[NonEvent]
		public static void Associate(object thisOrContextObject, object first, object second, [CallerMemberName] string memberName = null)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Log.Associate(NetEventSource.IdOf(thisOrContextObject), memberName, NetEventSource.IdOf(first), NetEventSource.IdOf(second));
			}
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000678B2 File Offset: 0x00065AB2
		[Event(3, Level = EventLevel.Informational, Keywords = (EventKeywords)1L, Message = "[{2}]<-->[{3}]")]
		private void Associate(string thisOrContextObject, string memberName, string first, string second)
		{
			this.WriteEvent(3, thisOrContextObject, memberName ?? "(?)", first, second);
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x000678C9 File Offset: 0x00065AC9
		[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
		private static void DebugValidateArg(object arg)
		{
			bool isEnabled = NetEventSource.IsEnabled;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
		private static void DebugValidateArg(FormattableString arg)
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x000678D1 File Offset: 0x00065AD1
		public new static bool IsEnabled
		{
			get
			{
				return NetEventSource.Log.IsEnabled();
			}
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000678E0 File Offset: 0x00065AE0
		[NonEvent]
		public static string IdOf(object value)
		{
			if (value == null)
			{
				return "(null)";
			}
			return value.GetType().Name + "#" + NetEventSource.GetHashCode(value).ToString();
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x00067919 File Offset: 0x00065B19
		[NonEvent]
		public static int GetHashCode(object value)
		{
			if (value == null)
			{
				return 0;
			}
			return value.GetHashCode();
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x00067928 File Offset: 0x00065B28
		[NonEvent]
		public static object Format(object value)
		{
			if (value == null)
			{
				return "(null)";
			}
			string text = null;
			if (text != null)
			{
				return text;
			}
			Array array = value as Array;
			if (array != null)
			{
				return string.Format("{0}[{1}]", array.GetType().GetElementType(), ((Array)value).Length);
			}
			ICollection collection = value as ICollection;
			if (collection != null)
			{
				return string.Format("{0}({1})", collection.GetType().Name, collection.Count);
			}
			SafeHandle safeHandle = value as SafeHandle;
			if (safeHandle != null)
			{
				return string.Format("{0}:{1}(0x{2:X})", safeHandle.GetType().Name, safeHandle.GetHashCode(), safeHandle.DangerousGetHandle());
			}
			if (value is IntPtr)
			{
				return string.Format("0x{0:X}", value);
			}
			string text2 = value.ToString();
			if (text2 == null || text2 == value.GetType().FullName)
			{
				return NetEventSource.IdOf(value);
			}
			return value;
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x00067A14 File Offset: 0x00065C14
		[NonEvent]
		private static string Format(FormattableString s)
		{
			switch (s.ArgumentCount)
			{
			case 0:
				return s.Format;
			case 1:
				return string.Format(s.Format, NetEventSource.Format(s.GetArgument(0)));
			case 2:
				return string.Format(s.Format, NetEventSource.Format(s.GetArgument(0)), NetEventSource.Format(s.GetArgument(1)));
			case 3:
				return string.Format(s.Format, NetEventSource.Format(s.GetArgument(0)), NetEventSource.Format(s.GetArgument(1)), NetEventSource.Format(s.GetArgument(2)));
			default:
			{
				object[] arguments = s.GetArguments();
				object[] array = new object[arguments.Length];
				for (int i = 0; i < arguments.Length; i++)
				{
					array[i] = NetEventSource.Format(arguments[i]);
				}
				return string.Format(s.Format, array);
			}
			}
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x00067AE8 File Offset: 0x00065CE8
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				if (arg2 == null)
				{
					arg2 = "";
				}
				if (arg3 == null)
				{
					arg3 = "";
				}
				if (arg4 == null)
				{
					arg4 = "";
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					fixed (string text2 = arg2)
					{
						char* ptr2 = text2;
						if (ptr2 != null)
						{
							ptr2 += RuntimeHelpers.OffsetToStringData / 2;
						}
						fixed (string text3 = arg3)
						{
							char* ptr3 = text3;
							if (ptr3 != null)
							{
								ptr3 += RuntimeHelpers.OffsetToStringData / 2;
							}
							fixed (string text4 = arg4)
							{
								char* ptr4 = text4;
								if (ptr4 != null)
								{
									ptr4 += RuntimeHelpers.OffsetToStringData / 2;
								}
								EventSource.EventData* ptr5;
								checked
								{
									ptr5 = stackalloc EventSource.EventData[unchecked((UIntPtr)4) * (UIntPtr)sizeof(EventSource.EventData)];
								}
								*ptr5 = new EventSource.EventData
								{
									DataPointer = (IntPtr)((void*)ptr),
									Size = (arg1.Length + 1) * 2
								};
								ptr5[1] = new EventSource.EventData
								{
									DataPointer = (IntPtr)((void*)ptr2),
									Size = (arg2.Length + 1) * 2
								};
								ptr5[2] = new EventSource.EventData
								{
									DataPointer = (IntPtr)((void*)ptr3),
									Size = (arg3.Length + 1) * 2
								};
								ptr5[3] = new EventSource.EventData
								{
									DataPointer = (IntPtr)((void*)ptr4),
									Size = (arg4.Length + 1) * 2
								};
								base.WriteEventCore(eventId, 4, ptr5);
							}
						}
					}
				}
			}
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x00067C74 File Offset: 0x00065E74
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, string arg2, byte[] arg3)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				if (arg2 == null)
				{
					arg2 = "";
				}
				if (arg3 == null)
				{
					arg3 = Array.Empty<byte>();
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					fixed (string text2 = arg2)
					{
						char* ptr2 = text2;
						if (ptr2 != null)
						{
							ptr2 += RuntimeHelpers.OffsetToStringData / 2;
						}
						byte[] array;
						byte* ptr3;
						if ((array = arg3) == null || array.Length == 0)
						{
							ptr3 = null;
						}
						else
						{
							ptr3 = &array[0];
						}
						int num = arg3.Length;
						EventSource.EventData* ptr4;
						checked
						{
							ptr4 = stackalloc EventSource.EventData[unchecked((UIntPtr)4) * (UIntPtr)sizeof(EventSource.EventData)];
						}
						*ptr4 = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr),
							Size = (arg1.Length + 1) * 2
						};
						ptr4[1] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr2),
							Size = (arg2.Length + 1) * 2
						};
						ptr4[2] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)(&num)),
							Size = 4
						};
						ptr4[3] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr3),
							Size = num
						};
						base.WriteEventCore(eventId, 4, ptr4);
						array = null;
					}
				}
			}
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00067DD8 File Offset: 0x00065FD8
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, int arg2, int arg3, int arg4)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					EventSource.EventData* ptr2;
					checked
					{
						ptr2 = stackalloc EventSource.EventData[unchecked((UIntPtr)4) * (UIntPtr)sizeof(EventSource.EventData)];
					}
					*ptr2 = new EventSource.EventData
					{
						DataPointer = (IntPtr)((void*)ptr),
						Size = (arg1.Length + 1) * 2
					};
					ptr2[1] = new EventSource.EventData
					{
						DataPointer = (IntPtr)((void*)(&arg2)),
						Size = 4
					};
					ptr2[2] = new EventSource.EventData
					{
						DataPointer = (IntPtr)((void*)(&arg3)),
						Size = 4
					};
					ptr2[3] = new EventSource.EventData
					{
						DataPointer = (IntPtr)((void*)(&arg4)),
						Size = 4
					};
					base.WriteEventCore(eventId, 4, ptr2);
				}
			}
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00067EDC File Offset: 0x000660DC
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, int arg2, string arg3)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				if (arg3 == null)
				{
					arg3 = "";
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					fixed (string text2 = arg3)
					{
						char* ptr2 = text2;
						if (ptr2 != null)
						{
							ptr2 += RuntimeHelpers.OffsetToStringData / 2;
						}
						EventSource.EventData* ptr3;
						checked
						{
							ptr3 = stackalloc EventSource.EventData[unchecked((UIntPtr)3) * (UIntPtr)sizeof(EventSource.EventData)];
						}
						*ptr3 = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr),
							Size = (arg1.Length + 1) * 2
						};
						ptr3[1] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)(&arg2)),
							Size = 4
						};
						ptr3[2] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr2),
							Size = (arg3.Length + 1) * 2
						};
						base.WriteEventCore(eventId, 3, ptr3);
					}
				}
			}
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00067FE0 File Offset: 0x000661E0
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, string arg2, int arg3)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				if (arg2 == null)
				{
					arg2 = "";
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					fixed (string text2 = arg2)
					{
						char* ptr2 = text2;
						if (ptr2 != null)
						{
							ptr2 += RuntimeHelpers.OffsetToStringData / 2;
						}
						EventSource.EventData* ptr3;
						checked
						{
							ptr3 = stackalloc EventSource.EventData[unchecked((UIntPtr)3) * (UIntPtr)sizeof(EventSource.EventData)];
						}
						*ptr3 = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr),
							Size = (arg1.Length + 1) * 2
						};
						ptr3[1] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)ptr2),
							Size = (arg2.Length + 1) * 2
						};
						ptr3[2] = new EventSource.EventData
						{
							DataPointer = (IntPtr)((void*)(&arg3)),
							Size = 4
						};
						base.WriteEventCore(eventId, 3, ptr3);
					}
				}
			}
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x000680E0 File Offset: 0x000662E0
		[NonEvent]
		private unsafe void WriteEvent(int eventId, string arg1, string arg2, string arg3, int arg4)
		{
			if (base.IsEnabled())
			{
				if (arg1 == null)
				{
					arg1 = "";
				}
				if (arg2 == null)
				{
					arg2 = "";
				}
				if (arg3 == null)
				{
					arg3 = "";
				}
				fixed (string text = arg1)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					fixed (string text2 = arg2)
					{
						char* ptr2 = text2;
						if (ptr2 != null)
						{
							ptr2 += RuntimeHelpers.OffsetToStringData / 2;
						}
						fixed (string text3 = arg3)
						{
							char* ptr3 = text3;
							if (ptr3 != null)
							{
								ptr3 += RuntimeHelpers.OffsetToStringData / 2;
							}
							EventSource.EventData* ptr4;
							checked
							{
								ptr4 = stackalloc EventSource.EventData[unchecked((UIntPtr)4) * (UIntPtr)sizeof(EventSource.EventData)];
							}
							*ptr4 = new EventSource.EventData
							{
								DataPointer = (IntPtr)((void*)ptr),
								Size = (arg1.Length + 1) * 2
							};
							ptr4[1] = new EventSource.EventData
							{
								DataPointer = (IntPtr)((void*)ptr2),
								Size = (arg2.Length + 1) * 2
							};
							ptr4[2] = new EventSource.EventData
							{
								DataPointer = (IntPtr)((void*)ptr3),
								Size = (arg3.Length + 1) * 2
							};
							ptr4[3] = new EventSource.EventData
							{
								DataPointer = (IntPtr)((void*)(&arg4)),
								Size = 4
							};
							base.WriteEventCore(eventId, 4, ptr4);
						}
					}
				}
			}
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0006823E File Offset: 0x0006643E
		[Event(10, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void AcquireDefaultCredential(string packageName, global::Interop.SspiCli.CredentialUse intent)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(10, new object[] { packageName, intent });
			}
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00068263 File Offset: 0x00066463
		[NonEvent]
		public void AcquireCredentialsHandle(string packageName, global::Interop.SspiCli.CredentialUse intent, object authdata)
		{
			if (base.IsEnabled())
			{
				this.AcquireCredentialsHandle(packageName, intent, NetEventSource.IdOf(authdata));
			}
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0006827B File Offset: 0x0006647B
		[Event(11, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void AcquireCredentialsHandle(string packageName, global::Interop.SspiCli.CredentialUse intent, string authdata)
		{
			if (base.IsEnabled())
			{
				this.WriteEvent(11, packageName, (int)intent, authdata);
			}
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x00068290 File Offset: 0x00066490
		[NonEvent]
		public void InitializeSecurityContext(SafeFreeCredentials credential, SafeDeleteContext context, string targetName, global::Interop.SspiCli.ContextFlags inFlags)
		{
			if (base.IsEnabled())
			{
				this.InitializeSecurityContext(NetEventSource.IdOf(credential), NetEventSource.IdOf(context), targetName, inFlags);
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000682AF File Offset: 0x000664AF
		[Event(12, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		private void InitializeSecurityContext(string credential, string context, string targetName, global::Interop.SspiCli.ContextFlags inFlags)
		{
			this.WriteEvent(12, credential, context, targetName, (int)inFlags);
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000682BE File Offset: 0x000664BE
		[NonEvent]
		public void AcceptSecurityContext(SafeFreeCredentials credential, SafeDeleteContext context, global::Interop.SspiCli.ContextFlags inFlags)
		{
			if (base.IsEnabled())
			{
				this.AcceptSecurityContext(NetEventSource.IdOf(credential), NetEventSource.IdOf(context), inFlags);
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x000682DB File Offset: 0x000664DB
		[Event(15, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		private void AcceptSecurityContext(string credential, string context, global::Interop.SspiCli.ContextFlags inFlags)
		{
			this.WriteEvent(15, credential, context, (int)inFlags);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x000682E8 File Offset: 0x000664E8
		[Event(16, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void OperationReturnedSomething(string operation, global::Interop.SECURITY_STATUS errorCode)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(16, new object[] { operation, errorCode });
			}
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0006830D File Offset: 0x0006650D
		[Event(13, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void SecurityContextInputBuffer(string context, int inputBufferSize, int outputBufferSize, global::Interop.SECURITY_STATUS errorCode)
		{
			if (base.IsEnabled())
			{
				this.WriteEvent(13, context, inputBufferSize, outputBufferSize, (int)errorCode);
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00068324 File Offset: 0x00066524
		[Event(14, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void SecurityContextInputBuffers(string context, int inputBuffersSize, int outputBufferSize, global::Interop.SECURITY_STATUS errorCode)
		{
			if (base.IsEnabled())
			{
				this.WriteEvent(14, context, inputBuffersSize, outputBufferSize, (int)errorCode);
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0006833B File Offset: 0x0006653B
		[Event(8, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void EnumerateSecurityPackages(string securityPackage)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(8, securityPackage ?? "");
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00068356 File Offset: 0x00066556
		[Event(9, Keywords = (EventKeywords)1L, Level = EventLevel.Informational)]
		public void SspiPackageNotFound(string packageName)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(9, packageName ?? "");
			}
		}

		// Token: 0x04000EAE RID: 3758
		public static readonly NetEventSource Log = new NetEventSource();

		// Token: 0x04000EAF RID: 3759
		private const string MissingMember = "(?)";

		// Token: 0x04000EB0 RID: 3760
		private const string NullInstance = "(null)";

		// Token: 0x04000EB1 RID: 3761
		private const string StaticMethodObject = "(static)";

		// Token: 0x04000EB2 RID: 3762
		private const string NoParameters = "";

		// Token: 0x04000EB3 RID: 3763
		private const int MaxDumpSize = 1024;

		// Token: 0x04000EB4 RID: 3764
		private const int EnterEventId = 1;

		// Token: 0x04000EB5 RID: 3765
		private const int ExitEventId = 2;

		// Token: 0x04000EB6 RID: 3766
		private const int AssociateEventId = 3;

		// Token: 0x04000EB7 RID: 3767
		private const int InfoEventId = 4;

		// Token: 0x04000EB8 RID: 3768
		private const int ErrorEventId = 5;

		// Token: 0x04000EB9 RID: 3769
		private const int CriticalFailureEventId = 6;

		// Token: 0x04000EBA RID: 3770
		private const int DumpArrayEventId = 7;

		// Token: 0x04000EBB RID: 3771
		private const int EnumerateSecurityPackagesId = 8;

		// Token: 0x04000EBC RID: 3772
		private const int SspiPackageNotFoundId = 9;

		// Token: 0x04000EBD RID: 3773
		private const int AcquireDefaultCredentialId = 10;

		// Token: 0x04000EBE RID: 3774
		private const int AcquireCredentialsHandleId = 11;

		// Token: 0x04000EBF RID: 3775
		private const int InitializeSecurityContextId = 12;

		// Token: 0x04000EC0 RID: 3776
		private const int SecurityContextInputBufferId = 13;

		// Token: 0x04000EC1 RID: 3777
		private const int SecurityContextInputBuffersId = 14;

		// Token: 0x04000EC2 RID: 3778
		private const int AcceptSecuritContextId = 15;

		// Token: 0x04000EC3 RID: 3779
		private const int OperationReturnedSomethingId = 16;

		// Token: 0x04000EC4 RID: 3780
		private const int NextAvailableEventId = 17;

		// Token: 0x020003EB RID: 1003
		public class Keywords
		{
			// Token: 0x04000EC5 RID: 3781
			public const EventKeywords Default = (EventKeywords)1L;

			// Token: 0x04000EC6 RID: 3782
			public const EventKeywords Debug = (EventKeywords)2L;

			// Token: 0x04000EC7 RID: 3783
			public const EventKeywords EnterExit = (EventKeywords)4L;
		}
	}
}
