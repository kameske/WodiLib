using System;
using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Helper
{
    [TestFixture]
    public class TargetAddressOwnerConvertVariableAddressHelperTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region ConvertVariableAddress

        private static readonly (TargetAddressOwner owner, CalledEventVariableAddress target, VariableAddress expected)
            []
            ConvertVariableAddressTest_Success_TestPattern =
            {
                (
                    // このマップイベント変数 → マップイベント変数への変換
                    TargetAddressOwner.MapEvent,
                    new CalledEventVariableAddress(1100000),
                    new ThisMapEventVariableAddress(1100000)
                ),
                (
                    // このマップイベント変数 → コモンイベント変数への変換
                    TargetAddressOwner.CommonEvent,
                    new CalledEventVariableAddress(1100005),
                    new ThisCommonEventVariableAddress(1600005)
                ),
                (
                    // このコモンイベント変数 → マップイベント変数への変換
                    TargetAddressOwner.MapEvent,
                    new CalledEventVariableAddress(1600000),
                    new ThisMapEventVariableAddress(1100000)
                ),
                (
                    // このコモンイベント変数 → コモンイベント変数への変換
                    TargetAddressOwner.CommonEvent,
                    new CalledEventVariableAddress(1600005),
                    new ThisCommonEventVariableAddress(1600005)
                ),
            };

        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [TestCase(0)]
        [TestCase(1)]
        public static void ConvertVariableAddressTest_Success(int patternIndex)
        {
            var (owner, target, expected) = ConvertVariableAddressTest_Success_TestPattern[patternIndex];
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => owner.ConvertVariableAddress(target),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 owner, target が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        /// <param name="nullArgName"></param>
        [TestCase("owner")]
        [TestCase("target")]
        public static void ConvertVariableAddressTest_Failure_NullArgs(string nullArgName)
        {
            var owner = nullArgName == "owner"
                ? null!
                : TargetAddressOwner.CommonEvent;
            var target = nullArgName == "target"
                ? null!
                : new CalledEventVariableAddress(1100000);

            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => owner.ConvertVariableAddress(target),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion
    }
}
