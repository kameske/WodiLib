using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event
{
    [TestFixture]
    public class CharaMoveCommandValueTest : TestFixtureBase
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
        [TestCase(-2000000000)]
        [TestCase(2000000000)]
        public static void ConstructorIntTest_Success(int value)
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new CharaMoveCommandValue(value),
                instanceVerifier: new ValueVerifier<CharaMoveCommandValue>(instance =>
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
        [TestCase(-2000000001)]
        [TestCase(2000000001)]
        public static void ConstructorIntTest_Failure_OutOfRange(int value)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaMoveCommandValue(value),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Cast

        #region From

        /// <summary>
        ///     int から CharaMoveCommandValue に暗黙的型変換できること。
        /// </summary>
        [TestCase(-2000000000)]
        [TestCase(2000000000)]
        public static void CastIntToCharaMoveCommandValueTest_Success(int value)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => value,
                resultValueVerifier: new ValueVerifier<CharaMoveCommandValue>(actual =>
                    {
                        Assert.AreEqual(actual.RawValue, value);
                    }
                )
            );
        }

        /// <summary>
        ///     許容範囲外の値から CharaMoveCommandValue に暗黙的型変換した場合、
        ///     ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [TestCase(-2000000001)]
        [TestCase(2000000001)]
        public static void CastIntToCharaMoveCommandValueTest_Failure_OutOfRange(int value)
        {
            staticFunctionTestHelper.StaticFuncFailure<CharaMoveCommandValue>(
                execFunc: () => value,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region To

        /// <summary>
        ///     CharaMoveCommandValue から int に暗黙的型変換できること。
        /// </summary>
        [TestCase(-2000000000)]
        [TestCase(2000000000)]
        public static void CastCharaMoveCommandValueToIntTest_Success(int value)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => new CharaMoveCommandValue(value),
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
        [TestCase(-2000000000, -2000000000, true)]
        [TestCase(-2000000000, 2000000000, false)]
        public static void OperatorEqualTest(int left, int right, bool expected)
        {
            var leftValue = (CharaMoveCommandValue)left;
            var rightValue = (CharaMoveCommandValue)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue == rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     等価比較演算 != が意図した値を返すこと。
        /// </summary>
        [TestCase(-2000000000, -2000000000, false)]
        [TestCase(-2000000000, 2000000000, true)]
        public static void OperatorNotEqualTest(int left, int right, bool expected)
        {
            var leftValue = (CharaMoveCommandValue)left;
            var rightValue = (CharaMoveCommandValue)right;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => leftValue != rightValue,
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     Equals メソッドが意図した値を返すこと。
        /// </summary>
        [TestCase(-2000000000, -2000000000, true)]
        [TestCase(-2000000000, 2000000000, false)]
        public static void OperatorEqualsTest(int left, int right, bool expected)
        {
            var leftValue = (CharaMoveCommandValue)left;
            var rightValue = (CharaMoveCommandValue)right;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: leftValue,
                execFunc: target => target.Equals(rightValue),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #endregion
    }
}
