// ========================================
// Project Name : WodiLib.Test
// File Name    : ErrorMessageTest.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Text.RegularExpressions;
using NUnit.Framework;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Sys
{
    /// <summary>
    ///     <see cref="ErrorMessage"/> テスト。
    /// </summary>
    /// <remarks>
    ///     各エラーチェックテストはメッセージ文面を <see cref="ErrorMessage"/> のメソッド経由で検証する方針のため、
    ///     文面そのものの雛形（整形結果）が正しいことを保証する唯一の場所として本テストを置く。
    ///     本テストが文面の契約であり、ここが緑であることを前提に各呼び出し側テストはテンプレート同一性のみを確認する。
    /// </remarks>
    [TestFixture]
    public class ErrorMessageTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region NotNull

        [Test]
        public static void NotNullTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotNull("X"),
                resultValueVerifier: ValueVerifier.AreEquals("Xにnullを設定できません。")
            );
        }

        #endregion

        #region NotNullInList

        [Test]
        public static void NotNullInListTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotNullInList("X"),
                resultValueVerifier: ValueVerifier.AreEquals("X中にnull項目が含まれているため、処理できません。")
            );
        }

        #endregion

        #region NotEmpty

        [Test]
        public static void NotEmptyTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotEmpty("X"),
                resultValueVerifier: ValueVerifier.AreEquals("XにEmptyを設定できません。")
            );
        }

        #endregion

        #region Deny

        [Test]
        public static void DenyTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.Deny("X", new IntOrStr(5)),
                resultValueVerifier: ValueVerifier.AreEquals("Xに5を設定できません。")
            );
        }

        #endregion

        #region NotEqual

        [Test]
        public static void NotEqualTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotEqual("A", "B"),
                resultValueVerifier: ValueVerifier.AreEquals("AとBが異なるため、処理できません。")
            );
        }

        #endregion

        #region NotMatch

        [Test]
        public static void NotMatchTest_Single()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotMatch("X", new IntOrStr(5)),
                resultValueVerifier: ValueVerifier.AreEquals("Xは 5 と一致する必要があります。")
            );
        }

        [Test]
        public static void NotMatchTest_Multiple()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotMatch("X", new[] { new IntOrStr(1), new IntOrStr(2) }),
                resultValueVerifier: ValueVerifier.AreEquals("Xは [1, 2] のいずれかと一致する必要があります。")
            );
        }

        #endregion

        #region GreaterOrEqual

        [Test]
        public static void GreaterOrEqualTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.GreaterOrEqual("X", new IntOrStr(0), 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xは0以上である必要があります。(設定値：5)")
            );
        }

        #endregion

        #region LessOrEqual

        [Test]
        public static void LessOrEqualTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.LessOrEqual("X", new IntOrStr(0), 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xは0以下である必要があります。(設定値：5)")
            );
        }

        #endregion

        #region OutOfRange

        [Test]
        public static void OutOfRangeTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.OutOfRange("X", new IntOrStr(0), new IntOrStr(10), 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xは0～10のみ設定できます。(設定値：5)")
            );
        }

        #endregion

        #region InappropriateEnumSearchValue

        [Test]
        public static void InappropriateEnumSearchValueTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.InappropriateEnumSearchValue("E", "コード"),
                resultValueVerifier: ValueVerifier.AreEquals("E として不適切なコードです。")
            );
        }

        #endregion

        #region ListRange

        [Test]
        public static void ListRangeTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.ListRange("index", "count"),
                resultValueVerifier: ValueVerifier.AreEquals("indexおよびcountが有効な範囲を示していません。")
            );
        }

        #endregion

        #region LengthRange

        [Test]
        public static void LengthRangeTest_Single()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.LengthRange("X", new IntOrStr(3), 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xのサイズは3にする必要があります。(サイズ：5)")
            );
        }

        [Test]
        public static void LengthRangeTest_Range()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.LengthRange("X", new IntOrStr(1), new IntOrStr(3), 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xのサイズは1～3にする必要があります。(サイズ：5)")
            );
        }

        #endregion

        #region UnderListLength

        [Test]
        public static void UnderListLengthTest_DefaultTarget()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.UnderListLength(3),
                resultValueVerifier: ValueVerifier.AreEquals("要素数が3を下回るため、処理できません。")
            );
        }

        [Test]
        public static void UnderListLengthTest_SpecifiedTarget()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.UnderListLength(3, "行数"),
                resultValueVerifier: ValueVerifier.AreEquals("行数が3を下回るため、処理できません。")
            );
        }

        [Test]
        public static void UnderListLengthTest_ItemName()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.UnderListLength("X", 3),
                resultValueVerifier: ValueVerifier.AreEquals("Xの要素数が3を下回るため、処理できません。")
            );
        }

        #endregion

        #region OverListLength

        [Test]
        public static void OverListLengthTest_DefaultTarget()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.OverListLength(3),
                resultValueVerifier: ValueVerifier.AreEquals("要素数が3を上回るため、処理できません。")
            );
        }

        [Test]
        public static void OverListLengthTest_SpecifiedTarget()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.OverListLength(3, "行数"),
                resultValueVerifier: ValueVerifier.AreEquals("行数が3を上回るため、処理できません。")
            );
        }

        #endregion

        #region TwoDimListInnerItemLength

        [Test]
        public static void TwoDimListInnerItemLengthTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.TwoDimListInnerItemLength(2),
                resultValueVerifier: ValueVerifier.AreEquals("2行目の要素数が基準要素数と異なります。")
            );
        }

        #endregion

        #region Unsuitable

        [Test]
        public static void UnsuitableTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.Unsuitable("X", 5),
                resultValueVerifier: ValueVerifier.AreEquals("Xが不適切です。{ 5 }")
            );
        }

        #endregion

        #region StringNotMatchRegex

        [Test]
        public static void StringNotMatchRegexTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.StringNotMatchRegex("abc", new Regex("a.c")),
                resultValueVerifier: ValueVerifier.AreEquals("\"abc\"は正規表現\"a.c\"に一致しません。")
            );
        }

        #endregion

        #region NotNewLine

        [Test]
        public static void NotNewLineTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotNewLine("X", "値"),
                resultValueVerifier: ValueVerifier.AreEquals("Xに改行を含むことはできません。（設定値：値）")
            );
        }

        #endregion

        #region InvalidAnyCast

        [Test]
        public static void InvalidAnyCastTest_Single()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.InvalidAnyCast("X", "TypeA"),
                resultValueVerifier: ValueVerifier.AreEquals("XはTypeAにキャスト可能である必要があります。")
            );
        }

        [Test]
        public static void InvalidAnyCastTest_Multiple()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.InvalidAnyCast("X", "A", "B"),
                resultValueVerifier: ValueVerifier.AreEquals("XはA, Bのいずれかにキャスト可能である必要があります。")
            );
        }

        #endregion

        #region InvalidCastFromNull

        [Test]
        public static void InvalidCastFromNullTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.InvalidCastFromNull("X", "T"),
                resultValueVerifier: ValueVerifier.AreEquals("XはnullのためTにキャストできません。")
            );
        }

        #endregion

        #region NotAccess

        [Test]
        public static void NotAccessTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotAccess("理由により"),
                resultValueVerifier: ValueVerifier.AreEquals("理由によりアクセスできません。")
            );
        }

        #endregion

        #region NotCast

        [Test]
        public static void NotCastTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotCast("理由により"),
                resultValueVerifier: ValueVerifier.AreEquals("理由により変換できません。")
            );
        }

        #endregion

        #region NotExecute

        [Test]
        public static void NotExecuteTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotExecute("理由により"),
                resultValueVerifier: ValueVerifier.AreEquals("理由により処理できません。")
            );
        }

        #endregion

        #region NotFound

        [Test]
        public static void NotFoundTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.NotFound("X"),
                resultValueVerifier: ValueVerifier.AreEquals("Xが見つかりません。")
            );
        }

        #endregion

        #region OverDataSize

        [Test]
        public static void OverDataSizeTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.OverDataSize(100),
                resultValueVerifier: ValueVerifier.AreEquals("100byte を超えるため、処理できません。")
            );
        }

        #endregion

        #region ReasonInsufficientSpaceCopyDest

        [Test]
        public static void ReasonInsufficientSpaceCopyDestTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ErrorMessage.ReasonInsufficientSpaceCopyDest(),
                resultValueVerifier: ValueVerifier.AreEquals("コピー先の領域が不足するため")
            );
        }

        #endregion
    }
}
