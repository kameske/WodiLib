using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class PartyGraphicSpecialTypeTest : TestFixtureBase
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
            Assert.AreEqual("PushCharactersFront", PartyGraphicSpecialType.PushCharactersFront.Id);
            Assert.AreEqual("EraseAllCharacters", PartyGraphicSpecialType.EraseAllCharacters.Id);
            Assert.AreEqual("WrapPartyToHero", PartyGraphicSpecialType.WrapPartyToHero.Id);
            Assert.AreEqual("StartHeroPartySynchro", PartyGraphicSpecialType.StartHeroPartySynchro.Id);
            Assert.AreEqual("CancelHeroPartySynchro", PartyGraphicSpecialType.CancelHeroPartySynchro.Id);
            Assert.AreEqual("MakePartyTransparent", PartyGraphicSpecialType.MakePartyTransparent.Id);
            Assert.AreEqual("CancelPartyTransparent", PartyGraphicSpecialType.CancelPartyTransparent.Id);
            Assert.AreEqual("SavePartyMembers", PartyGraphicSpecialType.SavePartyMembers.Id);
            Assert.AreEqual("LoadPartyMembers", PartyGraphicSpecialType.LoadPartyMembers.Id);
            Assert.AreEqual("TurnPartyFollowingOn", PartyGraphicSpecialType.TurnPartyFollowingOn.Id);
            Assert.AreEqual("TurnPartyFollowingOff", PartyGraphicSpecialType.TurnPartyFollowingOff.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, PartyGraphicSpecialType.PushCharactersFront.Code);
            Assert.AreEqual((byte)0x10, PartyGraphicSpecialType.EraseAllCharacters.Code);
            Assert.AreEqual((byte)0x20, PartyGraphicSpecialType.WrapPartyToHero.Code);
            Assert.AreEqual((byte)0x30, PartyGraphicSpecialType.StartHeroPartySynchro.Code);
            Assert.AreEqual((byte)0x40, PartyGraphicSpecialType.CancelHeroPartySynchro.Code);
            Assert.AreEqual((byte)0x50, PartyGraphicSpecialType.MakePartyTransparent.Code);
            Assert.AreEqual((byte)0x60, PartyGraphicSpecialType.CancelPartyTransparent.Code);
            Assert.AreEqual((byte)0x70, PartyGraphicSpecialType.SavePartyMembers.Code);
            Assert.AreEqual((byte)0x80, PartyGraphicSpecialType.LoadPartyMembers.Code);
            Assert.AreEqual((byte)0x90, PartyGraphicSpecialType.TurnPartyFollowingOn.Code);
            Assert.AreEqual((byte)0xA0, PartyGraphicSpecialType.TurnPartyFollowingOff.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, PartyGraphicSpecialType.PushCharactersFront },
            new object[] { (byte)0x10, PartyGraphicSpecialType.EraseAllCharacters },
            new object[] { (byte)0x20, PartyGraphicSpecialType.WrapPartyToHero },
            new object[] { (byte)0x30, PartyGraphicSpecialType.StartHeroPartySynchro },
            new object[] { (byte)0x40, PartyGraphicSpecialType.CancelHeroPartySynchro },
            new object[] { (byte)0x50, PartyGraphicSpecialType.MakePartyTransparent },
            new object[] { (byte)0x60, PartyGraphicSpecialType.CancelPartyTransparent },
            new object[] { (byte)0x70, PartyGraphicSpecialType.SavePartyMembers },
            new object[] { (byte)0x80, PartyGraphicSpecialType.LoadPartyMembers },
            new object[] { (byte)0x90, PartyGraphicSpecialType.TurnPartyFollowingOn },
            new object[] { (byte)0xA0, PartyGraphicSpecialType.TurnPartyFollowingOff },
        };

        /// <summary>
        ///     byte 値から PartyGraphicSpecialType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, PartyGraphicSpecialType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => PartyGraphicSpecialType.FromByte(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }


        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromByteTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => PartyGraphicSpecialType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}
