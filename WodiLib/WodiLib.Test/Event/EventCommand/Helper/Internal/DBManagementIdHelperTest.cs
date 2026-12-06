using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Helper
{
    [TestFixture]
    public class DBManagementIdHelperTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region NormalizeForConstruct

        private static readonly object[] NormalizeForConstructTestCaseSource =
        {
            // id, isUseStr, expected
            // 番号指定：数値のみ保持する（文字列は捨てる）
            new object[] { new IntOrStr(3), false, new IntOrStr(3) },
            new object[] { new IntOrStr(3, "名前"), false, new IntOrStr(3) },
            // 名前指定：文字列に加えて数値を保持する（数値がなければ 0）
            new object[] { new IntOrStr("名前"), true, new IntOrStr(0, "名前") },
            new object[] { new IntOrStr(3, "名前"), true, new IntOrStr(3, "名前") },
            new object[] { new IntOrStr(""), true, new IntOrStr(0, "") },
            new object[] { new IntOrStr(3, ""), true, new IntOrStr(3, "") },
        };

        /// <summary>
        ///     文字列指定フラグに従って正規化した ID が返却されること。
        /// </summary>
        [TestCaseSource(nameof(NormalizeForConstructTestCaseSource))]
        public static void NormalizeForConstructTest_Success(IntOrStr id, bool isUseStr, IntOrStr expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBManagementIdHelper.NormalizeForConstruct(id, isUseStr, "settings.TypeId"),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        private static readonly object[] NormalizeForConstructFailureTestCaseSource =
        {
            // id, isUseStr
            // 番号指定なのに数値を含まない
            new object[] { new IntOrStr("名前"), false },
            // 名前指定なのに文字列を含まない
            new object[] { new IntOrStr(3), true },
        };

        /// <summary>
        ///     ID が文字列指定フラグに合わない場合、ArgumentException が発生すること。
        /// </summary>
        [TestCaseSource(nameof(NormalizeForConstructFailureTestCaseSource))]
        public static void NormalizeForConstructTest_Failure_Unsuitable(IntOrStr id, bool isUseStr)
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => DBManagementIdHelper.NormalizeForConstruct(id, isUseStr, "settings.TypeId"),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.Unsuitable("settings.TypeId", id)
                )
            );
        }

        #endregion

        #region Merge

        private static readonly object[] MergeTestCaseSource =
        {
            // current, value, isUseStr, expected
            // 番号指定：数値のみ保持する（文字列は捨てる）
            new object[] { new IntOrStr(3), new IntOrStr(5), false, new IntOrStr(5) },
            new object[] { new IntOrStr(3), new IntOrStr(5, "名前"), false, new IntOrStr(5) },
            // 名前指定：設定されなかった側は現在の値を維持する
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(5), true, new IntOrStr(5, "名前") },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr("別名"), true, new IntOrStr(3, "別名") },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(5, "別名"), true, new IntOrStr(5, "別名") },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(""), true, new IntOrStr(3, "") },
        };

        /// <summary>
        ///     現在の ID に設定値を反映した値が返却されること。
        /// </summary>
        [TestCaseSource(nameof(MergeTestCaseSource))]
        public static void MergeTest_Success(IntOrStr current, IntOrStr value, bool isUseStr, IntOrStr expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBManagementIdHelper.Merge(current, value, isUseStr, "TypeId"),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     番号指定のとき数値を含まない値を設定しようとした場合、PropertyException が発生すること。
        /// </summary>
        [Test]
        public static void MergeTest_Failure_NumberSpecifiedWithoutNumber()
        {
            var value = new IntOrStr("名前");
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => DBManagementIdHelper.Merge(new IntOrStr(3), value, false, "TypeId"),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyException),
                    ErrorMessage.Unsuitable("TypeId", value)
                )
            );
        }

        #endregion

        #region ChangeUseStr

        private static readonly object[] ChangeUseStrTestCaseSource =
        {
            // id, isUseStr, expected
            // 名前指定から番号指定に変更した場合は文字列（名前）を捨てる
            new object[] { new IntOrStr(3, "名前"), false, new IntOrStr(3) },
            new object[] { new IntOrStr(3, ""), false, new IntOrStr(3) },
            // 番号指定から名前指定に変更した場合は、数値を維持して名前を空文字にする
            new object[] { new IntOrStr(3), true, new IntOrStr(3, "") },
            // すでに名前を持つ場合は変更しない
            new object[] { new IntOrStr(3, "名前"), true, new IntOrStr(3, "名前") },
        };

        /// <summary>
        ///     文字列指定フラグを変更した後の ID が返却されること。
        /// </summary>
        [TestCaseSource(nameof(ChangeUseStrTestCaseSource))]
        public static void ChangeUseStrTest_Success(IntOrStr id, bool isUseStr, IntOrStr expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBManagementIdHelper.ChangeUseStr(id, isUseStr),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region ItemEquals

        private static readonly object[] ItemEqualsTestCaseSource =
        {
            // id, otherId, isUseStr, expected
            // 番号指定：数値のみ比較する
            new object[] { new IntOrStr(3), new IntOrStr(3), false, true },
            new object[] { new IntOrStr(3), new IntOrStr(3, "名前"), false, true },
            new object[] { new IntOrStr(3), new IntOrStr(4), false, false },
            new object[] { new IntOrStr("名前"), new IntOrStr("名前"), false, false },
            // 名前指定：数値（ない場合は 0）と文字列を比較する
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(3, "名前"), true, true },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(4, "名前"), true, false },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(3, "別名"), true, false },
            new object[] { new IntOrStr("名前"), new IntOrStr(0, "名前"), true, true },
            new object[] { new IntOrStr(3, "名前"), new IntOrStr(3), true, false },
            // null
            new object?[] { new IntOrStr(3), null, false, false },
            new object?[] { null, new IntOrStr(3), true, false },
        };

        /// <summary>
        ///     文字列指定フラグに従って比較した結果が返却されること。
        /// </summary>
        [TestCaseSource(nameof(ItemEqualsTestCaseSource))]
        public static void ItemEqualsTest(IntOrStr? id, IntOrStr? otherId, bool isUseStr, bool expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBManagementIdHelper.ItemEquals(id, otherId, isUseStr),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );

            // 引数の順序によらず同じ結果であること
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBManagementIdHelper.ItemEquals(otherId, id, isUseStr),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion
    }
}
