using System;
using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Cmn.ValueObject
{
    [TestFixture]
    public class CharaChipFilePathTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constructor

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        /// <remarks>
        ///     実行環境の OS に関係なく、Windows のファイルパスとして有効な値はすべて受け付けること。
        /// </remarks>
        [TestCase("abc")]
        [TestCase("あいうえお")]
        [TestCase(@"c:\＜Not＞Error\file")]
        [TestCase(
            @"d:\Too\Long\Long\PathName\123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234"
        )]
        [TestCase(@"c:\COM0.test")]
        [TestCase(@"C:\Upper\Drive.txt")]
        [TestCase(@"c:/slash/separated.txt")]
        [TestCase(@"c:\mixed/separator.txt")]
        [TestCase(@"c:drive\relative.txt")]
        [TestCase(@"\root\relative.txt")]
        [TestCase(@"/root/relative.txt")]
        [TestCase(@"\\server\share\file.txt")]
        [TestCase(@".\relative\path.txt")]
        [TestCase(@"..\relative\path.txt")]
        [TestCase("file.🐺")]
        public static void ConstructorStringTest_Success(string value)
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new CharaChipFilePath(value),
                instanceVerifier: new ValueVerifier<CharaChipFilePath>(instance =>
                    {
                        // インスタンスが意図したとおり作成されること
                        Assert.AreEqual(instance.RawValue, value);
                    }
                )
            );
        }

        /// <summary>
        ///     引数が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorStringTest_Failure_NullArgs()
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(null!),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull("value")
                )
            );
        }

        /// <summary>
        ///     引数に改行が含まれる場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorStringTest_Failure_NewLine()
        {
            const string value = "Hello\r\nWorld!";
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNewLine("value", value)
                )
            );
        }

        /// <summary>
        ///     引数が空文字の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorStringTest_Failure_Empty()
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(""),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotEmpty("value")
                )
            );
        }

        /// <summary>
        ///     引数の文字列長が <see cref="CharaChipFilePath.MinLength"/> 未満の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase("a")]
        [TestCase("ab")]
        public static void ConstructorStringTest_Failure_TooShort(string value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.LengthRange("value", CharaChipFilePath.MinLength, CharaChipFilePath.MaxLength, value.Length)
                )
            );
        }

        /// <summary>
        ///     引数の文字列長が <see cref="CharaChipFilePath.MaxLength"/> を超える場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorStringTest_Failure_OverMaxSize()
        {
            var value = new string('a', 32768);
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.LengthRange("value", CharaChipFilePath.MinLength, CharaChipFilePath.MaxLength, value.Length)
                )
            );
        }

        /// <summary>
        ///     引数がファイル名に使用できない文字や名前を含む場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(@"c:\Error<string>\file")]
        [TestCase(@"c:\Error|name.txt")]
        [TestCase(@"c:\Error""name.txt")]
        [TestCase(@".\Error*name")]
        [TestCase(@".\Error?name")]
        [TestCase(@"c:\CON.test")]
        [TestCase(@"c:\COM1.test")]
        [TestCase(@"c:/dir/CON")]
        [TestCase(@"c:\TrailingDot.\file")]
        [TestCase(@"c:\TrailingSpace \file")]
        public static void ConstructorStringTest_Failure_InvalidChar(string value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.Unsuitable("value", value)
                )
            );
        }

        /// <summary>
        ///     引数が先頭のドライブ以外にコロンを含む場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(@"c:\Error:Path\file")]
        [TestCase(@"dir\c:file")]
        [TestCase(@"c:\dir\d:\file")]
        [TestCase(@"ab:\file")]
        [TestCase(@"1:\file")]
        [TestCase(@":\file")]
        public static void ConstructorStringTest_Failure_InvalidColon(string value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaChipFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.Unsuitable("value", value)
                )
            );
        }

        #endregion

        #region Methods

        #region public

        #region GetHashCode

        [Test]
        public static void GetHashCodeTest()
        {
            var instance1 = new CharaChipFilePath("abc");
            var instance2 = new CharaChipFilePath("abc");
            var instance3 = new CharaChipFilePath("aac");

            // 同じ値は同じハッシュコードを返すこと
            Assert.AreEqual(instance1.GetHashCode(), instance2.GetHashCode());

            // 異なる値は異なるハッシュコードを返すこと
            Assert.AreNotEqual(instance1.GetHashCode(), instance3.GetHashCode());
        }

        #endregion

        #region ToString

        [Test]
        public static void ToStringTest_Success()
        {
            const string value = "String TestValue";
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CharaChipFilePath(value),
                execFunc: target => target.ToString(),
                resultValueVerifier: ValueVerifier.AreEquals(value)
            );
        }

        #endregion

        #endregion

        #endregion

        #region Cast

        #region From

        /// <summary>
        ///     string から CharaChipFilePath に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastStringToCharaChipFilePathTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => value,
                resultValueVerifier: ValueVerifier<CharaChipFilePath>.AreEquals(value)
            );
        }

        /// <summary>
        ///     改行を含む文字 から CharaChipFilePath に暗黙的型変換した場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void CastStringToCharaChipFilePathTest_Failure_NewLine()
        {
            staticFunctionTestHelper.StaticFuncFailure<CharaChipFilePath>(
                execFunc: () => (string)"Wolf\nRPG\nEditor.",
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNewLine("value", "Wolf\nRPG\nEditor.")
                )
            );
        }

        #endregion

        #region To

        /// <summary>
        ///     CharaChipFilePath から string に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastCharaChipFilePathToStringTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => new CharaChipFilePath(value),
                resultValueVerifier: ValueVerifier.AreEquals(value)
            );
        }

        #endregion

        #endregion

        #region Operation

        #region Equal / Equals(Method)

        /// <summary>
        ///     等価比較演算 == が意図した値を返すこと。
        /// </summary>
        [TestCase("abc", "abc", true)]
        [TestCase("abc", "cba", false)]
        [TestCase("abc", null, false)]
        [TestCase(null, "cba", false)]
        public static void OperatorEqualTest(string? left, string? right, bool expected)
        {
            var leftValue = (CharaChipFilePath?)left;
            var rightValue = (CharaChipFilePath?)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue == rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     等価比較演算 != が意図した値を返すこと。
        /// </summary>
        [TestCase("abc", "abc", false)]
        [TestCase("abc", "cba", true)]
        [TestCase("abc", null, true)]
        [TestCase(null, "cba", true)]
        public static void OperatorNotEqualTest(string? left, string? right, bool expected)
        {
            var leftValue = (CharaChipFilePath?)left;
            var rightValue = (CharaChipFilePath?)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue != rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCase("abc", "abc", true)]
        [TestCase("abc", "cba", false)]
        [TestCase("abc", null, false)]
        public static void EqualsTest_CharaChipFilePath(string left, string? right, bool expected)
        {
            var leftValue = (CharaChipFilePath)left;
            var rightValue = (CharaChipFilePath?)right;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: leftValue,
                execFunc: target => target.Equals(rightValue),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        private static readonly object?[][] EqualsObjectTestCaseSource =
        {
            // [left, right, expected]
            new object?[] { "abc", new CharaChipFilePath("abc"), true },
            new object?[] { "abc", new CharaChipFilePath("cba"), false },
            new object?[] { "abc", "abc", false },
            new object?[] { "abc", 10, false },
            new object?[] { "abc", null, false },
        };

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCaseSource(nameof(EqualsObjectTestCaseSource))]
        public static void EqualsTest_Object(string left, object? right, bool expected)
        {
            var leftValue = (CharaChipFilePath)left;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: leftValue,
                execFunc: target => target.Equals(right),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #endregion
    }
}
