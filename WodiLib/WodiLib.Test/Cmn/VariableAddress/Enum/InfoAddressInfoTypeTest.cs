using System;
using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Cmn.Enum
{
    [TestFixture]
    public class InfoAddressInfoTypeTest : TestFixtureBase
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
            Assert.AreEqual("PositionX", InfoAddressInfoType.PositionX.Id);
            Assert.AreEqual("PositionY", InfoAddressInfoType.PositionY.Id);
            Assert.AreEqual("PositionXPrecise", InfoAddressInfoType.PositionXPrecise.Id);
            Assert.AreEqual("PositionYPrecise", InfoAddressInfoType.PositionYPrecise.Id);
            Assert.AreEqual("Height", InfoAddressInfoType.Height.Id);
            Assert.AreEqual("ShadowGraphicId", InfoAddressInfoType.ShadowGraphicId.Id);
            Assert.AreEqual("Direction", InfoAddressInfoType.Direction.Id);
            Assert.AreEqual("CharacterGraphicName", InfoAddressInfoType.CharacterGraphicName.Id);
            Assert.AreEqual("Empty", InfoAddressInfoType.Empty.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, InfoAddressInfoType.PositionX.Code);
            Assert.AreEqual(1, InfoAddressInfoType.PositionY.Code);
            Assert.AreEqual(2, InfoAddressInfoType.PositionXPrecise.Code);
            Assert.AreEqual(3, InfoAddressInfoType.PositionYPrecise.Code);
            Assert.AreEqual(4, InfoAddressInfoType.Height.Code);
            Assert.AreEqual(5, InfoAddressInfoType.ShadowGraphicId.Code);
            Assert.AreEqual(6, InfoAddressInfoType.Direction.Code);
            Assert.AreEqual(9, InfoAddressInfoType.CharacterGraphicName.Code);
            Assert.AreEqual(7, InfoAddressInfoType.Empty.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 0, InfoAddressInfoType.PositionX },
            new object[] { 1, InfoAddressInfoType.PositionY },
            new object[] { 2, InfoAddressInfoType.PositionXPrecise },
            new object[] { 3, InfoAddressInfoType.PositionYPrecise },
            new object[] { 4, InfoAddressInfoType.Height },
            new object[] { 5, InfoAddressInfoType.ShadowGraphicId },
            new object[] { 6, InfoAddressInfoType.Direction },
            new object[] { 7, InfoAddressInfoType.Empty },
            new object[] { 8, InfoAddressInfoType.Empty },
            new object[] { 9, InfoAddressInfoType.CharacterGraphicName },
        };

        /// <summary>
        ///     Code 文字列から InfoAddressInfoType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(int code, InfoAddressInfoType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => InfoAddressInfoType.FromCode(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromCodeTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => InfoAddressInfoType.FromCode(-1),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}
