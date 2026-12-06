using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    /// <summary>
    ///     <see cref="EventCommand"/> のテスト。
    /// </summary>
    [TestFixture]
    public class EventCommandTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region TestInstance

        /// <summary>
        ///     委譲先となる具象を注入した <see cref="EventCommand"/> を生成する。
        ///     数値引数を伴い、文字列引数を伴わないインスタンス。
        /// </summary>
        /// <remarks>
        ///     委譲を行う処理が委譲先の値を正しく参照・更新できていることを確認する際に使用する。
        /// </remarks>
        /// <returns>ファサードと、その委譲先となった具象インスタンス</returns>
        private static (EventCommand facade, CheckPoint impl) CreateFacadeWithInjectedImpl_ForGetNumber()
        {
            // 具象クラスとして、NumberVariableCount と NumberVariableCountMin が異なる状態のインスタンスを設定する
            var impl = new CheckPoint(new CheckPointSettings());
            var facade = new EventCommand(impl);
            return (facade, impl);
        }

        /// <summary>
        ///     委譲先となる具象を注入した <see cref="EventCommand"/> を生成する。
        ///     数値引数を伴い、文字列引数を伴わないインスタンス。
        /// </summary>
        /// <remarks>
        ///     委譲を行う処理が委譲先の値を正しく参照・更新できていることを確認する際に使用する。
        /// </remarks>
        /// <returns>ファサードと、その委譲先となった具象インスタンス</returns>
        private static (EventCommand facade, DBManagementInputNumber impl)
            CreateFacadeWithInjectedImpl_ForSetNumber()
        {
            var impl = new DBManagementInputNumber(new DBManagementInputNumberSettings());
            var facade = new EventCommand(impl);
            return (facade, impl);
        }

        /// <summary>
        ///     委譲先となる具象を注入した <see cref="EventCommand"/> を生成する。
        ///     文字列引数を伴うインスタンス。
        /// </summary>
        /// <remarks>
        ///     委譲を行う処理が委譲先の値を正しく参照・更新できていることを確認する際に使用する。
        /// </remarks>
        /// <returns>ファサードと、その委譲先となった具象インスタンス</returns>
        private static (EventCommand facade, Message impl) CreateFacadeWithInjectedImpl_ForString()
        {
            // 具象クラスとして、NumberVariableCount と NumberVariableCountMin が異なる状態のインスタンスを設定する
            //  過去に EventCommand.NumberVariableCountMin が正しく返却できていなかった不具合があるため。
            var impl = new Message(
                new MessageSettings
                {
                    Text = "Hello World!",
                }
            );
            var facade = new EventCommand(impl);
            return (facade, impl);
        }

        #endregion

        #region Constants

        /// <summary>
        ///     数値引数最大数が意図した値であること。
        /// </summary>
        [Test]
        public static void NumberArgsLengthMaxTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommand.NumberArgsLengthMax,
                resultValueVerifier: ValueVerifier.AreEquals(126)
            );
        }

        /// <summary>
        ///     数値引数最小数が意図した値であること。
        /// </summary>
        [Test]
        public static void NumberArgsLengthMinTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommand.NumberArgsLengthMin,
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     文字列引数最大数が意図した値であること。
        /// </summary>
        [Test]
        public static void StringArgsLengthMaxTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommand.StringArgsLengthMax,
                resultValueVerifier: ValueVerifier.AreEquals(127)
            );
        }

        /// <summary>
        ///     文字列引数最小数が意図した値であること。
        /// </summary>
        [Test]
        public static void StringArgsLengthMinTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommand.StringArgsLengthMin,
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     コマンドコードのフォーマットが意図した値であること。
        /// </summary>
        [Test]
        public static void CommandCodeFormatTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommand.CommandCodeFormat,
                resultValueVerifier: ValueVerifier.AreEquals("[{0}][{1},{2}]<{3}>({4})({5}){6}")
            );
        }

        #endregion

        #region Properties

        #region public

        #region NumberVariableCount

        /// <summary>
        ///     プロパティ NumberVariableCount の取得に成功すること。
        /// </summary>
        [Test]
        public static void NumberVariableCountGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.NumberVariableCount,
                getValueVerifier: ValueVerifier.AreEquals(facade.NumberVariableCount)
            );
        }

        #endregion

        #region NumberVariableCountMin

        /// <summary>
        ///     プロパティ NumberVariableCountMin の取得に成功すること。
        /// </summary>
        [Test]
        public static void NumberVariableCountMinGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.NumberVariableCountMin,
                getValueVerifier: ValueVerifier.AreEquals(facade.NumberVariableCountMin)
            );
        }

        #endregion

        #region EventCommandCode

        /// <summary>
        ///     プロパティ EventCommandCode の取得に成功すること。
        /// </summary>
        [Test]
        public static void EventCommandCodeGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.EventCommandCode,
                getValueVerifier: ValueVerifier.AreEquals(facade.EventCommandCode)
            );
        }

        #endregion

        #region RawEventCommandCode

        /// <summary>
        ///     プロパティ RawEventCommandCode の取得に成功すること。
        /// </summary>
        [Test]
        public static void RawEventCommandCodeGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.RawEventCommandCode,
                getValueVerifier: ValueVerifier.AreEquals(facade.RawEventCommandCode)
            );
        }

        #endregion

        #region Indent

        /// <summary>
        ///     プロパティ Indent の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IndentGetAndSetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            Indent setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(instance.Indent),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Indent = v,
                getter: x => x.Indent,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
            Assert.AreEqual(setItem, facade.Indent);
        }

        /// <summary>
        ///     プロパティ Indent に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void IndentSetTest_Normal_Failure_PropertyNullException()
        {
            var (_, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (Indent)null!,
                setter: (x, v) => x.Indent = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(EventCommand.Indent))
                )
            );
        }

        #endregion

        #region StringVariableCount

        /// <summary>
        ///     プロパティ StringVariableCount の取得に成功すること。
        /// </summary>
        [Test]
        public static void StringVariableCountGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.StringVariableCount,
                getValueVerifier: ValueVerifier.AreEquals(facade.StringVariableCount)
            );
        }

        #endregion

        #region StringVariableCountMin

        /// <summary>
        ///     プロパティ StringVariableCountMin の取得に成功すること。
        /// </summary>
        [Test]
        public static void StringVariableCountMinGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.StringVariableCountMin,
                getValueVerifier: ValueVerifier.AreEquals(facade.StringVariableCountMin)
            );
        }

        #endregion

        #region ExpansionNumberArgList

        /// <summary>
        ///     プロパティ ExpansionNumberArgList の取得に成功すること。
        /// </summary>
        [Test]
        public static void ExpansionNumberArgListGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.ExpansionNumberArgList,
                getValueVerifier: ValueVerifier.AreEquals(facade.ExpansionNumberArgList)
            );
        }

        #endregion

        #region ExpansionStringArgList

        /// <summary>
        ///     プロパティ ExpansionStringArgList の取得に成功すること。
        /// </summary>
        [Test]
        public static void ExpansionStringArgListGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.ExpansionStringArgList,
                getValueVerifier: ValueVerifier.AreEquals(facade.ExpansionStringArgList)
            );
        }

        #endregion

        #region AllNumberArgs

        /// <summary>
        ///     プロパティ AllNumberArgs の取得に成功すること。
        /// </summary>
        [Test]
        public static void AllNumberArgsGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.AllNumberArgs,
                getValueVerifier: ValueVerifier.AreEquals(facade.AllNumberArgs)
            );
        }

        #endregion

        #region AllStringArgs

        /// <summary>
        ///     プロパティ AllStringArgs の取得に成功すること。
        /// </summary>
        [Test]
        public static void AllStringArgsGetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.AllStringArgs,
                getValueVerifier: ValueVerifier.AreEquals(facade.AllStringArgs)
            );
        }

        #endregion

        #region ExpansionString

        /// <summary>
        ///     プロパティ ExpansionString の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ExpansionStringGetAndSetTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            var setItem = "extString";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(instance.ExpansionString),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ExpansionString = v,
                getter: x => x.ExpansionString,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
            Assert.AreEqual(setItem, facade.ExpansionString);
        }

        /// <summary>
        ///     プロパティ ExpansionString に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ExpansionStringSetTest_Normal_Failure_PropertyNullException()
        {
            var (_, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.ExpansionString = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(EventCommand.ExpansionString))
                )
            );
        }

        #endregion

        #endregion

        #endregion

        #region Constructor

        #region required

        // 成功パターンは CreateFacadeWithInjectedImpl が通ることで代替

        /// <summary>
        ///     引数 impl が null のとき、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void ConstructorTest_IEventCommandInternal_Failure_ArgumentNull()
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new EventCommand(null!),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #region convenience

        #region IEventCommandSettings

        /// <summary>
        ///     コンストラクタが正常に終了すること
        /// </summary>
        [Test]
        public static void ConstructorTest_IEventCommandSettings_Success()
        {
            IEventCommandSettings settings = new BlankSettings();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new EventCommand(settings),
                instanceVerifier: new ValueVerifier<EventCommand>(instance =>
                    {
                        // 作製されたインスタンスの正しさは
                        //      EventCommandFactory.CreateFromSettings のテスト
                        //      EventCommandTest で行う委譲確認
                        // で担保する
                        Assert.AreEqual(settings.EventCommandCode, instance.EventCommandCode);
                    }
                )
            );
        }

        /// <summary>
        ///     引数 settings が null のとき、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void ConstructorTest_IEventCommandSettings_Failure_ArgumentNull()
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new EventCommand((IEventCommandSettings)null!),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #endregion

        #endregion

        #region Methods

        #region public

        #region GetSafetyNumberVariable

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(facade.GetSafetyNumberVariable(0))
            );
        }

        #endregion

        #region GetNumberVariable

        /// <summary>
        ///     メソッド GetNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetNumberVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForGetNumber();
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.GetNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(facade.GetNumberVariable(0))
            );
        }

        #endregion

        #region GetSafetyStringVariable

        /// <summary>
        ///     メソッド GetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForString();
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(facade.GetSafetyStringVariable(0))
            );
        }

        #endregion

        #region GetStringVariable

        /// <summary>
        ///     メソッド GetStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetStringVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForString();
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.GetStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(facade.GetStringVariable(0))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForSetNumber();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 4),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(4, target.GetSafetyNumberVariable(1));
                        Assert.AreEqual(4, facade.GetSafetyNumberVariable(1));
                    }
                )
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     メソッド SetNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void SetNumberVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForSetNumber();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetNumberVariable(1, 4),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(4, target.GetSafetyNumberVariable(1));
                        Assert.AreEqual(4, facade.GetSafetyNumberVariable(1));
                    }
                )
            );
        }

        #endregion

        #region SetSafetyStringVariable

        /// <summary>
        ///     メソッド SetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForString();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "こんにちは、世界！"),
                expectedNotifyProperties: new[] { nameof(instance.Text) },
                instanceVerifier: new ValueVerifier<Message>(target =>
                    {
                        Assert.AreEqual("こんにちは、世界！", target.GetSafetyStringVariable(0));
                        Assert.AreEqual("こんにちは、世界！", facade.GetSafetyStringVariable(0));
                    }
                )
            );
        }

        #endregion

        #region SetSafetyStringVariable

        /// <summary>
        ///     メソッド SetStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void SetStringVariableTest_Success()
        {
            var (facade, instance) = CreateFacadeWithInjectedImpl_ForString();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetStringVariable(0, "こんにちは、世界！"),
                expectedNotifyProperties: new[] { nameof(instance.Text) },
                instanceVerifier: new ValueVerifier<Message>(target =>
                    {
                        Assert.AreEqual("こんにちは、世界！", target.GetSafetyStringVariable(0));
                        Assert.AreEqual("こんにちは、世界！", facade.GetSafetyStringVariable(0));
                    }
                )
            );
        }

        #endregion

        #region ItemEquals

        #region IEventCommandSettings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var (left, _) = CreateFacadeWithInjectedImpl_ForGetNumber();
            IEventCommandSettings right = left;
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
            var settings = new MessageSettings
            {
                Text = "Hello, world!",
            };
            var impl = new Message(settings);
            var left = new EventCommand(impl);
            IEventCommandSettings right = settings;

            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なる値を持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_false_DiffObject()
        {
            var left = new EventCommand(
                new Message(
                    new MessageSettings
                    {
                        Text = "Hello, world!",
                    }
                )
            );
            IEventCommandSettings right = new MessageSettings
            {
                Text = "こんにちは、世界！",
            };

            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるイベント設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_DiffEvent()
        {
            var left = new EventCommand(
                new Message(
                    new MessageSettings
                    {
                        Text = "Hello, world!",
                    }
                )
            );
            IEventCommandSettings right = new DebugTextSettings
            {
                Text = "Hello, world!",
            };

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
        public static void ItemEqualsTest_Settings_False_NullObject()
        {
            var (left, _) = CreateFacadeWithInjectedImpl_ForGetNumber();
            IDownloadSettings? right = null;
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
            var (left, _) = CreateFacadeWithInjectedImpl_ForGetNumber();
            IEventCommand right = left;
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
        public static void ItemEqualsTest_IEventCommand_True_EqualityObject()
        {
            var impl = new Message(
                new MessageSettings
                {
                    Text = "Hello, world!",
                }
            );
            var left = new EventCommand(impl);
            // right を DeepClone() で作成することで、 DeepClone の処理の正しさを担保する
            IEventCommand right = left.DeepClone();

            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なる値を持つ設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_false_DiffObject()
        {
            var left = new EventCommand(
                new Message(
                    new MessageSettings
                    {
                        Text = "Hello, world!",
                    }
                )
            );
            IEventCommand right = new EventCommand(
                new Message(
                    new MessageSettings
                    {
                        Text = "こんにちは、世界！",
                    }
                )
            );

            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     対象インスタンスと同じ値を持つ設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffEvent()
        {
            var left = new EventCommand(
                new Message(
                    new MessageSettings
                    {
                        Text = "Hello, world!",
                    }
                )
            );
            IEventCommand right = new EventCommand(
                new DebugText(
                    new DebugTextSettings
                    {
                        Text = "Hello, world!",
                    }
                )
            );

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
            var (left, _) = CreateFacadeWithInjectedImpl_ForGetNumber();
            IDownloadSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #endregion

        #region DeepClone

        // ItemEquals のテストで DeepClone を使用しているため、それが動作することを確認することで担保する。

        #endregion

        #endregion

        #endregion
    }
}
