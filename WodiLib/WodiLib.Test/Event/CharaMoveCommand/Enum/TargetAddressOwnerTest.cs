using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class TargetAddressOwnerTest : TestFixtureBase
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
            Assert.AreEqual("MapEvent", TargetAddressOwner.MapEvent.Id);
            Assert.AreEqual("CommonEvent", TargetAddressOwner.CommonEvent.Id);
        }

        #endregion

        #region Methods

        #region FromId

        private static readonly object[][] FromIdTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { "MapEvent", TargetAddressOwner.MapEvent },
            new object[] { "CommonEvent", TargetAddressOwner.CommonEvent },
        };

        /// <summary>
        ///     Code 文字列から TargetAddressOwner インスタンスが正しく取得できること。
        /// </summary>
        [TestCase(0)]
        [TestCase(1)]
        public static void FromIdTest_Success(int testCase)
        {
            var code = (string)FromIdTest_Success_TestCaseSource[testCase][0];
            var expected = (TargetAddressOwner)FromIdTest_Success_TestCaseSource[testCase][1];
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => TargetAddressOwner.FromId(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 id が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromIdTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => TargetAddressOwner.FromId("Unknown"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}
