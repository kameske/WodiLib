using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class EventCommandCodeTest : TestFixtureBase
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
            Assert.AreEqual("Blank", EventCommandCode.Blank.Id);
            Assert.AreEqual("Message", EventCommandCode.Message.Id);
            Assert.AreEqual("Comment", EventCommandCode.Comment.Id);
            Assert.AreEqual("DebugText", EventCommandCode.DebugText.Id);
            Assert.AreEqual("ClearDebugText", EventCommandCode.ClearDebugText.Id);
            Assert.AreEqual("StopForceMessage", EventCommandCode.StopForceMessage.Id);
            Assert.AreEqual("ChoiceStart", EventCommandCode.ChoiceStart.Id);
            Assert.AreEqual("ChoiceStartForkingNumber", EventCommandCode.ChoiceStartForkingNumber.Id);
            Assert.AreEqual("ChoiceStartForkingEtc", EventCommandCode.ChoiceStartForkingEtc.Id);
            Assert.AreEqual("ChoiceStartForkingCancel", EventCommandCode.ChoiceStartForkingCancel.Id);
            Assert.AreEqual("ForkEnd", EventCommandCode.ForkEnd.Id);
            Assert.AreEqual("BreakChoiceForce", EventCommandCode.BreakChoiceForce.Id);
            Assert.AreEqual("SetVariable", EventCommandCode.SetVariable.Id);
            Assert.AreEqual("DBManagement", EventCommandCode.DBManagement.Id);
            Assert.AreEqual("CsvIO", EventCommandCode.CsvIO.Id);
            Assert.AreEqual("SetString", EventCommandCode.SetString.Id);
            Assert.AreEqual("SetVariablePlus", EventCommandCode.SetVariablePlus.Id);
            Assert.AreEqual("ConditionNumberStart", EventCommandCode.ConditionNumberStart.Id);
            Assert.AreEqual("ConditionElse", EventCommandCode.ConditionElse.Id);
            Assert.AreEqual("ConditionStringStart", EventCommandCode.ConditionStringStart.Id);
            Assert.AreEqual("KeyInput", EventCommandCode.KeyInput.Id);
            Assert.AreEqual("KeyInputAuto", EventCommandCode.KeyInputAuto.Id);
            Assert.AreEqual("StandardKeyInputControl", EventCommandCode.StandardKeyInputControl.Id);
            Assert.AreEqual("DeviceInputControl", EventCommandCode.DeviceInputControl.Id);
            Assert.AreEqual("Picture", EventCommandCode.Picture.Id);
            Assert.AreEqual("Effect", EventCommandCode.Effect.Id);
            Assert.AreEqual("MapEffectShake", EventCommandCode.MapEffectShake.Id);
            Assert.AreEqual("ScrollScreen", EventCommandCode.ScrollScreen.Id);
            Assert.AreEqual("ChangeScreenColor", EventCommandCode.ChangeScreenColor.Id);
            Assert.AreEqual("Sound", EventCommandCode.Sound.Id);
            Assert.AreEqual("Save", EventCommandCode.Save.Id);
            Assert.AreEqual("Load", EventCommandCode.Load.Id);
            Assert.AreEqual("LoadVariable", EventCommandCode.LoadVariable.Id);
            Assert.AreEqual("SaveVariable", EventCommandCode.SaveVariable.Id);
            Assert.AreEqual("PartyGraphic", EventCommandCode.PartyGraphic.Id);
            Assert.AreEqual("ChangeMapChipConfig", EventCommandCode.ChangeMapChipConfig.Id);
            Assert.AreEqual("SwitchChipSet", EventCommandCode.SwitchChipSet.Id);
            Assert.AreEqual("OverwriteMapChips", EventCommandCode.OverwriteMapChips.Id);
            Assert.AreEqual("Transfer", EventCommandCode.Transfer.Id);
            Assert.AreEqual("SyntheticVoice", EventCommandCode.SyntheticVoice.Id);
            Assert.AreEqual("LoopInfiniteStart", EventCommandCode.LoopInfiniteStart.Id);
            Assert.AreEqual("LoopFiniteStart", EventCommandCode.LoopFiniteStart.Id);
            Assert.AreEqual("LoopEnd", EventCommandCode.LoopEnd.Id);
            Assert.AreEqual("LoopBreak", EventCommandCode.LoopBreak.Id);
            Assert.AreEqual("LoopContinue", EventCommandCode.LoopContinue.Id);
            Assert.AreEqual("PreparationTransition", EventCommandCode.PreparationTransition.Id);
            Assert.AreEqual("ExecutionTransition", EventCommandCode.ExecutionTransition.Id);
            Assert.AreEqual("TransitionWithOption", EventCommandCode.TransitionWithOption.Id);
            Assert.AreEqual("MoveDuringEventsOn", EventCommandCode.MoveDuringEventsOn.Id);
            Assert.AreEqual("MoveDuringEventsOff", EventCommandCode.MoveDuringEventsOff.Id);
            Assert.AreEqual("GoToTitleScreen", EventCommandCode.GoToTitleScreen.Id);
            Assert.AreEqual("GameEnd", EventCommandCode.GameEnd.Id);
            Assert.AreEqual("HaltNonPictureUpdate", EventCommandCode.HaltNonPictureUpdate.Id);
            Assert.AreEqual("ResumeNonPictureUpdate", EventCommandCode.ResumeNonPictureUpdate.Id);
            Assert.AreEqual("ForceExitEvent", EventCommandCode.ForceExitEvent.Id);
            Assert.AreEqual("MoveRoute", EventCommandCode.MoveRoute.Id);
            Assert.AreEqual("WaitForMovement", EventCommandCode.WaitForMovement.Id);
            Assert.AreEqual("EraseEvent", EventCommandCode.EraseEvent.Id);
            Assert.AreEqual("Wait", EventCommandCode.Wait.Id);
            Assert.AreEqual("SetLabel", EventCommandCode.SetLabel.Id);
            Assert.AreEqual("JumpToLabel", EventCommandCode.JumpToLabel.Id);
            Assert.AreEqual("CallCommonEventById", EventCommandCode.CallCommonEventById.Id);
            Assert.AreEqual("CallCommonEventByName", EventCommandCode.CallCommonEventByName.Id);
            Assert.AreEqual("CommonEventReserve", EventCommandCode.CommonEventReserve.Id);
            Assert.AreEqual("Download", EventCommandCode.Download.Id);
            Assert.AreEqual("CheckPoint", EventCommandCode.CheckPoint.Id);
            Assert.AreEqual("Unknown", EventCommandCode.Unknown.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, EventCommandCode.Blank.Code);
            Assert.AreEqual(101, EventCommandCode.Message.Code);
            Assert.AreEqual(103, EventCommandCode.Comment.Code);
            Assert.AreEqual(106, EventCommandCode.DebugText.Code);
            Assert.AreEqual(107, EventCommandCode.ClearDebugText.Code);
            Assert.AreEqual(105, EventCommandCode.StopForceMessage.Code);
            Assert.AreEqual(102, EventCommandCode.ChoiceStart.Code);
            Assert.AreEqual(401, EventCommandCode.ChoiceStartForkingNumber.Code);
            Assert.AreEqual(402, EventCommandCode.ChoiceStartForkingEtc.Code);
            Assert.AreEqual(421, EventCommandCode.ChoiceStartForkingCancel.Code);
            Assert.AreEqual(499, EventCommandCode.ForkEnd.Code);
            Assert.AreEqual(104, EventCommandCode.BreakChoiceForce.Code);
            Assert.AreEqual(121, EventCommandCode.SetVariable.Code);
            Assert.AreEqual(250, EventCommandCode.DBManagement.Code);
            Assert.AreEqual(251, EventCommandCode.CsvIO.Code);
            Assert.AreEqual(122, EventCommandCode.SetString.Code);
            Assert.AreEqual(124, EventCommandCode.SetVariablePlus.Code);
            Assert.AreEqual(111, EventCommandCode.ConditionNumberStart.Code);
            Assert.AreEqual(420, EventCommandCode.ConditionElse.Code);
            Assert.AreEqual(112, EventCommandCode.ConditionStringStart.Code);
            Assert.AreEqual(123, EventCommandCode.KeyInput.Code);
            Assert.AreEqual(125, EventCommandCode.KeyInputAuto.Code);
            Assert.AreEqual(126, EventCommandCode.StandardKeyInputControl.Code);
            Assert.AreEqual(126, EventCommandCode.DeviceInputControl.Code);
            Assert.AreEqual(150, EventCommandCode.Picture.Code);
            Assert.AreEqual(290, EventCommandCode.Effect.Code);
            Assert.AreEqual(280, EventCommandCode.MapEffectShake.Code);
            Assert.AreEqual(281, EventCommandCode.ScrollScreen.Code);
            Assert.AreEqual(151, EventCommandCode.ChangeScreenColor.Code);
            Assert.AreEqual(140, EventCommandCode.Sound.Code);
            Assert.AreEqual(220, EventCommandCode.Save.Code);
            Assert.AreEqual(220, EventCommandCode.Load.Code);
            Assert.AreEqual(221, EventCommandCode.LoadVariable.Code);
            Assert.AreEqual(222, EventCommandCode.SaveVariable.Code);
            Assert.AreEqual(270, EventCommandCode.PartyGraphic.Code);
            Assert.AreEqual(240, EventCommandCode.ChangeMapChipConfig.Code);
            Assert.AreEqual(241, EventCommandCode.SwitchChipSet.Code);
            Assert.AreEqual(242, EventCommandCode.OverwriteMapChips.Code);
            Assert.AreEqual(130, EventCommandCode.Transfer.Code);
            Assert.AreEqual(141, EventCommandCode.SyntheticVoice.Code);
            Assert.AreEqual(170, EventCommandCode.LoopInfiniteStart.Code);
            Assert.AreEqual(179, EventCommandCode.LoopFiniteStart.Code);
            Assert.AreEqual(498, EventCommandCode.LoopEnd.Code);
            Assert.AreEqual(171, EventCommandCode.LoopBreak.Code);
            Assert.AreEqual(176, EventCommandCode.LoopContinue.Code);
            Assert.AreEqual(161, EventCommandCode.PreparationTransition.Code);
            Assert.AreEqual(162, EventCommandCode.ExecutionTransition.Code);
            Assert.AreEqual(160, EventCommandCode.TransitionWithOption.Code);
            Assert.AreEqual(230, EventCommandCode.MoveDuringEventsOn.Code);
            Assert.AreEqual(231, EventCommandCode.MoveDuringEventsOff.Code);
            Assert.AreEqual(174, EventCommandCode.GoToTitleScreen.Code);
            Assert.AreEqual(175, EventCommandCode.GameEnd.Code);
            Assert.AreEqual(177, EventCommandCode.HaltNonPictureUpdate.Code);
            Assert.AreEqual(178, EventCommandCode.ResumeNonPictureUpdate.Code);
            Assert.AreEqual(172, EventCommandCode.ForceExitEvent.Code);
            Assert.AreEqual(201, EventCommandCode.MoveRoute.Code);
            Assert.AreEqual(202, EventCommandCode.WaitForMovement.Code);
            Assert.AreEqual(173, EventCommandCode.EraseEvent.Code);
            Assert.AreEqual(180, EventCommandCode.Wait.Code);
            Assert.AreEqual(212, EventCommandCode.SetLabel.Code);
            Assert.AreEqual(213, EventCommandCode.JumpToLabel.Code);
            Assert.AreEqual(210, EventCommandCode.CallCommonEventById.Code);
            Assert.AreEqual(300, EventCommandCode.CallCommonEventByName.Code);
            Assert.AreEqual(211, EventCommandCode.CommonEventReserve.Code);
            Assert.AreEqual(260, EventCommandCode.Download.Code);
            Assert.AreEqual(99, EventCommandCode.CheckPoint.Code);
            Assert.AreEqual(-1, EventCommandCode.Unknown.Code);
        }

        #endregion

        #region IsKnownCode

        /// <summary>
        ///     既知のイベントコマンドコードかどうかが正しく判定されること。
        /// </summary>
        [TestCase(0, true)] // 空白行
        [TestCase(101, true)] // 文章
        [TestCase(126, true)] // 複数の要素が同じコードを持つ
        [TestCase(-1, false)] // Unknown のコード
        [TestCase(1, false)] // どの要素も持たないコード
        [TestCase(999, false)] // どの要素も持たないコード
        public static void IsKnownCodeTest(int code, bool expected)
        {
            Assert.AreEqual(expected, EventCommandCode.IsKnownCode(code));
        }

        #endregion
    }
}
