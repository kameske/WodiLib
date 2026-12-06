using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Cmn.Enum
{
    [TestFixture]
    public class KeyboardCodeTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constants

        /// <summary>
        ///     Id が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Id()
        {
            Assert.AreEqual("101", KeyboardCode.Esc.Id);
            Assert.AreEqual("102", KeyboardCode.One.Id);
            Assert.AreEqual("103", KeyboardCode.Two.Id);
            Assert.AreEqual("104", KeyboardCode.Three.Id);
            Assert.AreEqual("105", KeyboardCode.Four.Id);
            Assert.AreEqual("106", KeyboardCode.Five.Id);
            Assert.AreEqual("107", KeyboardCode.Six.Id);
            Assert.AreEqual("108", KeyboardCode.Seven.Id);
            Assert.AreEqual("109", KeyboardCode.Eight.Id);
            Assert.AreEqual("110", KeyboardCode.Nine.Id);
            Assert.AreEqual("111", KeyboardCode.Zero.Id);
            Assert.AreEqual("112", KeyboardCode.Hyphen.Id);
            Assert.AreEqual("114", KeyboardCode.BackSpace.Id);
            Assert.AreEqual("115", KeyboardCode.Tab.Id);
            Assert.AreEqual("116", KeyboardCode.Q.Id);
            Assert.AreEqual("117", KeyboardCode.W.Id);
            Assert.AreEqual("118", KeyboardCode.E.Id);
            Assert.AreEqual("119", KeyboardCode.R.Id);
            Assert.AreEqual("120", KeyboardCode.T.Id);
            Assert.AreEqual("121", KeyboardCode.Y.Id);
            Assert.AreEqual("122", KeyboardCode.U.Id);
            Assert.AreEqual("123", KeyboardCode.I.Id);
            Assert.AreEqual("124", KeyboardCode.O.Id);
            Assert.AreEqual("125", KeyboardCode.P.Id);
            Assert.AreEqual("126", KeyboardCode.LeftBracket.Id);
            Assert.AreEqual("127", KeyboardCode.RightBracket.Id);
            Assert.AreEqual("128", KeyboardCode.Enter.Id);
            Assert.AreEqual("129", KeyboardCode.LeftCtrl.Id);
            Assert.AreEqual("130", KeyboardCode.A.Id);
            Assert.AreEqual("131", KeyboardCode.S.Id);
            Assert.AreEqual("132", KeyboardCode.D.Id);
            Assert.AreEqual("133", KeyboardCode.F.Id);
            Assert.AreEqual("134", KeyboardCode.G.Id);
            Assert.AreEqual("135", KeyboardCode.H.Id);
            Assert.AreEqual("136", KeyboardCode.J.Id);
            Assert.AreEqual("137", KeyboardCode.K.Id);
            Assert.AreEqual("138", KeyboardCode.L.Id);
            Assert.AreEqual("139", KeyboardCode.Semicolon.Id);
            Assert.AreEqual("142", KeyboardCode.LeftShift.Id);
            Assert.AreEqual("143", KeyboardCode.BackSlash.Id);
            Assert.AreEqual("144", KeyboardCode.Z.Id);
            Assert.AreEqual("145", KeyboardCode.X.Id);
            Assert.AreEqual("146", KeyboardCode.C.Id);
            Assert.AreEqual("147", KeyboardCode.V.Id);
            Assert.AreEqual("148", KeyboardCode.B.Id);
            Assert.AreEqual("149", KeyboardCode.N.Id);
            Assert.AreEqual("150", KeyboardCode.M.Id);
            Assert.AreEqual("151", KeyboardCode.Comma.Id);
            Assert.AreEqual("152", KeyboardCode.Period.Id);
            Assert.AreEqual("153", KeyboardCode.Slash.Id);
            Assert.AreEqual("154", KeyboardCode.RightShift.Id);
            Assert.AreEqual("155", KeyboardCode.NumericKeypadAsterisk.Id);
            Assert.AreEqual("156", KeyboardCode.LeftAlt.Id);
            Assert.AreEqual("157", KeyboardCode.Space.Id);
            Assert.AreEqual("158", KeyboardCode.Caps.Id);
            Assert.AreEqual("159", KeyboardCode.F1.Id);
            Assert.AreEqual("160", KeyboardCode.F2.Id);
            Assert.AreEqual("161", KeyboardCode.F3.Id);
            Assert.AreEqual("162", KeyboardCode.F4.Id);
            Assert.AreEqual("163", KeyboardCode.F5.Id);
            Assert.AreEqual("164", KeyboardCode.F6.Id);
            Assert.AreEqual("165", KeyboardCode.F7.Id);
            Assert.AreEqual("166", KeyboardCode.F8.Id);
            Assert.AreEqual("167", KeyboardCode.F9.Id);
            Assert.AreEqual("168", KeyboardCode.F10.Id);
            Assert.AreEqual("170", KeyboardCode.Scroll.Id);
            Assert.AreEqual("171", KeyboardCode.NumericKeypadSeven.Id);
            Assert.AreEqual("172", KeyboardCode.NumericKeypadEight.Id);
            Assert.AreEqual("173", KeyboardCode.NumericKeypadNine.Id);
            Assert.AreEqual("174", KeyboardCode.NumericKeypadHyphen.Id);
            Assert.AreEqual("175", KeyboardCode.NumericKeypadFour.Id);
            Assert.AreEqual("176", KeyboardCode.NumericKeypadFive.Id);
            Assert.AreEqual("177", KeyboardCode.NumericKeypadSix.Id);
            Assert.AreEqual("178", KeyboardCode.NumericKeypadPlus.Id);
            Assert.AreEqual("179", KeyboardCode.NumericKeypadOne.Id);
            Assert.AreEqual("180", KeyboardCode.NumericKeypadTwo.Id);
            Assert.AreEqual("181", KeyboardCode.NumericKeypadThree.Id);
            Assert.AreEqual("182", KeyboardCode.NumericKeypadZero.Id);
            Assert.AreEqual("183", KeyboardCode.NumericKeypadPeriod.Id);
            Assert.AreEqual("187", KeyboardCode.F11.Id);
            Assert.AreEqual("188", KeyboardCode.F12.Id);
            Assert.AreEqual("212", KeyboardCode.KanaToggle.Id);
            Assert.AreEqual("221", KeyboardCode.Henkan.Id);
            Assert.AreEqual("223", KeyboardCode.Muhenkan.Id);
            Assert.AreEqual("225", KeyboardCode.Yen.Id);
            Assert.AreEqual("244", KeyboardCode.Caret.Id);
            Assert.AreEqual("245", KeyboardCode.AtSign.Id);
            Assert.AreEqual("246", KeyboardCode.Colon.Id);
            Assert.AreEqual("248", KeyboardCode.Kanji.Id);
            Assert.AreEqual("257", KeyboardCode.RightCtrl.Id);
            Assert.AreEqual("281", KeyboardCode.NumericKeypadSlash.Id);
            Assert.AreEqual("283", KeyboardCode.PrintScreen.Id);
            Assert.AreEqual("284", KeyboardCode.RightAlt.Id);
            Assert.AreEqual("297", KeyboardCode.Pause.Id);
            Assert.AreEqual("299", KeyboardCode.Home.Id);
            Assert.AreEqual("300", KeyboardCode.Up.Id);
            Assert.AreEqual("301", KeyboardCode.PageUp.Id);
            Assert.AreEqual("303", KeyboardCode.Left.Id);
            Assert.AreEqual("305", KeyboardCode.Right.Id);
            Assert.AreEqual("307", KeyboardCode.End.Id);
            Assert.AreEqual("308", KeyboardCode.Down.Id);
            Assert.AreEqual("309", KeyboardCode.PageDown.Id);
            Assert.AreEqual("311", KeyboardCode.Del.Id);
        }

        /// <summary>
        ///     KeyCode が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_KeyCode()
        {
            Assert.AreEqual(101, KeyboardCode.Esc.KeyCode);
            Assert.AreEqual(102, KeyboardCode.One.KeyCode);
            Assert.AreEqual(103, KeyboardCode.Two.KeyCode);
            Assert.AreEqual(104, KeyboardCode.Three.KeyCode);
            Assert.AreEqual(105, KeyboardCode.Four.KeyCode);
            Assert.AreEqual(106, KeyboardCode.Five.KeyCode);
            Assert.AreEqual(107, KeyboardCode.Six.KeyCode);
            Assert.AreEqual(108, KeyboardCode.Seven.KeyCode);
            Assert.AreEqual(109, KeyboardCode.Eight.KeyCode);
            Assert.AreEqual(110, KeyboardCode.Nine.KeyCode);
            Assert.AreEqual(111, KeyboardCode.Zero.KeyCode);
            Assert.AreEqual(112, KeyboardCode.Hyphen.KeyCode);
            Assert.AreEqual(114, KeyboardCode.BackSpace.KeyCode);
            Assert.AreEqual(115, KeyboardCode.Tab.KeyCode);
            Assert.AreEqual(116, KeyboardCode.Q.KeyCode);
            Assert.AreEqual(117, KeyboardCode.W.KeyCode);
            Assert.AreEqual(118, KeyboardCode.E.KeyCode);
            Assert.AreEqual(119, KeyboardCode.R.KeyCode);
            Assert.AreEqual(120, KeyboardCode.T.KeyCode);
            Assert.AreEqual(121, KeyboardCode.Y.KeyCode);
            Assert.AreEqual(122, KeyboardCode.U.KeyCode);
            Assert.AreEqual(123, KeyboardCode.I.KeyCode);
            Assert.AreEqual(124, KeyboardCode.O.KeyCode);
            Assert.AreEqual(125, KeyboardCode.P.KeyCode);
            Assert.AreEqual(126, KeyboardCode.LeftBracket.KeyCode);
            Assert.AreEqual(127, KeyboardCode.RightBracket.KeyCode);
            Assert.AreEqual(128, KeyboardCode.Enter.KeyCode);
            Assert.AreEqual(129, KeyboardCode.LeftCtrl.KeyCode);
            Assert.AreEqual(130, KeyboardCode.A.KeyCode);
            Assert.AreEqual(131, KeyboardCode.S.KeyCode);
            Assert.AreEqual(132, KeyboardCode.D.KeyCode);
            Assert.AreEqual(133, KeyboardCode.F.KeyCode);
            Assert.AreEqual(134, KeyboardCode.G.KeyCode);
            Assert.AreEqual(135, KeyboardCode.H.KeyCode);
            Assert.AreEqual(136, KeyboardCode.J.KeyCode);
            Assert.AreEqual(137, KeyboardCode.K.KeyCode);
            Assert.AreEqual(138, KeyboardCode.L.KeyCode);
            Assert.AreEqual(139, KeyboardCode.Semicolon.KeyCode);
            Assert.AreEqual(142, KeyboardCode.LeftShift.KeyCode);
            Assert.AreEqual(143, KeyboardCode.BackSlash.KeyCode);
            Assert.AreEqual(144, KeyboardCode.Z.KeyCode);
            Assert.AreEqual(145, KeyboardCode.X.KeyCode);
            Assert.AreEqual(146, KeyboardCode.C.KeyCode);
            Assert.AreEqual(147, KeyboardCode.V.KeyCode);
            Assert.AreEqual(148, KeyboardCode.B.KeyCode);
            Assert.AreEqual(149, KeyboardCode.N.KeyCode);
            Assert.AreEqual(150, KeyboardCode.M.KeyCode);
            Assert.AreEqual(151, KeyboardCode.Comma.KeyCode);
            Assert.AreEqual(152, KeyboardCode.Period.KeyCode);
            Assert.AreEqual(153, KeyboardCode.Slash.KeyCode);
            Assert.AreEqual(154, KeyboardCode.RightShift.KeyCode);
            Assert.AreEqual(155, KeyboardCode.NumericKeypadAsterisk.KeyCode);
            Assert.AreEqual(156, KeyboardCode.LeftAlt.KeyCode);
            Assert.AreEqual(157, KeyboardCode.Space.KeyCode);
            Assert.AreEqual(158, KeyboardCode.Caps.KeyCode);
            Assert.AreEqual(159, KeyboardCode.F1.KeyCode);
            Assert.AreEqual(160, KeyboardCode.F2.KeyCode);
            Assert.AreEqual(161, KeyboardCode.F3.KeyCode);
            Assert.AreEqual(162, KeyboardCode.F4.KeyCode);
            Assert.AreEqual(163, KeyboardCode.F5.KeyCode);
            Assert.AreEqual(164, KeyboardCode.F6.KeyCode);
            Assert.AreEqual(165, KeyboardCode.F7.KeyCode);
            Assert.AreEqual(166, KeyboardCode.F8.KeyCode);
            Assert.AreEqual(167, KeyboardCode.F9.KeyCode);
            Assert.AreEqual(168, KeyboardCode.F10.KeyCode);
            Assert.AreEqual(170, KeyboardCode.Scroll.KeyCode);
            Assert.AreEqual(171, KeyboardCode.NumericKeypadSeven.KeyCode);
            Assert.AreEqual(172, KeyboardCode.NumericKeypadEight.KeyCode);
            Assert.AreEqual(173, KeyboardCode.NumericKeypadNine.KeyCode);
            Assert.AreEqual(174, KeyboardCode.NumericKeypadHyphen.KeyCode);
            Assert.AreEqual(175, KeyboardCode.NumericKeypadFour.KeyCode);
            Assert.AreEqual(176, KeyboardCode.NumericKeypadFive.KeyCode);
            Assert.AreEqual(177, KeyboardCode.NumericKeypadSix.KeyCode);
            Assert.AreEqual(178, KeyboardCode.NumericKeypadPlus.KeyCode);
            Assert.AreEqual(179, KeyboardCode.NumericKeypadOne.KeyCode);
            Assert.AreEqual(180, KeyboardCode.NumericKeypadTwo.KeyCode);
            Assert.AreEqual(181, KeyboardCode.NumericKeypadThree.KeyCode);
            Assert.AreEqual(182, KeyboardCode.NumericKeypadZero.KeyCode);
            Assert.AreEqual(183, KeyboardCode.NumericKeypadPeriod.KeyCode);
            Assert.AreEqual(187, KeyboardCode.F11.KeyCode);
            Assert.AreEqual(188, KeyboardCode.F12.KeyCode);
            Assert.AreEqual(212, KeyboardCode.KanaToggle.KeyCode);
            Assert.AreEqual(221, KeyboardCode.Henkan.KeyCode);
            Assert.AreEqual(223, KeyboardCode.Muhenkan.KeyCode);
            Assert.AreEqual(225, KeyboardCode.Yen.KeyCode);
            Assert.AreEqual(244, KeyboardCode.Caret.KeyCode);
            Assert.AreEqual(245, KeyboardCode.AtSign.KeyCode);
            Assert.AreEqual(246, KeyboardCode.Colon.KeyCode);
            Assert.AreEqual(248, KeyboardCode.Kanji.KeyCode);
            Assert.AreEqual(257, KeyboardCode.RightCtrl.KeyCode);
            Assert.AreEqual(281, KeyboardCode.NumericKeypadSlash.KeyCode);
            Assert.AreEqual(283, KeyboardCode.PrintScreen.KeyCode);
            Assert.AreEqual(284, KeyboardCode.RightAlt.KeyCode);
            Assert.AreEqual(297, KeyboardCode.Pause.KeyCode);
            Assert.AreEqual(299, KeyboardCode.Home.KeyCode);
            Assert.AreEqual(300, KeyboardCode.Up.KeyCode);
            Assert.AreEqual(301, KeyboardCode.PageUp.KeyCode);
            Assert.AreEqual(303, KeyboardCode.Left.KeyCode);
            Assert.AreEqual(305, KeyboardCode.Right.KeyCode);
            Assert.AreEqual(307, KeyboardCode.End.KeyCode);
            Assert.AreEqual(308, KeyboardCode.Down.KeyCode);
            Assert.AreEqual(309, KeyboardCode.PageDown.KeyCode);
            Assert.AreEqual(311, KeyboardCode.Del.KeyCode);
        }

        /// <summary>
        ///     ID が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_KeyName()
        {
            Assert.AreEqual("ESC", KeyboardCode.Esc.KeyName);
            Assert.AreEqual("1", KeyboardCode.One.KeyName);
            Assert.AreEqual("2", KeyboardCode.Two.KeyName);
            Assert.AreEqual("3", KeyboardCode.Three.KeyName);
            Assert.AreEqual("4", KeyboardCode.Four.KeyName);
            Assert.AreEqual("5", KeyboardCode.Five.KeyName);
            Assert.AreEqual("6", KeyboardCode.Six.KeyName);
            Assert.AreEqual("7", KeyboardCode.Seven.KeyName);
            Assert.AreEqual("8", KeyboardCode.Eight.KeyName);
            Assert.AreEqual("9", KeyboardCode.Nine.KeyName);
            Assert.AreEqual("0", KeyboardCode.Zero.KeyName);
            Assert.AreEqual("-", KeyboardCode.Hyphen.KeyName);
            Assert.AreEqual("BS", KeyboardCode.BackSpace.KeyName);
            Assert.AreEqual("TAB", KeyboardCode.Tab.KeyName);
            Assert.AreEqual("Q", KeyboardCode.Q.KeyName);
            Assert.AreEqual("W", KeyboardCode.W.KeyName);
            Assert.AreEqual("E", KeyboardCode.E.KeyName);
            Assert.AreEqual("R", KeyboardCode.R.KeyName);
            Assert.AreEqual("T", KeyboardCode.T.KeyName);
            Assert.AreEqual("Y", KeyboardCode.Y.KeyName);
            Assert.AreEqual("U", KeyboardCode.U.KeyName);
            Assert.AreEqual("I", KeyboardCode.I.KeyName);
            Assert.AreEqual("O", KeyboardCode.O.KeyName);
            Assert.AreEqual("P", KeyboardCode.P.KeyName);
            Assert.AreEqual("[", KeyboardCode.LeftBracket.KeyName);
            Assert.AreEqual("]", KeyboardCode.RightBracket.KeyName);
            Assert.AreEqual("Enter", KeyboardCode.Enter.KeyName);
            Assert.AreEqual("左Ctrl", KeyboardCode.LeftCtrl.KeyName);
            Assert.AreEqual("A", KeyboardCode.A.KeyName);
            Assert.AreEqual("S", KeyboardCode.S.KeyName);
            Assert.AreEqual("D", KeyboardCode.D.KeyName);
            Assert.AreEqual("F", KeyboardCode.F.KeyName);
            Assert.AreEqual("G", KeyboardCode.G.KeyName);
            Assert.AreEqual("H", KeyboardCode.H.KeyName);
            Assert.AreEqual("J", KeyboardCode.J.KeyName);
            Assert.AreEqual("K", KeyboardCode.K.KeyName);
            Assert.AreEqual("L", KeyboardCode.L.KeyName);
            Assert.AreEqual(";", KeyboardCode.Semicolon.KeyName);
            Assert.AreEqual("左Shift", KeyboardCode.LeftShift.KeyName);
            Assert.AreEqual("＼", KeyboardCode.BackSlash.KeyName);
            Assert.AreEqual("Z", KeyboardCode.Z.KeyName);
            Assert.AreEqual("X", KeyboardCode.X.KeyName);
            Assert.AreEqual("C", KeyboardCode.C.KeyName);
            Assert.AreEqual("V", KeyboardCode.V.KeyName);
            Assert.AreEqual("B", KeyboardCode.B.KeyName);
            Assert.AreEqual("N", KeyboardCode.N.KeyName);
            Assert.AreEqual("M", KeyboardCode.M.KeyName);
            Assert.AreEqual(",", KeyboardCode.Comma.KeyName);
            Assert.AreEqual(".", KeyboardCode.Period.KeyName);
            Assert.AreEqual("/", KeyboardCode.Slash.KeyName);
            Assert.AreEqual("右Shift", KeyboardCode.RightShift.KeyName);
            Assert.AreEqual("テンキー *", KeyboardCode.NumericKeypadAsterisk.KeyName);
            Assert.AreEqual("左Alt", KeyboardCode.LeftAlt.KeyName);
            Assert.AreEqual("Space", KeyboardCode.Space.KeyName);
            Assert.AreEqual("Caps", KeyboardCode.Caps.KeyName);
            Assert.AreEqual("F1", KeyboardCode.F1.KeyName);
            Assert.AreEqual("F2", KeyboardCode.F2.KeyName);
            Assert.AreEqual("F3", KeyboardCode.F3.KeyName);
            Assert.AreEqual("F4", KeyboardCode.F4.KeyName);
            Assert.AreEqual("F5", KeyboardCode.F5.KeyName);
            Assert.AreEqual("F6", KeyboardCode.F6.KeyName);
            Assert.AreEqual("F7", KeyboardCode.F7.KeyName);
            Assert.AreEqual("F8", KeyboardCode.F8.KeyName);
            Assert.AreEqual("F9", KeyboardCode.F9.KeyName);
            Assert.AreEqual("F10", KeyboardCode.F10.KeyName);
            Assert.AreEqual("Scroll", KeyboardCode.Scroll.KeyName);
            Assert.AreEqual("テンキー7", KeyboardCode.NumericKeypadSeven.KeyName);
            Assert.AreEqual("テンキー8", KeyboardCode.NumericKeypadEight.KeyName);
            Assert.AreEqual("テンキー9", KeyboardCode.NumericKeypadNine.KeyName);
            Assert.AreEqual("テンキー -", KeyboardCode.NumericKeypadHyphen.KeyName);
            Assert.AreEqual("テンキー4", KeyboardCode.NumericKeypadFour.KeyName);
            Assert.AreEqual("テンキー5", KeyboardCode.NumericKeypadFive.KeyName);
            Assert.AreEqual("テンキー6", KeyboardCode.NumericKeypadSix.KeyName);
            Assert.AreEqual("テンキー +", KeyboardCode.NumericKeypadPlus.KeyName);
            Assert.AreEqual("テンキー1", KeyboardCode.NumericKeypadOne.KeyName);
            Assert.AreEqual("テンキー2", KeyboardCode.NumericKeypadTwo.KeyName);
            Assert.AreEqual("テンキー3", KeyboardCode.NumericKeypadThree.KeyName);
            Assert.AreEqual("テンキー0", KeyboardCode.NumericKeypadZero.KeyName);
            Assert.AreEqual("テンキー .", KeyboardCode.NumericKeypadPeriod.KeyName);
            Assert.AreEqual("F11", KeyboardCode.F11.KeyName);
            Assert.AreEqual("F12", KeyboardCode.F12.KeyName);
            Assert.AreEqual("ｶﾀｶﾀ・ひらがな", KeyboardCode.KanaToggle.KeyName);
            Assert.AreEqual("変換[切替]", KeyboardCode.Henkan.KeyName);
            Assert.AreEqual("無変換[切替]", KeyboardCode.Muhenkan.KeyName);
            Assert.AreEqual("\\", KeyboardCode.Yen.KeyName);
            Assert.AreEqual("^", KeyboardCode.Caret.KeyName);
            Assert.AreEqual("@", KeyboardCode.AtSign.KeyName);
            Assert.AreEqual(":", KeyboardCode.Colon.KeyName);
            Assert.AreEqual("半角/全角[切替]", KeyboardCode.Kanji.KeyName);
            Assert.AreEqual("右Ctrl", KeyboardCode.RightCtrl.KeyName);
            Assert.AreEqual("テンキー /", KeyboardCode.NumericKeypadSlash.KeyName);
            Assert.AreEqual("PrintScreen", KeyboardCode.PrintScreen.KeyName);
            Assert.AreEqual("右Alt", KeyboardCode.RightAlt.KeyName);
            Assert.AreEqual("Pause", KeyboardCode.Pause.KeyName);
            Assert.AreEqual("HOME", KeyboardCode.Home.KeyName);
            Assert.AreEqual("↑", KeyboardCode.Up.KeyName);
            Assert.AreEqual("PageUp", KeyboardCode.PageUp.KeyName);
            Assert.AreEqual("←", KeyboardCode.Left.KeyName);
            Assert.AreEqual("→", KeyboardCode.Right.KeyName);
            Assert.AreEqual("END", KeyboardCode.End.KeyName);
            Assert.AreEqual("↓", KeyboardCode.Down.KeyName);
            Assert.AreEqual("PageDown", KeyboardCode.PageDown.KeyName);
            Assert.AreEqual("DEL", KeyboardCode.Del.KeyName);
        }

        #endregion

        #region Methods

        [TestCase(99, false)]
        [TestCase(100, true)]
        [TestCase(355, true)]
        [TestCase(356, false)]
        public static void IsKeyCodeTest(int value, bool expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => KeyboardCode.IsKeyCode(value),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #region GetKeyName

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { KeyboardCode.Esc.KeyCode, KeyboardCode.Esc.KeyName },
            new object[] { KeyboardCode.One.KeyCode, KeyboardCode.One.KeyName },
            new object[] { KeyboardCode.Two.KeyCode, KeyboardCode.Two.KeyName },
            new object[] { KeyboardCode.Three.KeyCode, KeyboardCode.Three.KeyName },
            new object[] { KeyboardCode.Four.KeyCode, KeyboardCode.Four.KeyName },
            new object[] { KeyboardCode.Five.KeyCode, KeyboardCode.Five.KeyName },
            new object[] { KeyboardCode.Six.KeyCode, KeyboardCode.Six.KeyName },
            new object[] { KeyboardCode.Seven.KeyCode, KeyboardCode.Seven.KeyName },
            new object[] { KeyboardCode.Eight.KeyCode, KeyboardCode.Eight.KeyName },
            new object[] { KeyboardCode.Nine.KeyCode, KeyboardCode.Nine.KeyName },
            new object[] { KeyboardCode.Zero.KeyCode, KeyboardCode.Zero.KeyName },
            new object[] { KeyboardCode.Hyphen.KeyCode, KeyboardCode.Hyphen.KeyName },
            new object[] { KeyboardCode.BackSpace.KeyCode, KeyboardCode.BackSpace.KeyName },
            new object[] { KeyboardCode.Tab.KeyCode, KeyboardCode.Tab.KeyName },
            new object[] { KeyboardCode.Q.KeyCode, KeyboardCode.Q.KeyName },
            new object[] { KeyboardCode.W.KeyCode, KeyboardCode.W.KeyName },
            new object[] { KeyboardCode.E.KeyCode, KeyboardCode.E.KeyName },
            new object[] { KeyboardCode.R.KeyCode, KeyboardCode.R.KeyName },
            new object[] { KeyboardCode.T.KeyCode, KeyboardCode.T.KeyName },
            new object[] { KeyboardCode.Y.KeyCode, KeyboardCode.Y.KeyName },
            new object[] { KeyboardCode.U.KeyCode, KeyboardCode.U.KeyName },
            new object[] { KeyboardCode.I.KeyCode, KeyboardCode.I.KeyName },
            new object[] { KeyboardCode.O.KeyCode, KeyboardCode.O.KeyName },
            new object[] { KeyboardCode.P.KeyCode, KeyboardCode.P.KeyName },
            new object[] { KeyboardCode.LeftBracket.KeyCode, KeyboardCode.LeftBracket.KeyName },
            new object[] { KeyboardCode.RightBracket.KeyCode, KeyboardCode.RightBracket.KeyName },
            new object[] { KeyboardCode.Enter.KeyCode, KeyboardCode.Enter.KeyName },
            new object[] { KeyboardCode.LeftCtrl.KeyCode, KeyboardCode.LeftCtrl.KeyName },
            new object[] { KeyboardCode.A.KeyCode, KeyboardCode.A.KeyName },
            new object[] { KeyboardCode.S.KeyCode, KeyboardCode.S.KeyName },
            new object[] { KeyboardCode.D.KeyCode, KeyboardCode.D.KeyName },
            new object[] { KeyboardCode.F.KeyCode, KeyboardCode.F.KeyName },
            new object[] { KeyboardCode.G.KeyCode, KeyboardCode.G.KeyName },
            new object[] { KeyboardCode.H.KeyCode, KeyboardCode.H.KeyName },
            new object[] { KeyboardCode.J.KeyCode, KeyboardCode.J.KeyName },
            new object[] { KeyboardCode.K.KeyCode, KeyboardCode.K.KeyName },
            new object[] { KeyboardCode.L.KeyCode, KeyboardCode.L.KeyName },
            new object[] { KeyboardCode.Semicolon.KeyCode, KeyboardCode.Semicolon.KeyName },
            new object[] { KeyboardCode.LeftShift.KeyCode, KeyboardCode.LeftShift.KeyName },
            new object[] { KeyboardCode.BackSlash.KeyCode, KeyboardCode.BackSlash.KeyName },
            new object[] { KeyboardCode.Z.KeyCode, KeyboardCode.Z.KeyName },
            new object[] { KeyboardCode.X.KeyCode, KeyboardCode.X.KeyName },
            new object[] { KeyboardCode.C.KeyCode, KeyboardCode.C.KeyName },
            new object[] { KeyboardCode.V.KeyCode, KeyboardCode.V.KeyName },
            new object[] { KeyboardCode.B.KeyCode, KeyboardCode.B.KeyName },
            new object[] { KeyboardCode.N.KeyCode, KeyboardCode.N.KeyName },
            new object[] { KeyboardCode.M.KeyCode, KeyboardCode.M.KeyName },
            new object[] { KeyboardCode.Comma.KeyCode, KeyboardCode.Comma.KeyName },
            new object[] { KeyboardCode.Period.KeyCode, KeyboardCode.Period.KeyName },
            new object[] { KeyboardCode.Slash.KeyCode, KeyboardCode.Slash.KeyName },
            new object[] { KeyboardCode.RightShift.KeyCode, KeyboardCode.RightShift.KeyName },
            new object[] { KeyboardCode.NumericKeypadAsterisk.KeyCode, KeyboardCode.NumericKeypadAsterisk.KeyName },
            new object[] { KeyboardCode.LeftAlt.KeyCode, KeyboardCode.LeftAlt.KeyName },
            new object[] { KeyboardCode.Space.KeyCode, KeyboardCode.Space.KeyName },
            new object[] { KeyboardCode.Caps.KeyCode, KeyboardCode.Caps.KeyName },
            new object[] { KeyboardCode.F1.KeyCode, KeyboardCode.F1.KeyName },
            new object[] { KeyboardCode.F2.KeyCode, KeyboardCode.F2.KeyName },
            new object[] { KeyboardCode.F3.KeyCode, KeyboardCode.F3.KeyName },
            new object[] { KeyboardCode.F4.KeyCode, KeyboardCode.F4.KeyName },
            new object[] { KeyboardCode.F5.KeyCode, KeyboardCode.F5.KeyName },
            new object[] { KeyboardCode.F6.KeyCode, KeyboardCode.F6.KeyName },
            new object[] { KeyboardCode.F7.KeyCode, KeyboardCode.F7.KeyName },
            new object[] { KeyboardCode.F8.KeyCode, KeyboardCode.F8.KeyName },
            new object[] { KeyboardCode.F9.KeyCode, KeyboardCode.F9.KeyName },
            new object[] { KeyboardCode.F10.KeyCode, KeyboardCode.F10.KeyName },
            new object[] { KeyboardCode.Scroll.KeyCode, KeyboardCode.Scroll.KeyName },
            new object[] { KeyboardCode.NumericKeypadSeven.KeyCode, KeyboardCode.NumericKeypadSeven.KeyName },
            new object[] { KeyboardCode.NumericKeypadEight.KeyCode, KeyboardCode.NumericKeypadEight.KeyName },
            new object[] { KeyboardCode.NumericKeypadNine.KeyCode, KeyboardCode.NumericKeypadNine.KeyName },
            new object[] { KeyboardCode.NumericKeypadHyphen.KeyCode, KeyboardCode.NumericKeypadHyphen.KeyName },
            new object[] { KeyboardCode.NumericKeypadFour.KeyCode, KeyboardCode.NumericKeypadFour.KeyName },
            new object[] { KeyboardCode.NumericKeypadFive.KeyCode, KeyboardCode.NumericKeypadFive.KeyName },
            new object[] { KeyboardCode.NumericKeypadSix.KeyCode, KeyboardCode.NumericKeypadSix.KeyName },
            new object[] { KeyboardCode.NumericKeypadPlus.KeyCode, KeyboardCode.NumericKeypadPlus.KeyName },
            new object[] { KeyboardCode.NumericKeypadOne.KeyCode, KeyboardCode.NumericKeypadOne.KeyName },
            new object[] { KeyboardCode.NumericKeypadTwo.KeyCode, KeyboardCode.NumericKeypadTwo.KeyName },
            new object[] { KeyboardCode.NumericKeypadThree.KeyCode, KeyboardCode.NumericKeypadThree.KeyName },
            new object[] { KeyboardCode.NumericKeypadZero.KeyCode, KeyboardCode.NumericKeypadZero.KeyName },
            new object[] { KeyboardCode.NumericKeypadPeriod.KeyCode, KeyboardCode.NumericKeypadPeriod.KeyName },
            new object[] { KeyboardCode.F11.KeyCode, KeyboardCode.F11.KeyName },
            new object[] { KeyboardCode.F12.KeyCode, KeyboardCode.F12.KeyName },
            new object[] { KeyboardCode.KanaToggle.KeyCode, KeyboardCode.KanaToggle.KeyName },
            new object[] { KeyboardCode.Henkan.KeyCode, KeyboardCode.Henkan.KeyName },
            new object[] { KeyboardCode.Muhenkan.KeyCode, KeyboardCode.Muhenkan.KeyName },
            new object[] { KeyboardCode.Yen.KeyCode, KeyboardCode.Yen.KeyName },
            new object[] { KeyboardCode.Caret.KeyCode, KeyboardCode.Caret.KeyName },
            new object[] { KeyboardCode.AtSign.KeyCode, KeyboardCode.AtSign.KeyName },
            new object[] { KeyboardCode.Colon.KeyCode, KeyboardCode.Colon.KeyName },
            new object[] { KeyboardCode.Kanji.KeyCode, KeyboardCode.Kanji.KeyName },
            new object[] { KeyboardCode.RightCtrl.KeyCode, KeyboardCode.RightCtrl.KeyName },
            new object[] { KeyboardCode.NumericKeypadSlash.KeyCode, KeyboardCode.NumericKeypadSlash.KeyName },
            new object[] { KeyboardCode.PrintScreen.KeyCode, KeyboardCode.PrintScreen.KeyName },
            new object[] { KeyboardCode.RightAlt.KeyCode, KeyboardCode.RightAlt.KeyName },
            new object[] { KeyboardCode.Pause.KeyCode, KeyboardCode.Pause.KeyName },
            new object[] { KeyboardCode.Home.KeyCode, KeyboardCode.Home.KeyName },
            new object[] { KeyboardCode.Up.KeyCode, KeyboardCode.Up.KeyName },
            new object[] { KeyboardCode.PageUp.KeyCode, KeyboardCode.PageUp.KeyName },
            new object[] { KeyboardCode.Left.KeyCode, KeyboardCode.Left.KeyName },
            new object[] { KeyboardCode.Right.KeyCode, KeyboardCode.Right.KeyName },
            new object[] { KeyboardCode.End.KeyCode, KeyboardCode.End.KeyName },
            new object[] { KeyboardCode.Down.KeyCode, KeyboardCode.Down.KeyName },
            new object[] { KeyboardCode.PageDown.KeyCode, KeyboardCode.PageDown.KeyName },
            new object[] { KeyboardCode.Del.KeyCode, KeyboardCode.Del.KeyName },
        };

        /// <summary>
        ///     KeyCode から KeyName が正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void GetKeyNameTest_Success_DefinedKeyCode(int keyCode, string expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => KeyboardCode.GetKeyName(keyCode),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     keyCode が定義されていない値の場合、
        ///     "非対応" が返却されること。
        /// </summary>
        [Test]
        public static void GetKeyNameTest_Success_UndefinedKeyCode()
        {
            const int keyCode = 200;
            const string expected = "非対応";
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => KeyboardCode.GetKeyName(keyCode),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #endregion
    }
}
