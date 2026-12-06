using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event
{
    [TestFixture]
    public class CalledEventVariableAddressTest : TestFixtureBase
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
        [TestCase(1100000)]
        [TestCase(1100009)]
        [TestCase(1600000)]
        [TestCase(1600009)]
        public static void ConstructorIntTest_Success(int value)
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new CalledEventVariableAddress(value),
                instanceVerifier: new ValueVerifier<CalledEventVariableAddress>(instance =>
                    {
                        // インスタンスが意図したとおり作成されること
                        Assert.AreEqual(instance.RawValue, value);
                    }
                )
            );
        }

        /// <summary>
        ///     引数に許容範囲外の値を指定した場合、
        ///     ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [TestCase(1099999)]
        [TestCase(1100010)]
        [TestCase(1599999)]
        [TestCase(1600010)]
        public static void ConstructorIntTest_Failure_OutOfRange(int value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CalledEventVariableAddress(value),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Cast

        #region From

        /// <summary>
        ///     int から CalledEventVariableAddress に暗黙的型変換できること。
        /// </summary>
        [TestCase(1100000)]
        [TestCase(1100009)]
        [TestCase(1600000)]
        [TestCase(1600009)]
        public static void CastIntToCalledEventVariableAddressTest_Success(int value)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => value,
                resultValueVerifier: ValueVerifier<CalledEventVariableAddress>.AreEquals(value)
            );
        }

        /// <summary>
        ///     許容範囲外の値から CalledEventVariableAddress に暗黙的型変換した場合、
        ///     ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [TestCase(1099999)]
        [TestCase(1100010)]
        [TestCase(1599999)]
        [TestCase(1600010)]
        public static void CastIntToCalledEventVariableAddressTest_Failure_OutOfRange(int value)
        {
            staticFunctionTestHelper.StaticFuncFailure<CalledEventVariableAddress>(
                execFunc: () => value,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region To

        /// <summary>
        ///     CalledEventVariableAddress から int に暗黙的型変換できること。
        /// </summary>
        [TestCase(1100000)]
        [TestCase(1100009)]
        [TestCase(1600000)]
        [TestCase(1600009)]
        public static void CastCalledEventVariableAddressToIntTest_Success(int value)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => new CalledEventVariableAddress(value),
                resultValueVerifier: ValueVerifier<int>.AreEquals(value)
            );
        }

        #endregion

        #endregion

        #region Operation

        #region Equal / Equals(Method)

        /// <summary>
        ///     等価比較演算 == が意図した値を返すこと。
        /// </summary>
        [TestCase(1100000, 1100000, true)]
        [TestCase(1100000, 1600000, false)]
        public static void OperatorEqualTest(int left, int right, bool expected)
        {
            var leftValue = (CalledEventVariableAddress)left;
            var rightValue = (CalledEventVariableAddress)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue == rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     等価比較演算 != が意図した値を返すこと。
        /// </summary>
        [TestCase(1100000, 1100000, false)]
        [TestCase(1100000, 1600000, true)]
        public static void OperatorNotEqualTest(int left, int right, bool expected)
        {
            var leftValue = (CalledEventVariableAddress)left;
            var rightValue = (CalledEventVariableAddress)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue != rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCase(1100000, 1100000, true)]
        [TestCase(1100000, 1600000, false)]
        public static void OperatorEqualsTest(int left, int right, bool expected)
        {
            var leftValue = (CalledEventVariableAddress)left;
            var rightValue = (CalledEventVariableAddress)right;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: leftValue,
                execFunc: target => target.Equals(rightValue),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCase(1100000, 1100000, true)]
        [TestCase(1100000, 1600000, false)]
        [TestCase(1100009, null, false)]
        public static void EqualsTest_CalledEventVariableAddress(int left, int? right, bool expected)
        {
            var leftValue = (CalledEventVariableAddress)left;
            var rightValue = (CalledEventVariableAddress?)right;

            equalsTestHelper.Equals(
                leftValue,
                rightValue,
                expected
            );
        }

        private static readonly object?[][] EqualsObjectTestCaseSource =
        {
            // [left, right, expected]
            new object?[] { 1100000, new CalledEventVariableAddress(1100000), true },
            new object?[] { 1100000, new CalledEventVariableAddress(1600000), false },
            new object?[] { 1100000, 1100000, false },
            new object?[] { 1100000, "1100000", false },
            new object?[] { 1100000, null, false },
        };

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCaseSource(nameof(EqualsObjectTestCaseSource))]
        public static void EqualsTest_Object(int left, object? right, bool expected)
        {
            var leftValue = (CalledEventVariableAddress)left;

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
