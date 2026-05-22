using System;

namespace UnityEngine.Assertions
{
	// Token: 0x020002AC RID: 684
	internal class AssertionMessageUtil
	{
		// Token: 0x060009F4 RID: 2548 RVA: 0x00017568 File Offset: 0x00015768
		public static string GetMessage(string failureMessage)
		{
			return UnityString.Format("{0} {1}", new object[] { "Assertion failure.", failureMessage });
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00017598 File Offset: 0x00015798
		public static string GetMessage(string failureMessage, string expected)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("{0}{1}{2} {3}", new object[]
			{
				failureMessage,
				Environment.NewLine,
				"Expected:",
				expected
			}));
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000175D8 File Offset: 0x000157D8
		public static string GetEqualityMessage(object actual, object expected, bool expectEqual)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("Values are {0}equal.", new object[] { expectEqual ? "not " : "" }), UnityString.Format("{0} {2} {1}", new object[]
			{
				actual,
				expected,
				expectEqual ? "==" : "!="
			}));
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0001763C File Offset: 0x0001583C
		public static string NullFailureMessage(object value, bool expectNull)
		{
			return AssertionMessageUtil.GetMessage(UnityString.Format("Value was {0}Null", new object[] { expectNull ? "not " : "" }), UnityString.Format("Value was {0}Null", new object[] { expectNull ? "" : "not " }));
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00017698 File Offset: 0x00015898
		public static string BooleanFailureMessage(bool expected)
		{
			return AssertionMessageUtil.GetMessage("Value was " + (!expected).ToString(), expected.ToString());
		}
	}
}
