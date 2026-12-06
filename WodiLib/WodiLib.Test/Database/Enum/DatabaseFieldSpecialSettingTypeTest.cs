using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Database.Enum
{
    [TestFixture]
    public class DatabaseFieldSpecialSettingTypeTest : TestFixtureBase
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
            Assert.AreEqual("Normal", DatabaseFieldSpecialSettingType.Normal.Id);
            Assert.AreEqual("LoadFile", DatabaseFieldSpecialSettingType.LoadFile.Id);
            Assert.AreEqual("ReferDatabase", DatabaseFieldSpecialSettingType.ReferDatabase.Id);
            Assert.AreEqual("Manual", DatabaseFieldSpecialSettingType.Manual.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, DatabaseFieldSpecialSettingType.Normal.Code);
            Assert.AreEqual(1, DatabaseFieldSpecialSettingType.LoadFile.Code);
            Assert.AreEqual(2, DatabaseFieldSpecialSettingType.ReferDatabase.Code);
            Assert.AreEqual(3, DatabaseFieldSpecialSettingType.Manual.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromByteTest_Success_CaseSource =
        {
            // [byte, expected]
            new object[] { (byte)0, DatabaseFieldSpecialSettingType.Normal },
            new object[] { (byte)1, DatabaseFieldSpecialSettingType.LoadFile },
            new object[] { (byte)2, DatabaseFieldSpecialSettingType.ReferDatabase },
            new object[] { (byte)3, DatabaseFieldSpecialSettingType.Manual },
        };

        /// <summary>
        ///     Code 値から DatabaseFieldSpecialSettingType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_CaseSource))]
        public static void FromByteTest_Success(byte code, DatabaseFieldSpecialSettingType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DatabaseFieldSpecialSettingType.FromByte(code),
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
                execFunc: () => DatabaseFieldSpecialSettingType.FromByte(4),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}
