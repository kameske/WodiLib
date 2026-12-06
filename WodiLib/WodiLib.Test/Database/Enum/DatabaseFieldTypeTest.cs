using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Database.Enum
{
    [TestFixture]
    public class DatabaseFieldTypeTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constants

        /// <summary>
        ///     ID が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Id()
        {
            Assert.AreEqual("Int", DatabaseFieldType.Int.Id);
            Assert.AreEqual("String", DatabaseFieldType.String.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(1, DatabaseFieldType.Int.Code);
            Assert.AreEqual(2, DatabaseFieldType.String.Code);
        }

        /// <summary>
        ///     TypeOrderStart が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_TypeOrderStart()
        {
            Assert.AreEqual(1000, DatabaseFieldType.Int.TypeOrderStart);
            Assert.AreEqual(2000, DatabaseFieldType.String.TypeOrderStart);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 1, DatabaseFieldType.Int },
            new object[] { 2, DatabaseFieldType.String },
        };

        /// <summary>
        ///     Code 値から DatabaseFieldType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(int code, DatabaseFieldType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DatabaseFieldType.FromCode(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void FromCodeTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => DatabaseFieldType.FromCode(0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}
