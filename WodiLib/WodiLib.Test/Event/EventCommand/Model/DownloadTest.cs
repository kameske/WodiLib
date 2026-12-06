using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DownloadTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region DownloadUrl

        /// <summary>
        ///     プロパティ DownloadUrl の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DownloadUrlGetAndSetTest_Success()
        {
            var instance = new Download();
            var setItem = "http://localhost:8080";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Download.DownloadUrl),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DownloadUrl = v,
                getter: x => x.DownloadUrl,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ DownloadUrl に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DownloadUrlSetTest_Failure_PropertyNullException()
        {
            var instance = new Download();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.DownloadUrl = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(Download.DownloadUrl))
                )
            );
        }

        #endregion

        #region IsOutputFile

        /// <summary>
        ///     プロパティ IsOutputFile の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsOutputFileGetAndSetTest_Success()
        {
            var instance = new Download();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Download.IsOutputFile),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsOutputFile = v,
                getter: x => x.IsOutputFile,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region StorageFolder

        /// <summary>
        ///     プロパティ StorageFolder の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StorageFolderGetAndSetTest_Success()
        {
            var instance = new Download();
            var setItem = "download";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Download.StorageFolder),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StorageFolder = v,
                getter: x => x.StorageFolder,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ StorageFolder に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void StorageFolderSetTest_Failure_PropertyNullException()
        {
            var instance = new Download();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.StorageFolder = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(Download.StorageFolder))
                )
            );
        }

        #endregion

        #region PathStringVar

        /// <summary>
        ///     プロパティ PathStringVar の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PathStringVarGetAndSetTest_Success()
        {
            var instance = new Download();
            var setItem = 3000003;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Download.PathStringVar),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PathStringVar = v,
                getter: x => x.PathStringVar,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsWaitForComplete

        /// <summary>
        ///     プロパティ IsWaitForComplete の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsWaitForCompleteGetAndSetTest_Success()
        {
            var instance = new Download();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Download.IsWaitForComplete),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsWaitForComplete = v,
                getter: x => x.IsWaitForComplete,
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
            IDownloadSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.DownloadUrl;
            _ = settings.IsOutputFile;
            _ = settings.StorageFolder;
            _ = settings.PathStringVar;
            _ = settings.IsWaitForComplete;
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
            _ = dto.DownloadUrl;
            _ = dto.IsOutputFile;
            _ = dto.StorageFolder;
            _ = dto.PathStringVar;
            _ = dto.IsWaitForComplete;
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
                factory: () => new Download(),
                instanceVerifier: ValueVerifier<Download>.AreItemEquals(new DownloadSettings())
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
                factory: () => new Download(settings),
                instanceVerifier: ValueVerifier<Download>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDownloadSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new Download(settings),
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
        [TestCase(nameof(DownloadSettings.DownloadUrl))]
        [TestCase(nameof(DownloadSettings.StorageFolder))]
        [TestCase(nameof(Download.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new Download(CreateSettingsDto(nullProperty: nullProperty)),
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

        #region index = 0

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(260 /* EventCommandCode.Download.Code */)
            );
        }

        #endregion

        #region index = 1

        private static readonly object[] GetSafetyNumberVariableTest_Index1_Success_TestcaseSource =
        {
            new object[]
            {
                new DownloadSettings
                {
                    IsOutputFile = true,
                    IsWaitForComplete = false,
                },
                0,
            },
            new object[]
            {
                new DownloadSettings
                {
                    IsOutputFile = false,
                    IsWaitForComplete = true,
                },
                1 + 2,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index1_Success_TestcaseSource))]
        public static void GetSafetyNumberVariableTest_Index1_Success(DownloadSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(settings),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_IsStoreInVariable_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(
                    new DownloadSettings
                    {
                        PathStringVar = 3000321,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(3000321)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new Download(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     メソッド GetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(
                    new DownloadSettings
                    {
                        DownloadUrl = "http://localhost:9999/test.zip",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("http://localhost:9999/test.zip")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     IsOutputFile = true のとき、
        ///     メソッド GetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_IsOutputFile_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(
                    new DownloadSettings
                    {
                        IsOutputFile = true,
                        StorageFolder = "./download/test.zip",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("./download/test.zip")
            );
        }

        /// <summary>
        ///     IsOutputFile = false のとき、
        ///     メソッド GetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_IsNotOutputFile_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Download(
                    new DownloadSettings
                    {
                        IsOutputFile = false,
                        StorageFolder = "./download/test.zip",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new Download(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static Download CreateSetNumberTestInstance()
        {
            return new Download(
                new DownloadSettings
                {
                    IsOutputFile = false,
                    IsWaitForComplete = false,
                    PathStringVar = 3000021,
                }
            );
        }

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsOutputFile),
                    nameof(instance.IsWaitForComplete),
                },
                instanceVerifier: new ValueVerifier<Download>(target =>
                    {
                        Assert.AreEqual(true, target.IsOutputFile);
                        Assert.AreEqual(true, target.IsWaitForComplete);
                        Assert.AreEqual(3000021, target.PathStringVar);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 1600007),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PathStringVar),
                },
                instanceVerifier: new ValueVerifier<Download>(target =>
                    {
                        Assert.AreEqual(false, target.IsOutputFile);
                        Assert.AreEqual(false, target.IsWaitForComplete);
                        Assert.AreEqual(1600007, target.PathStringVar);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new Download(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static Download CreateSetStringTestInstance()
        {
            return new Download(
                new DownloadSettings
                {
                    DownloadUrl = "http://127.0.0.1:8080/test.zip",
                    IsOutputFile = false,
                    StorageFolder = "./download",
                }
            );
        }

        #region index = 0

        /// <summary>
        ///     メソッド SetSafetyStringVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "http://localhost:9999/test.zip"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.DownloadUrl),
                },
                instanceVerifier: new ValueVerifier<Download>(target =>
                    {
                        Assert.AreEqual(false, target.IsOutputFile);
                        Assert.AreEqual("http://localhost:9999/test.zip", target.DownloadUrl);
                        Assert.AreEqual("./download", target.StorageFolder);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyStringVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "./tmp"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.StorageFolder),
                },
                instanceVerifier: new ValueVerifier<Download>(target =>
                    {
                        Assert.AreEqual(false, target.IsOutputFile);
                        Assert.AreEqual("http://127.0.0.1:8080/test.zip", target.DownloadUrl);
                        Assert.AreEqual("./tmp", target.StorageFolder);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new Download(),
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
            var left = new Download(CreateSettingsDto());
            IDownloadSettings right = left;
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
            var left = new Download(CreateSettingsDto());
            IDownloadSettings right = CreateSettingsDto();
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
            var left = new Download(CreateSettingsDto());
            IDownloadSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DownloadSettings.DownloadUrl))]
        [TestCase(nameof(DownloadSettings.IsOutputFile))]
        [TestCase(nameof(DownloadSettings.StorageFolder))]
        [TestCase(nameof(DownloadSettings.PathStringVar))]
        [TestCase(nameof(DownloadSettings.IsWaitForComplete))]
        [TestCase(nameof(Download.Indent))]
        [TestCase(nameof(Download.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new Download(CreateSettingsDto());
            IDownloadSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new Download(CreateSettingsDto());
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
            var left = new Download(CreateSettingsDto());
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
            var left = new Download(CreateSettingsDto());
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
            var instance = new Download(CreateSettingsDto());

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
        private static DownloadSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DownloadSettings
            {
                DownloadUrl = (nullProperty == nameof(DownloadSettings.DownloadUrl), replaceProperty == nameof(DownloadSettings.DownloadUrl)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "http://localhost:8080",
                    (  false, true ) => "http://127.0.0.1:80",
                    (  true,  _    ) => null!,
                },
                IsOutputFile = replaceProperty != nameof(DownloadSettings.IsOutputFile)
                    ? true
                    : false,
                StorageFolder = (nullProperty == nameof(DownloadSettings.StorageFolder), replaceProperty == nameof(DownloadSettings.StorageFolder)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "download",
                    (  false, true ) => "tmp",
                    (  true,  _    ) => null!,
                },
                PathStringVar = replaceProperty != nameof(DownloadSettings.PathStringVar)
                    ? 3000003
                    : 3000001,
                IsWaitForComplete = replaceProperty != nameof(DownloadSettings.IsWaitForComplete)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(DownloadSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DownloadSettings.ExpansionString), replaceProperty == nameof(DownloadSettings.ExpansionString)) switch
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
