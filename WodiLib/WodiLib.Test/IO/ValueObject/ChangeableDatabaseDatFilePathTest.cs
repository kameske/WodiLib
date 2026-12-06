using System;
using NUnit.Framework;
using WodiLib.IO;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.IO.ValueObject
{
    [TestFixture]
    public class ChangeableDatabaseDatFilePathTest : TestFixtureBase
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
                factory: () => new ChangeableDatabaseDatFilePath(value),
                instanceVerifier: new ValueVerifier<ChangeableDatabaseDatFilePath>(instance =>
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
                factory: () => new ChangeableDatabaseDatFilePath(null!),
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
                factory: () => new ChangeableDatabaseDatFilePath("Hello\r\nWorld!"),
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
                factory: () => new ChangeableDatabaseDatFilePath(""),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotEmpty("value")
                )
            );
        }

        /// <summary>
        ///     引数の文字列長が <see cref="ChangeableDatabaseDatFilePath.MinLength"/> 未満の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase("ab")]
        public static void ConstructorStringTest_Failure_TooShort(string value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeableDatabaseDatFilePath(value),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.LengthRange("value", ChangeableDatabaseDatFilePath.MinLength, ChangeableDatabaseDatFilePath.MaxLength, value.Length)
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
            var instance1 = new ChangeableDatabaseDatFilePath("abc");
            var instance2 = new ChangeableDatabaseDatFilePath("abc");
            var instance3 = new ChangeableDatabaseDatFilePath("abcd");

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
                instance: new ChangeableDatabaseDatFilePath(value),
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
        ///     string から ChangeableDatabaseDatFilePath に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastStringToChangeableDatabaseDatFilePathTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => value,
                resultValueVerifier: ValueVerifier<ChangeableDatabaseDatFilePath>.AreEquals(value)
            );
        }

        /// <summary>
        ///     改行を含む文字 から ChangeableDatabaseDatFilePath に暗黙的型変換した場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void CastStringToChangeableDatabaseDatFilePathTest_Failure_NewLine()
        {
            staticFunctionTestHelper.StaticFuncFailure<ChangeableDatabaseDatFilePath>(
                execFunc: () => (string)"Wolf\nRPG\nEditor.",
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #region To

        /// <summary>
        ///     ChangeableDatabaseDatFilePath から string に暗黙的型変換できること。
        /// </summary>
        [Test]
        public static void CastChangeableDatabaseDatFilePathToStringTest_Success()
        {
            const string value = "abc";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => new ChangeableDatabaseDatFilePath(value),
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
            var leftValue = (ChangeableDatabaseDatFilePath?)left;
            var rightValue = (ChangeableDatabaseDatFilePath?)right;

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
            var leftValue = (ChangeableDatabaseDatFilePath?)left;
            var rightValue = (ChangeableDatabaseDatFilePath?)right;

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
        public static void EqualsTest_ChangeableDatabaseDatFilePath(string left, string? right, bool expected)
        {
            var leftValue = (ChangeableDatabaseDatFilePath)left;
            var rightValue = (ChangeableDatabaseDatFilePath?)right;

            equalsTestHelper.Equals(
                leftValue,
                rightValue,
                expected
            );
        }

        private static readonly object?[][] EqualsObjectTestCaseSource =
        {
            // [left, right, expected]
            new object?[] { "abc", new ChangeableDatabaseDatFilePath("abc"), true },
            new object?[] { "abc", new ChangeableDatabaseDatFilePath("cba"), false },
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
            var leftValue = (ChangeableDatabaseDatFilePath)left;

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
