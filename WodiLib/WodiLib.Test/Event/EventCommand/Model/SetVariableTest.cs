using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SetVariableTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region LeftSide

        /// <summary>
        ///     プロパティ LeftSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftSideGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = 1100001;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.LeftSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LeftSide = v,
                getter: x => x.LeftSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AssignmentOperator

        /// <summary>
        ///     プロパティ AssignmentOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = NumberAssignmentOperator.Addition;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.AssignmentOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AssignmentOperator = v,
                getter: x => x.AssignmentOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AssignmentOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new SetVariable();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NumberAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariable.AssignmentOperator))
                )
            );
        }

        #endregion

        #region RightSide1

        /// <summary>
        ///     プロパティ RightSide1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSide1GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = 1234;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.RightSide1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide1 = v,
                getter: x => x.RightSide1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CalculateOperator

        /// <summary>
        ///     プロパティ CalculateOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CalculateOperatorGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = CalculateOperator.Subtraction;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.CalculateOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CalculateOperator = v,
                getter: x => x.CalculateOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ CalculateOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void CalculateOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new SetVariable();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CalculateOperator)null!,
                setter: (x, v) => x.CalculateOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariable.CalculateOperator))
                )
            );
        }

        #endregion

        #region RightSide2

        /// <summary>
        ///     プロパティ RightSide2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSide2GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = 5678;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.RightSide2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide2 = v,
                getter: x => x.RightSide2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsRoundMillion

        /// <summary>
        ///     プロパティ IsRoundMillion の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsRoundMillionGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsRoundMillion),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsRoundMillion = v,
                getter: x => x.IsRoundMillion,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsCalcReal

        /// <summary>
        ///     プロパティ IsCalcReal の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsCalcRealGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsCalcReal),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsCalcReal = v,
                getter: x => x.IsCalcReal,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXLeft

        /// <summary>
        ///     プロパティ IsUseVariableXLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXLeftGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsUseVariableXLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXLeft = v,
                getter: x => x.IsUseVariableXLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNotReferRight1

        /// <summary>
        ///     プロパティ IsNotReferRight1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNotReferRight1GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsNotReferRight1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNotReferRight1 = v,
                getter: x => x.IsNotReferRight1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXRight1

        /// <summary>
        ///     プロパティ IsUseVariableXRight1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXRight1GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsUseVariableXRight1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXRight1 = v,
                getter: x => x.IsUseVariableXRight1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNotReferRight2

        /// <summary>
        ///     プロパティ IsNotReferRight2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNotReferRight2GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsNotReferRight2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNotReferRight2 = v,
                getter: x => x.IsNotReferRight2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXRight2

        /// <summary>
        ///     プロパティ IsUseVariableXRight2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXRight2GetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsUseVariableXRight2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXRight2 = v,
                getter: x => x.IsUseVariableXRight2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMultiTarget

        /// <summary>
        ///     プロパティ IsMultiTarget の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsMultiTargetGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region OperationSeqValue

        /// <summary>
        ///     プロパティ OperationSeqValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void OperationSeqValueGetAndSetTest_Success()
        {
            var instance = new SetVariable();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariable.OperationSeqValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.OperationSeqValue = v,
                getter: x => x.OperationSeqValue,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #endregion

        #endregion

        #region SettingsInterface

        /// <summary>
        ///     設定DTOインタフェースに意図したプロパティがすべて定義されていること。
        /// </summary>
        [Test]
        public static void SettingInterfacePropertyTest()
        {
            ISetVariableSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.LeftSide;
            _ = settings.AssignmentOperator;
            _ = settings.RightSide1;
            _ = settings.CalculateOperator;
            _ = settings.RightSide2;
            _ = settings.IsRoundMillion;
            _ = settings.IsCalcReal;
            _ = settings.IsUseVariableXLeft;
            _ = settings.IsNotReferRight1;
            _ = settings.IsUseVariableXRight1;
            _ = settings.IsNotReferRight2;
            _ = settings.IsUseVariableXRight2;
            _ = settings.IsMultiTarget;
            _ = settings.OperationSeqValue;
            Assert.Pass();
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     設定DTOに意図したプロパティがすべて実装されていること。
        /// </summary>
        [Test]
        public static void SettingsDtoPropertyTest()
        {
            var dto = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = dto.LeftSide;
            _ = dto.AssignmentOperator;
            _ = dto.RightSide1;
            _ = dto.CalculateOperator;
            _ = dto.RightSide2;
            _ = dto.IsRoundMillion;
            _ = dto.IsCalcReal;
            _ = dto.IsUseVariableXLeft;
            _ = dto.IsNotReferRight1;
            _ = dto.IsUseVariableXRight1;
            _ = dto.IsNotReferRight2;
            _ = dto.IsUseVariableXRight2;
            _ = dto.IsMultiTarget;
            _ = dto.OperationSeqValue;
            Assert.Pass();
        }

        #endregion

        #endregion

        #region Constructors

        #region NoParam

        /// <summary>
        ///     引数なしコンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_NoParam_Success()
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new SetVariable(),
                instanceVerifier: ValueVerifier<SetVariable>.AreItemEquals(new SetVariableSettings())
            );
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success()
        {
            var settings = CreateSettingsDto();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new SetVariable(settings),
                instanceVerifier: ValueVerifier<SetVariable>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISetVariableSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariable(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
            );
        }

        /// <summary>
        ///     設定DTOのプロパティに不適切な null 要素が指定されている場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(nameof(SetVariableSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariableSettings.CalculateOperator))]
        [TestCase(nameof(SetVariable.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariable(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region GetSafetyNumberVariable

        private static SetVariable CreateGetNumberWithMultiTargetTestInstance()
            => new(
                new SetVariableSettings
                {
                    LeftSide = 1100005,
                    AssignmentOperator = NumberAssignmentOperator.Addition,
                    RightSide1 = 100,
                    CalculateOperator = CalculateOperator.Subtraction,
                    RightSide2 = 200,
                    IsRoundMillion = true,
                    IsCalcReal = true,
                    IsUseVariableXLeft = true,
                    IsNotReferRight1 = true,
                    IsUseVariableXRight1 = true,
                    IsNotReferRight2 = true,
                    IsUseVariableXRight2 = true,
                    IsMultiTarget = true,
                    OperationSeqValue = 3,
                }
            );

        private static SetVariable CreateGetNumberDefaultTestInstance()
            => new(
                new SetVariableSettings
                {
                    LeftSide = 1100005,
                    AssignmentOperator = NumberAssignmentOperator.Addition,
                    RightSide1 = 100,
                    CalculateOperator = CalculateOperator.Subtraction,
                    RightSide2 = 200,
                    IsRoundMillion = true,
                    IsCalcReal = true,
                    IsUseVariableXLeft = true,
                    IsNotReferRight1 = true,
                    IsUseVariableXRight1 = true,
                    IsNotReferRight2 = true,
                    IsUseVariableXRight2 = true,
                    IsMultiTarget = false,
                    OperationSeqValue = 3,
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(121 /* EventCommandCode.SetVariable.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1100005)
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1100005)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(100)
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(100)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(200)
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(200)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(127 + 256 + 4096)
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(127 + 256 + 4096 + 65536)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     IsMultiTarget=ON の状態で、GetSafetyNumberVariable(5) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(6)]
        public static void GetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberWithMultiTargetTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SetVariable(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static SetVariable CreateSetNumberWithMultiTargetTestInstance()
            => new(
                new SetVariableSettings
                {
                    LeftSide = 1100005,
                    AssignmentOperator = NumberAssignmentOperator.Addition,
                    RightSide1 = 100,
                    CalculateOperator = CalculateOperator.Subtraction,
                    RightSide2 = 200,
                    IsRoundMillion = true,
                    IsCalcReal = true,
                    IsUseVariableXLeft = true,
                    IsNotReferRight1 = true,
                    IsUseVariableXRight1 = true,
                    IsNotReferRight2 = true,
                    IsUseVariableXRight2 = true,
                    IsMultiTarget = true,
                    OperationSeqValue = 3,
                }
            );

        private static SetVariable CreateSetNumberDefaultTestInstance()
            => new(
                new SetVariableSettings
                {
                    LeftSide = 1100005,
                    AssignmentOperator = NumberAssignmentOperator.Addition,
                    RightSide1 = 100,
                    CalculateOperator = CalculateOperator.Subtraction,
                    RightSide2 = 200,
                    IsRoundMillion = true,
                    IsCalcReal = true,
                    IsUseVariableXLeft = true,
                    IsNotReferRight1 = true,
                    IsUseVariableXRight1 = true,
                    IsNotReferRight2 = true,
                    IsUseVariableXRight2 = true,
                    IsMultiTarget = false,
                    OperationSeqValue = 3,
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1600010),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1600010, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1600010),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1600010, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 1234),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide1),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(1234, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 1234),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide1),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(1234, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 5678),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide2),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(5678, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 5678),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide2),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(5678, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(4) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 1),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsCalcReal),
                    nameof(instance.IsUseVariableXLeft),
                    nameof(instance.IsNotReferRight1),
                    nameof(instance.IsUseVariableXRight1),
                    nameof(instance.IsNotReferRight2),
                    nameof(instance.IsUseVariableXRight2),
                    nameof(instance.CalculateOperator),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Assign, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Addition, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(false, target.IsCalcReal);
                        Assert.AreEqual(false, target.IsUseVariableXLeft);
                        Assert.AreEqual(false, target.IsNotReferRight1);
                        Assert.AreEqual(false, target.IsUseVariableXRight1);
                        Assert.AreEqual(false, target.IsNotReferRight2);
                        Assert.AreEqual(false, target.IsUseVariableXRight2);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、SetSafetyNumberVariable(4) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 65536),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsCalcReal),
                    nameof(instance.IsUseVariableXLeft),
                    nameof(instance.IsNotReferRight1),
                    nameof(instance.IsUseVariableXRight1),
                    nameof(instance.IsNotReferRight2),
                    nameof(instance.IsUseVariableXRight2),
                    nameof(instance.CalculateOperator),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Assign, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Addition, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(false, target.IsCalcReal);
                        Assert.AreEqual(false, target.IsUseVariableXLeft);
                        Assert.AreEqual(false, target.IsNotReferRight1);
                        Assert.AreEqual(false, target.IsUseVariableXRight1);
                        Assert.AreEqual(false, target.IsNotReferRight2);
                        Assert.AreEqual(false, target.IsUseVariableXRight2);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(3, target.OperationSeqValue);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     IsMultiTarget=ON の状態で、SetSafetyNumberVariable(5) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 7),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.OperationSeqValue),
                },
                instanceVerifier: new ValueVerifier<SetVariable>(target =>
                    {
                        Assert.AreEqual(1100005, target.LeftSide);
                        Assert.AreEqual(NumberAssignmentOperator.Addition, target.AssignmentOperator);
                        Assert.AreEqual(100, target.RightSide1);
                        Assert.AreEqual(CalculateOperator.Subtraction, target.CalculateOperator);
                        Assert.AreEqual(200, target.RightSide2);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(7, target.OperationSeqValue);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberDefaultTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     IsMultiTarget=ON の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(6)]
        public static void SetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithMultiTargetTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetVariable(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region OutputVersionWarningLogIfNeed

        // TODO: OutputVersionWarningLogIfNeed のテスト

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            ISetVariableSettings right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと同じ値を持つ設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_EqualityObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            ISetVariableSettings right = CreateSettingsDto();
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     null と比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_NullObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            ISetVariableSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SetVariableSettings.LeftSide))]
        [TestCase(nameof(SetVariableSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariableSettings.RightSide1))]
        [TestCase(nameof(SetVariableSettings.CalculateOperator))]
        [TestCase(nameof(SetVariableSettings.RightSide2))]
        [TestCase(nameof(SetVariableSettings.IsRoundMillion))]
        [TestCase(nameof(SetVariableSettings.IsCalcReal))]
        [TestCase(nameof(SetVariableSettings.IsUseVariableXLeft))]
        [TestCase(nameof(SetVariableSettings.IsNotReferRight1))]
        [TestCase(nameof(SetVariableSettings.IsUseVariableXRight1))]
        [TestCase(nameof(SetVariableSettings.IsNotReferRight2))]
        [TestCase(nameof(SetVariableSettings.IsUseVariableXRight2))]
        [TestCase(nameof(SetVariableSettings.IsMultiTarget))]
        [TestCase(nameof(SetVariableSettings.OperationSeqValue))]
        [TestCase(nameof(SetVariable.Indent))]
        [TestCase(nameof(SetVariable.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SetVariable(CreateSettingsDto());
            ISetVariableSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #region IEventCommand

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_True_SameObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            IEventCommand right = new Blank();
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     null と比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_NullObject()
        {
            var left = new SetVariable(CreateSettingsDto());
            IEventCommand? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #endregion

        #region DeepClone

        /// <summary>
        ///     ディープコピーがコピー元と同一値であること。
        /// </summary>
        [Test]
        public static void DeepCloneTest()
        {
            var instance = new SetVariable(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region テスト用Settings作成

        /// <summary>
        ///     設定DTO作成
        /// </summary>
        /// <param name="nullProperty">
        ///     null を設定するプロパティ名。<br/>
        ///     null の場合いずれのプロパティにも null を設定しない。
        /// </param>
        /// <param name="replaceProperty">
        ///     この引数で指定したプロパティは、指定しなかった場合とは違う値を設定する。
        /// </param>
        /// <returns></returns>
        private static SetVariableSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SetVariableSettings
            {
                LeftSide = replaceProperty != nameof(SetVariableSettings.LeftSide)
                    ? 1100001
                    : 1600010,
                AssignmentOperator = (nullProperty == nameof(SetVariableSettings.AssignmentOperator), replaceProperty == nameof(SetVariableSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NumberAssignmentOperator.Addition,
                    (  false, true ) => NumberAssignmentOperator.Subtraction,
                    (  true,  _    ) => null!,
                },
                RightSide1 = replaceProperty != nameof(SetVariableSettings.RightSide1)
                    ? 100
                    : 101,
                CalculateOperator = (nullProperty == nameof(SetVariableSettings.CalculateOperator), replaceProperty == nameof(SetVariableSettings.CalculateOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => CalculateOperator.Subtraction,
                    (  false, true ) => CalculateOperator.Multiplication,
                    (  true,  _    ) => null!,
                },
                RightSide2 = replaceProperty != nameof(SetVariableSettings.RightSide2)
                    ? 200
                    : 201,
                IsRoundMillion = replaceProperty != nameof(SetVariableSettings.IsRoundMillion)
                    ? true
                    : false,
                IsCalcReal = replaceProperty != nameof(SetVariableSettings.IsCalcReal)
                    ? true
                    : false,
                IsUseVariableXLeft = replaceProperty != nameof(SetVariableSettings.IsUseVariableXLeft)
                    ? true
                    : false,
                IsNotReferRight1 = replaceProperty != nameof(SetVariableSettings.IsNotReferRight1)
                    ? true
                    : false,
                IsUseVariableXRight1 = replaceProperty != nameof(SetVariableSettings.IsUseVariableXRight1)
                    ? true
                    : false,
                IsNotReferRight2 = replaceProperty != nameof(SetVariableSettings.IsNotReferRight2)
                    ? true
                    : false,
                IsUseVariableXRight2 = replaceProperty != nameof(SetVariableSettings.IsUseVariableXRight2)
                    ? true
                    : false,
                IsMultiTarget = replaceProperty != nameof(SetVariableSettings.IsMultiTarget)
                    ? true
                    : false,
                OperationSeqValue = replaceProperty != nameof(SetVariableSettings.OperationSeqValue)
                    ? 3
                    : 4,
                Indent = replaceProperty != nameof(SetVariableSettings.Indent)
                    ? 1
                    : 2,
                ExpansionString = (nullProperty == nameof(SetVariableSettings.ExpansionString), replaceProperty == nameof(SetVariableSettings.ExpansionString)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "拡張文字列",
                    (  false, true ) => "ExpansionString",
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}
