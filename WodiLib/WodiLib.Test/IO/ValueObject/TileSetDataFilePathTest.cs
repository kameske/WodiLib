using System;
using NUnit.Framework;
using WodiLib.IO;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.IO.ValueObject
{
    [TestFixture]
    public class TileSetDataFilePathTest : TestFixtureBase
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
        [TestCase("abc")]
        [TestCase("あいうえお")]
        public static void ConstructorStringTest_Success(string value)
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new TileSetDataFilePath(value),
                instanceVerifier: new ValueVerifier<TileSetDataFilePath>(instance =>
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
                factory: () => new TileSetDataFilePath(null!),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        /// <summary>
        ///     引数に改行が含まれる場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorStringTest_Failure_NewLine()
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new TileSetDataFilePath("Hello\r\nWorld!"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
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
                factory: () => new TileSetDataFilePath(""),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotEmpty("value")
                )
            );
        }

        /// <summary>
        ///     引数の文字列長が <see cref="TileSetDataFilePath.MinLength"/> 未満の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase("ab")]
        public static void ConstructorStringTest_Failure_TooShort(string value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new TileSetDataFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.LengthRange("value", TileSetDataFilePath.MinLength, TileSetDataFilePath.MaxLength, value.Length)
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
            var instance1 = new TileSetDataFilePath("abc");
            var instance2 = new TileSetDataFilePath("abc");
            var instance3 = new TileSetDataFilePath("abcd");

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
                instance: new TileSetDataFilePath(value),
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
        ///     string から TileSetDataFilePath に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastStringToTileSetDataFilePathTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => value,
                resultValueVerifier: ValueVerifier<TileSetDataFilePath>.AreEquals(value)
            );
        }

        /// <summary>
        ///     改行を含む文字 から TileSetDataFilePath に暗黙的型変換した場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void CastStringToTileSetDataFilePathTest_Failure_NewLine()
        {
            staticFunctionTestHelper.StaticFuncFailure<TileSetDataFilePath>(
                execFunc: () => (string)"Wolf\nRPG\nEditor.",
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #region To

        /// <summary>
        ///     TileSetDataFilePath から string に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastTileSetDataFilePathToStringTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => new TileSetDataFilePath(value),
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
        [TestCase("abc", "abd", false)]
        [TestCase("abc", null, false)]
        [TestCase(null, "abd", false)]
        public static void OperatorEqualTest(string? left, string? right, bool expected)
        {
            var leftValue = (TileSetDataFilePath?)left;
            var rightValue = (TileSetDataFilePath?)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue == rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     等価比較演算 != が意図した値を返すこと。
        /// </summary>
        [TestCase("abc", "abc", false)]
        [TestCase("abc", "abd", true)]
        [TestCase("abc", null, true)]
        [TestCase(null, "abd", true)]
        public static void OperatorNotEqualTest(string? left, string? right, bool expected)
        {
            var leftValue = (TileSetDataFilePath?)left;
            var rightValue = (TileSetDataFilePath?)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue != rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCase("abc", "abc", true)]
        [TestCase("abc", "abd", false)]
        [TestCase("abc", null, false)]
        public static void EqualsTest_TileSetDataFilePath(string left, string? right, bool expected)
        {
            var leftValue = (TileSetDataFilePath)left;
            var rightValue = (TileSetDataFilePath?)right;

            equalsTestHelper.Equals(
                leftValue,
                rightValue,
                expected
            );
        }

        private static readonly object?[][] EqualsObjectTestCaseSource =
        {
            // [left, right, expected]
            new object?[] { "abc", new TileSetDataFilePath("abc"), true },
            new object?[] { "abc", new TileSetDataFilePath("cba"), false },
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
            var leftValue = (TileSetDataFilePath)left;

            equalsTestHelper.Equals(
                leftValue,
                right,
                expected
            );
        }

        #endregion

        #endregion
    }
}
