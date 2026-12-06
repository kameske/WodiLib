using System;
using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event
{
    [TestFixture]
    public class ThisEventVariableAddressMapperTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region ConvertCalledEventVariableAddress

        private static readonly object[] ConvertCalledEventVariableAddressTestCaseSource =
        {
            // [owner, target, expected]
            new object[]
            {
                TargetAddressOwner.MapEvent.Id, new CalledEventVariableAddress(1100003),
                new ThisMapEventVariableAddress(1100003),
            },
            new object[]
            {
                TargetAddressOwner.MapEvent.Id, new CalledEventVariableAddress(1600005),
                new ThisMapEventVariableAddress(1100005),
            },
            new object[]
            {
                TargetAddressOwner.CommonEvent.Id, new CalledEventVariableAddress(1100009),
                new ThisCommonEventVariableAddress(1600009),
            },
            new object[]
            {
                TargetAddressOwner.CommonEvent.Id, new CalledEventVariableAddress(1600007),
                new ThisCommonEventVariableAddress(1600007),
            },
        };


        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [TestCaseSource(nameof(ConvertCalledEventVariableAddressTestCaseSource))]
        public static void ConvertCalledEventVariableAddressTest_Success(
            string ownerId,
            CalledEventVariableAddress target,
            VariableAddress expected
        )
        {
            var owner = TargetAddressOwner.FromId(ownerId);

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ThisEventVariableAddressMapper.ConvertCalledEventVariableAddress(owner, target),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 owner, target が null のとき、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [TestCase("owner")]
        [TestCase("target")]
        public static void ConvertCalledEventVariableAddressTest_Failure_ArgumentNullException(string nullArgName)
        {
            var owner = nullArgName == "owner"
                ? null!
                : TargetAddressOwner.CommonEvent;
            var target = nullArgName == "target"
                ? null!
                : new CalledEventVariableAddress(1100000);

            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => ThisEventVariableAddressMapper.ConvertCalledEventVariableAddress(owner, target),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion
    }
}
