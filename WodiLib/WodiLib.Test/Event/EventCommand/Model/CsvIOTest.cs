using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class CsvIOTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region DatabaseKind

        /// <summary>
        ///     プロパティ DatabaseKind の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DatabaseKindGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = DatabaseKind.System;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.DatabaseKind),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DatabaseKind = v,
                getter: x => x.DatabaseKind,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ DatabaseKind に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DatabaseKindSetTest_Failure_PropertyNullException()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (DatabaseKind)null!,
                setter: (x, v) => x.DatabaseKind = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CsvIO.DatabaseKind))
                )
            );
        }

        #endregion

        #region TypeId

        /// <summary>
        ///     番号指定のとき、プロパティ TypeId の取得・編集に成功し、文字列は捨てられること。
        /// </summary>
        [Test]
        public static void TypeIdGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            IntOrStr setItem = new(3, "DB3");

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.TypeId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TypeId = v,
                getter: x => x.TypeId,
                getValueVerifier: ValueVerifier.AreEquals(new IntOrStr(3))
            );
        }

        /// <summary>
        ///     名前指定のとき、プロパティ TypeId の取得・編集に成功し、数値と文字列を保持すること。
        /// </summary>
        [Test]
        public static void TypeIdGetAndSetTest_Success_UseStr()
        {
            var instance = new CsvIO(new CsvIOSettings { TypeId = "DB30", IsTypeIdUseStr = true });
            IntOrStr setItem = new(3, "DB3");

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.TypeId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TypeId = v,
                getter: x => x.TypeId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     名前指定のとき、プロパティ TypeId に文字列だけを設定すると、数値は維持されること。
        /// </summary>
        [Test]
        public static void TypeIdGetAndSetTest_Success_UseStr_StringOnly()
        {
            var instance = new CsvIO(new CsvIOSettings { TypeId = new IntOrStr(3, "DB30"), IsTypeIdUseStr = true });
            IntOrStr setItem = "DB3";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.TypeId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TypeId = v,
                getter: x => x.TypeId,
                getValueVerifier: ValueVerifier.AreEquals(new IntOrStr(3, "DB3"))
            );
        }

        /// <summary>
        ///     番号指定のとき、プロパティ TypeId に数値を含まない値を設定した場合、
        ///     PropertyException が発生すること。
        /// </summary>
        [Test]
        public static void TypeIdSetTest_Failure_StringOnly()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: new IntOrStr("DB3"),
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(PropertyException))
            );
        }

        /// <summary>
        ///     プロパティ TypeId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void TypeIdSetTest_Failure_PropertyNullException()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CsvIO.TypeId))
                )
            );
        }

        #endregion

        #region DataId

        /// <summary>
        ///     番号指定のとき、プロパティ DataId の取得・編集に成功し、文字列は捨てられること。
        /// </summary>
        [Test]
        public static void DataIdGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            IntOrStr setItem = new(77, "データ77");

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.DataId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataId = v,
                getter: x => x.DataId,
                getValueVerifier: ValueVerifier.AreEquals(new IntOrStr(77))
            );
        }

        /// <summary>
        ///     名前指定のとき、プロパティ DataId の取得・編集に成功し、数値と文字列を保持すること。
        /// </summary>
        [Test]
        public static void DataIdGetAndSetTest_Success_UseStr()
        {
            var instance = new CsvIO(new CsvIOSettings { DataId = "データ770", IsDataIdUseStr = true });
            IntOrStr setItem = new(77, "データ77");

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.DataId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataId = v,
                getter: x => x.DataId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     名前指定のとき、プロパティ DataId に文字列だけを設定すると、数値は維持されること。
        /// </summary>
        [Test]
        public static void DataIdGetAndSetTest_Success_UseStr_StringOnly()
        {
            var instance = new CsvIO(new CsvIOSettings { DataId = new IntOrStr(77, "データ770"), IsDataIdUseStr = true });
            IntOrStr setItem = "データ77";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.DataId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataId = v,
                getter: x => x.DataId,
                getValueVerifier: ValueVerifier.AreEquals(new IntOrStr(77, "データ77"))
            );
        }

        /// <summary>
        ///     番号指定のとき、プロパティ DataId に数値を含まない値を設定した場合、
        ///     PropertyException が発生すること。
        /// </summary>
        [Test]
        public static void DataIdSetTest_Failure_StringOnly()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: new IntOrStr("データ77"),
                setter: (x, v) => x.DataId = v,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(PropertyException))
            );
        }

        /// <summary>
        ///     プロパティ DataId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DataIdSetTest_Failure_PropertyNullException()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.DataId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CsvIO.DataId))
                )
            );
        }

        #endregion

        #region FieldNumber

        /// <summary>
        ///     プロパティ FieldNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FieldNumberGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.FieldNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FieldNumber = v,
                getter: x => x.FieldNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Mode

        /// <summary>
        ///     プロパティ Mode の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ModeGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = CsvIOMode.Output;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.Mode),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Mode = v,
                getter: x => x.Mode,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Mode に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ModeSetTest_Failure_PropertyNullException()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CsvIOMode)null!,
                setter: (x, v) => x.Mode = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CsvIO.Mode))
                )
            );
        }

        #endregion

        #region FileName

        /// <summary>
        ///     プロパティ FileName の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FileNameGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = "output.txt";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.FileName),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FileName = v,
                getter: x => x.FileName,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ FileName に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void FileNameSetTest_Failure_PropertyNullException()
        {
            var instance = new CsvIO();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.FileName = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CsvIO.FileName))
                )
            );
        }

        #endregion

        #region IsTypeIdUseStr

        /// <summary>
        ///     プロパティ IsTypeIdUseStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsTypeIdUseStrGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.IsTypeIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTypeIdUseStr = v,
                getter: x => x.IsTypeIdUseStr,
                expectedNotifyProperties: new[] { nameof(CsvIO.TypeId) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ IsTypeIdUseStr を false から true に変更すると、TypeId の数値を維持して名前が空文字になること。
        /// </summary>
        [Test]
        public static void IsTypeIdUseStrSetTest_Success_FalseToTrue()
        {
            var instance = new CsvIO(new CsvIOSettings { TypeId = 3 });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsTypeIdUseStr = true,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                    }
                )
            );
        }

        /// <summary>
        ///     プロパティ IsTypeIdUseStr を true から false に変更すると、TypeId の文字列が捨てられること。
        /// </summary>
        [Test]
        public static void IsTypeIdUseStrSetTest_Success_TrueToFalse()
        {
            var instance = new CsvIO(new CsvIOSettings { TypeId = new IntOrStr(3, "DB3"), IsTypeIdUseStr = true });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsTypeIdUseStr = false,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                    }
                )
            );
        }

        #endregion

        #region IsDataIdUseStr

        /// <summary>
        ///     プロパティ IsDataIdUseStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsDataIdUseStrGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.IsDataIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsDataIdUseStr = v,
                getter: x => x.IsDataIdUseStr,
                expectedNotifyProperties: new[] { nameof(CsvIO.DataId) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ IsDataIdUseStr を false から true に変更すると、DataId の数値を維持して名前が空文字になること。
        /// </summary>
        [Test]
        public static void IsDataIdUseStrSetTest_Success_FalseToTrue()
        {
            var instance = new CsvIO(new CsvIOSettings { DataId = 77 });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsDataIdUseStr = true,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(77, ""), target.DataId);
                    }
                )
            );
        }

        /// <summary>
        ///     プロパティ IsDataIdUseStr を true から false に変更すると、DataId の文字列が捨てられること。
        /// </summary>
        [Test]
        public static void IsDataIdUseStrSetTest_Success_TrueToFalse()
        {
            var instance = new CsvIO(new CsvIOSettings { DataId = new IntOrStr(77, "データ77"), IsDataIdUseStr = true });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsDataIdUseStr = false,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(77), target.DataId);
                    }
                )
            );
        }

        #endregion

        #region ItemLength

        /// <summary>
        ///     プロパティ ItemLength の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ItemLengthGetAndSetTest_Success()
        {
            var instance = new CsvIO();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CsvIO.ItemLength),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ItemLength = v,
                getter: x => x.ItemLength,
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
            ICsvIOSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.DatabaseKind;
            _ = settings.TypeId;
            _ = settings.DataId;
            _ = settings.FieldNumber;
            _ = settings.Mode;
            _ = settings.FileName;
            _ = settings.IsTypeIdUseStr;
            _ = settings.IsDataIdUseStr;
            _ = settings.ItemLength;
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
            _ = dto.DatabaseKind;
            _ = dto.TypeId;
            _ = dto.DataId;
            _ = dto.FieldNumber;
            _ = dto.Mode;
            _ = dto.FileName;
            _ = dto.IsTypeIdUseStr;
            _ = dto.IsDataIdUseStr;
            _ = dto.ItemLength;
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
                factory: () => new CsvIO(),
                instanceVerifier: ValueVerifier<CsvIO>.AreItemEquals(new CsvIOSettings())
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
                factory: () => new CsvIO(settings),
                instanceVerifier: ValueVerifier<CsvIO>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ICsvIOSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new CsvIO(settings),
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
        [TestCase(nameof(CsvIOSettings.DatabaseKind))]
        [TestCase(nameof(CsvIOSettings.TypeId))]
        [TestCase(nameof(CsvIOSettings.DataId))]
        [TestCase(nameof(CsvIOSettings.Mode))]
        [TestCase(nameof(CsvIOSettings.FileName))]
        [TestCase(nameof(CsvIO.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CsvIO(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        /// <summary>
        ///     設定DTOの ID が文字列指定フラグに従って解釈されること。
        ///     番号指定なら数値のみ（文字列は捨てる）、名前指定なら数値（ない場合は 0）と文字列を保持する。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success_NormalizeId()
        {
            var settings = new CsvIOSettings
            {
                TypeId = new IntOrStr(3, "DB3"),
                IsTypeIdUseStr = false,
                DataId = "データ77",
                IsDataIdUseStr = true,
            };
            constructorTestHelper.ConstructorSuccess(
                factory: () => new CsvIO(settings),
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "データ77"), target.DataId);
                        Assert.IsTrue(target.ItemEquals(settings));
                    }
                )
            );
        }

        /// <summary>
        ///     設定DTOの ID が、番号指定なのに数値を含まない場合、または名前指定なのに文字列を含まない場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public static void ConstructorTest_SettingsDto_Failure_UnsuitableId(bool isUseStr)
        {
            var settings = new CsvIOSettings
            {
                TypeId = isUseStr
                    ? new IntOrStr(3)
                    : new IntOrStr("DB3"),
                IsTypeIdUseStr = isUseStr,
            };
            constructorTestHelper.ConstructorFailure(
                factory: () => new CsvIO(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region GetSafetyNumberVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(251 /* EventCommandCode.CsvIO.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyNumberVariable(1) が タイプID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_TypeIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        TypeId = 3,
                        IsTypeIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        /// <summary>
        ///     タイプIDが文字列指定のとき、GetSafetyNumberVariable(1) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_TypeIdIsStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        TypeId = "タイプ0",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     データIDが数値指定のとき、GetSafetyNumberVariable(2) がデータIDを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        DataId = 5,
                        IsDataIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(5)
            );
        }

        /// <summary>
        ///     データIDが文字列指定のとき、GetSafetyNumberVariable(2) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        DataId = "データ1",
                        IsDataIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が項目番号を返すこと
        /// </summary>
        [TestCase(0, 0)]
        [TestCase(7, 7)]
        public static void GetSafetyNumberVariableTest_Index3_Success(int fieldNumber, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        FieldNumber = fieldNumber,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 4

        private static readonly object[] GetSafetyNumberVariableIndex4TestCaseSource =
        {
            new object[]
            {
                new CsvIOSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeId = 3,
                    DataId = 5,
                    FieldNumber = 7,
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                    ItemLength = 11,
                    Mode = CsvIOMode.Input,
                },
                0,
            },
            new object[]
            {
                new CsvIOSettings
                {
                    DatabaseKind = DatabaseKind.System,
                    TypeId = "タイプ0",
                    DataId = "データ1",
                    FieldNumber = 7,
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                    ItemLength = 11,
                },
                256 + 65536 + 131072,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableIndex4TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index4_Success(CsvIOSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(settings),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が項目数を返すこと
        /// </summary>
        [TestCase(0, 0)]
        [TestCase(11, 11)]
        public static void GetSafetyNumberVariableTest_Index5_Success(int itemLength, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        ItemLength = itemLength,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(6)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new CsvIO(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が CSV ファイル名を返すこと
        /// </summary>
        [TestCase("", "")]
        [TestCase("Output.csv", "Output.csv")]
        public static void GetSafetyStringVariableTest_Index0_Success(string fileName, string expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        FileName = fileName,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     タイプIDが文字列指定のとき、GetSafetyStringVariable(1) がタイプ名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        TypeId = "タイプ1",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("タイプ1")
            );
        }

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyStringVariable(1) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdNotUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        TypeId = 3,
                        IsTypeIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     データIDが文字列指定のとき、GetSafetyStringVariable(2) がデータ名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        DataId = "データ2",
                        IsDataIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("データ2")
            );
        }

        /// <summary>
        ///     データIDが数値指定のとき、GetSafetyStringVariable(2) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdNotUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(
                    new CsvIOSettings
                    {
                        DataId = 5,
                        IsDataIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyStringVariable(3) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new CsvIO(),
                execFunc: target => target.GetSafetyStringVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new CsvIO(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static CsvIO CreateSetNumberTestInstance()
            => new(
                new CsvIOSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeId = 3,
                    DataId = 5,
                    FieldNumber = 7,
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                    ItemLength = 11,
                    Mode = CsvIOMode.Input,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) はタイプIDを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 31),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(31), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(7, target.FieldNumber);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(11, target.ItemLength);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(CsvIOMode.Input, target.Mode);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) はデータIDを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 23),
                expectedNotifyProperties: new[] { nameof(instance.DataId) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(23), target.DataId);
                        Assert.AreEqual(7, target.FieldNumber);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(11, target.ItemLength);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(CsvIOMode.Input, target.Mode);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は項目番号を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 11),
                expectedNotifyProperties: new[] { nameof(instance.FieldNumber) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(11, target.FieldNumber);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(11, target.ItemLength);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(CsvIOMode.Input, target.Mode);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は 各種フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 256 + 4096 + 65536 + 131072),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Mode),
                    nameof(instance.DatabaseKind),
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5, ""), target.DataId);
                        Assert.AreEqual(7, target.FieldNumber);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(11, target.ItemLength);
                        Assert.AreEqual(DatabaseKind.System, target.DatabaseKind);
                        Assert.AreEqual(CsvIOMode.Output, target.Mode);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は項目数を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 7),
                expectedNotifyProperties: new[] { nameof(instance.ItemLength) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(7, target.FieldNumber);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(7, target.ItemLength);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(CsvIOMode.Input, target.Mode);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(6)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new CsvIO(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static CsvIO CreateSetStringTestInstance()
            => new(
                new CsvIOSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeId = "タイプID",
                    DataId = "データID",
                    FieldNumber = 7,
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                    FileName = "Output.csv",
                }
            );

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) は CSV ファイル名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "result.csv"),
                expectedNotifyProperties: new[] { nameof(instance.FileName) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual("result.csv", target.FileName);
                        Assert.AreEqual(new IntOrStr(0, "タイプID"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "データID"), target.DataId);
                        Assert.AreEqual("", target.GetSafetyStringVariable(3));
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     SetSafetyStringVariable(1) はタイプ名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "Type X"),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual("Output.csv", target.FileName);
                        Assert.AreEqual(new IntOrStr(0, "Type X"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "データID"), target.DataId);
                        Assert.AreEqual("", target.GetSafetyStringVariable(3));
                    }
                )
            );
        }

        /// <summary>
        ///     番号指定のとき、SetSafetyStringVariable(1) はタイプIDを更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_NumberSpecified_Success()
        {
            var instance = new CsvIO(new CsvIOSettings { TypeId = 3, IsTypeIdUseStr = false });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "Type X"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual("", target.GetSafetyStringVariable(1));
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) はデータ名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "Data X"),
                expectedNotifyProperties: new[] { nameof(instance.DataId) },
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual("Output.csv", target.FileName);
                        Assert.AreEqual(new IntOrStr(0, "タイプID"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "Data X"), target.DataId);
                        Assert.AreEqual("", target.GetSafetyStringVariable(3));
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyStringVariable(3) は項目名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index3_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(3, "Field X"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CsvIO>(target =>
                    {
                        Assert.AreEqual("Output.csv", target.FileName);
                        Assert.AreEqual(new IntOrStr(0, "タイプID"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "データID"), target.DataId);
                        Assert.AreEqual("", target.GetSafetyStringVariable(3));
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new CsvIO(),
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
            var left = new CsvIO(CreateSettingsDto());
            ICsvIOSettings right = left;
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
            var left = new CsvIO(CreateSettingsDto());
            ICsvIOSettings right = CreateSettingsDto();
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
            var left = new CsvIO(CreateSettingsDto());
            ICsvIOSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(CsvIOSettings.DatabaseKind))]
        [TestCase(nameof(CsvIOSettings.TypeId))]
        [TestCase(nameof(CsvIOSettings.DataId))]
        [TestCase(nameof(CsvIOSettings.FieldNumber))]
        [TestCase(nameof(CsvIOSettings.Mode))]
        [TestCase(nameof(CsvIOSettings.FileName))]
        [TestCase(nameof(CsvIOSettings.IsTypeIdUseStr))]
        [TestCase(nameof(CsvIOSettings.IsDataIdUseStr))]
        [TestCase(nameof(CsvIOSettings.ItemLength))]
        [TestCase(nameof(CsvIO.Indent))]
        [TestCase(nameof(CsvIO.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new CsvIO(CreateSettingsDto());
            ICsvIOSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new CsvIO(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new CsvIO(CreateSettingsDto());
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
            var left = new CsvIO(CreateSettingsDto());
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
            var instance = new CsvIO(CreateSettingsDto());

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
        private static CsvIOSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new CsvIOSettings
            {
                DatabaseKind = (nullProperty == nameof(CsvIOSettings.DatabaseKind), replaceProperty == nameof(CsvIOSettings.DatabaseKind)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => DatabaseKind.System,
                    (  false, true ) => DatabaseKind.User,
                    (  true,  _    ) => null!,
                },
                TypeId = (nullProperty == nameof(CsvIOSettings.TypeId), replaceProperty == nameof(CsvIOSettings.TypeId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => new IntOrStr(3, "DB3"),
                    (  false, true ) => new IntOrStr(2, "DB2"),
                    (  true,  _    ) => null!,
                },
                DataId = (nullProperty == nameof(CsvIOSettings.DataId), replaceProperty == nameof(CsvIOSettings.DataId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => new IntOrStr(77, "データ77"),
                    (  false, true ) => new IntOrStr(99, "データ99"),
                    (  true,  _    ) => null!,
                },
                FieldNumber = replaceProperty != nameof(CsvIOSettings.FieldNumber)
                    ? 10
                    : 20,
                Mode = (nullProperty == nameof(CsvIOSettings.Mode), replaceProperty == nameof(CsvIOSettings.Mode)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => CsvIOMode.Output,
                    (  false, true ) => CsvIOMode.Input,
                    (  true,  _    ) => null!,
                },
                FileName = (nullProperty == nameof(CsvIOSettings.FileName), replaceProperty == nameof(CsvIOSettings.FileName)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "output.txt",
                    (  false, true ) => "テキスト.txt",
                    (  true,  _    ) => null!,
                },
                IsTypeIdUseStr = replaceProperty != nameof(CsvIOSettings.IsTypeIdUseStr)
                    ? true
                    : false,
                IsDataIdUseStr = replaceProperty != nameof(CsvIOSettings.IsDataIdUseStr)
                    ? true
                    : false,
                ItemLength = replaceProperty != nameof(CsvIOSettings.ItemLength)
                    ? 3
                    : 2,
                Indent = replaceProperty != nameof(CsvIOSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(CsvIOSettings.ExpansionString), replaceProperty == nameof(CsvIOSettings.ExpansionString)) switch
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
