using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event
{
    /// <summary>
    ///     <see cref="EventCommandFactory"/> テスト
    /// </summary>
    /// <remarks>
    ///     <see cref="EventCommandFactory.CreateFromSettings"/> は設定DTOの型に応じたコンストラクタを呼ぶだけであり、
    ///     構築値の正しさは各コマンドのコンストラクタテストで担保されるため、生成型のみを検証する。<br/>
    ///     <see cref="EventCommandFactory.CreateRaw(IEnumerable{int},Indent,IEnumerable{string},string,ActionEntry)"/>
    ///     は型の決定（ディスパッチ）に加えて、数値引数・文字列引数の通常引数／拡張引数への振り分け、
    ///     インデント・拡張文字列・動作指定の設定を Factory 自身が行う。
    ///     これらは Factory 固有の処理であるため、
    ///     「入力した生データと、生成したコマンドが出力する生データが一致すること（生データ往復）」で検証する。
    ///     コマンドの意味的な値（プロパティ）の正しさは各コマンドのテストに委ねる。
    /// </remarks>
    [TestFixture]
    public partial class EventCommandFactoryTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        /// <summary>
        ///     <see cref="EventCommandFactory.CreateRaw(IEnumerable{int},Indent,IEnumerable{string},string,ActionEntry)"/>
        ///     が既知コードの引数を解読できなかった場合のエラーメッセージ。
        /// </summary>
        private const string FailSearchMessage = "条件に合致するイベントコードが見つかりませんでした。";

        /// <summary>
        ///     全イベントコマンド具象型。
        /// </summary>
        /// <remarks>
        ///     ラッパー型 <see cref="WodiLib.Event.EventCommand"/>・<see cref="ReadOnlyEventCommand"/> は除外する。
        /// </remarks>
        private static readonly Type[] AllCommandTypes = typeof(Blank).Assembly.GetTypes()
            .Where(t => typeof(IEventCommand).IsAssignableFrom(t)
                        && t is { IsAbstract: false, IsInterface: false }
                        && t != typeof(EventCommand)
                        && t != typeof(ReadOnlyEventCommand)
            )
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToArray();

        /// <summary>
        ///     <see cref="WodiLib.Event.EventCommandCode.Unknown"/> 以外の既知のイベントコマンドコード。
        /// </summary>
        private static readonly int[] KnownCodes = EventCommandCode.AllItems
            .Where(x => x != EventCommandCode.Unknown)
            .Select(x => x.Code)
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

        #region 前提

        /// <summary>
        ///     全イベントコマンド具象型が引数なしコンストラクタを持つこと。
        /// </summary>
        /// <remarks>
        ///     本テストクラスの型別テストは引数なしコンストラクタで既定インスタンスを生成するため、
        ///     これを持たない型が黙って検証対象から外れることを防ぐ。<br/>
        ///     テスト対象のメソッドを呼ぶテストではない（前提の確認）ため、テスト用テンプレートは使わない。
        /// </remarks>
        [TestCaseSource(nameof(AllCommandTypes))]
        public static void AllCommandTypesTest_HasParameterlessConstructor(Type commandType)
        {
            Assert.IsNotNull(
                commandType.GetConstructor(Type.EmptyTypes),
                $"{commandType.Name} が引数なしコンストラクタを持ちません。"
            );
        }

        #endregion

        #region CreateFromSettings

        /// <summary>
        ///     <see cref="EventCommandFactory.CreateFromSettings"/> が、
        ///     設定DTOに対応する正しいイベントコマンド型を生成すること。
        /// </summary>
        [TestCaseSource(nameof(AllCommandTypes))]
        public static void CreateFromSettingsTest_Success_DispatchCorrectType(Type commandType)
        {
            var settings = (IEventCommandSettings)Activator.CreateInstance(commandType)!;

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateFromSettings(settings),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(
                            IsInstanceOfCommand(created, commandType.Name),
                            $"CreateFromSettings が {commandType.Name} 型を生成しませんでした。"
                        );
                    }
                )
            );
        }

        /// <summary>
        ///     <see cref="EventCommandFactory.CreateFromSettings"/> に
        ///     <see langword="null"/> を渡した場合、<see cref="ArgumentNullException"/> が発生すること。
        /// </summary>
        [Test]
        public static void CreateFromSettingsTest_Failure_NullArgs()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateFromSettings(null!),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull("settings")
                )
            );
        }

        #endregion

        #region CreateRaw

        #region 型別（既定インスタンス）

        /// <summary>
        ///     各コマンドの既定インスタンスの生データから、元と同じ型のコマンドが生成され、
        ///     生成したコマンドが元と同じ生データを出力すること。
        /// </summary>
        [TestCaseSource(nameof(AllCommandTypes))]
        public static void CreateRawTest_Success_DefaultInstanceRoundTrip(Type commandType)
        {
            var src = (IReadOnlyEventCommand)Activator.CreateInstance(commandType)!;
            var numberArgs = src.AllNumberArgs.ToArray();
            var stringArgs = src.AllStringArgs.ToArray();

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    src.Indent,
                    stringArgs,
                    src.ExpansionString,
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(
                            IsInstanceOfCommand(created, commandType.Name),
                            $"CreateRaw が {commandType.Name} 型を生成しませんでした。"
                        );
                        AssertRawData(created, numberArgs, (sbyte)src.Indent, stringArgs, src.ExpansionString);
                    }
                )
            );
        }

        /// <summary>
        ///     拡張引数付加テストにおいて、既定インスタンスの代わりに用いるインスタンスの生成処理。
        /// </summary>
        /// <remarks>
        ///     既定インスタンスの引数の直後が拡張引数の位置ではない（現在の状態では使用しない通常引数の位置が後ろに続く）コマンドは、
        ///     既定インスタンスの生データに引数を付加しても拡張引数にならない。
        ///     そのため、通常引数の位置をすべて使用する状態のインスタンスを用いる。
        /// </remarks>
        private static readonly Dictionary<Type, Func<IReadOnlyEventCommand>> WithExpansionSourceFactories = new()
        {
            // RGB いずれかが 201 以上の場合のみ数値引数 3〜5 を使用する（それ以外の状態でも 3〜5 は通常引数の位置）
            [typeof(ChangeScreenColor)] = () => new ChangeScreenColor(
                new ChangeScreenColorSettings
                {
                    Color = new ColorSettings { R = 201, G = 150, B = 80 },
                }
            ),

            // 発動ディレイ（数値引数4）は値によらず通常引数の位置。連続ピクチャ指定の場合は数値引数6まで使用する
            [typeof(PictureErase)] = () => new PictureErase(
                new PictureEraseSettings
                {
                    IsMultiTarget = true,
                    PictureNumberEnd = 5,
                    Delay = 3,
                }
            ),

            // 数値引数の数は数値引数自身の値で決まるため、最大数（自由変形時）まで常に通常引数の位置
            [typeof(PictureShowLoadFileDirect)] = () => new PictureShowLoadFileDirect(
                new PictureShowLoadFileDirectSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
            [typeof(PictureShowLoadFileVariable)] = () => new PictureShowLoadFileVariable(
                new PictureShowLoadFileVariableSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
            [typeof(PictureShowSimpleWindowDirect)] = () => new PictureShowSimpleWindowDirect(
                new PictureShowSimpleWindowDirectSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
            [typeof(PictureShowSimpleWindowVariable)] = () => new PictureShowSimpleWindowVariable(
                new PictureShowSimpleWindowVariableSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
            [typeof(PictureShowString)] = () => new PictureShowString(
                new PictureShowStringSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
            [typeof(PictureMove)] = () => new PictureMove(
                new PictureMoveSettings
                {
                    Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                }
            ),
        };

        /// <summary>
        ///     コマンドの生データに拡張数値引数・拡張文字列引数・インデント・拡張文字列を付加した場合も、
        ///     元と同じ型のコマンドが生成され、付加した内容を含めて同じ生データを出力すること。
        /// </summary>
        [TestCaseSource(nameof(AllCommandTypes))]
        public static void CreateRawTest_Success_WithExpansionRoundTrip(Type commandType)
        {
            var src = WithExpansionSourceFactories.TryGetValue(commandType, out var factory)
                ? factory()
                : (IReadOnlyEventCommand)Activator.CreateInstance(commandType)!;
            var srcCommand = EventCommandFactory.CreateFromSettings(src);
            var srcNumberArgs = src.AllNumberArgs.ToArray();
            var srcStringArgs = src.AllStringArgs.ToArray();

            // 前提：元の引数の直後が拡張引数の位置であること
            Assert.IsFalse(
                srcCommand.IsNormalNumberArgIndex(srcNumberArgs.Length),
                $"{commandType.Name} の数値引数の直後は拡張引数の位置ではありません。{nameof(WithExpansionSourceFactories)} に通常引数をすべて使用するインスタンスを登録してください。"
            );
            Assert.IsFalse(
                srcCommand.IsNormalStringArgIndex(srcStringArgs.Length),
                $"{commandType.Name} の文字列引数の直後は拡張引数の位置ではありません。{nameof(WithExpansionSourceFactories)} に通常引数をすべて使用するインスタンスを登録してください。"
            );

            var numberArgs = srcNumberArgs.Concat(new[] { 777, 888 }).ToArray();
            var stringArgs = srcStringArgs.Concat(new[] { "拡張文字列引数" }).ToArray();
            const sbyte indent = 3;
            const string expansionString = "拡張文字列";

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    indent,
                    stringArgs,
                    expansionString,
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(
                            IsInstanceOfCommand(created, commandType.Name),
                            $"CreateRaw が {commandType.Name} 型を生成しませんでした。"
                        );
                        AssertRawData(created, numberArgs, indent, stringArgs, expansionString);
                    }
                )
            );
        }

        #endregion

        #region 実データ

        private static readonly object[][] CreateRawTest_Success_OracleRoundTrip_TestCaseSource =
            RawOracle.Items.ToArray();

        /// <summary>
        ///     ウディタのイベントコード例（実データ）から生成したコマンドが、元と同じ生データを出力すること。
        /// </summary>
        /// <param name="eventCode">イベントコード表記</param>
        /// <param name="numberArgs">数値引数</param>
        /// <param name="indent">インデント</param>
        /// <param name="stringArgs">文字列引数</param>
        /// <param name="expansionString">拡張文字列</param>
        [TestCaseSource(nameof(CreateRawTest_Success_OracleRoundTrip_TestCaseSource))]
        public static void CreateRawTest_Success_OracleRoundTrip(
            string eventCode,
            int[] numberArgs,
            int indent,
            string[] stringArgs,
            string expansionString
        )
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    indent,
                    stringArgs,
                    expansionString,
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        AssertRawData(created, numberArgs, (sbyte)indent, stringArgs, expansionString);
                        
                        // 仕様どおりのデータであるため、全引数が通常引数として解読され、拡張引数に回らないこと
                        CollectionAssert.IsEmpty(created.ExpansionNumberArgList, "数値引数の一部が拡張数値引数として扱われました。");
                        CollectionAssert.IsEmpty(created.ExpansionStringArgList, "文字列引数の一部が拡張文字列引数として扱われました。");
                    }
                )
            );
        }

        private static readonly object[][] CreateRawTest_Success_OracleNormalizedRoundTrip_TestCaseSource =
            RawOracle.NormalizedItems.ToArray();

        /// <summary>
        ///     WodiLib が仕様として一部の値を保持しないウディタのイベントコード例（実データ）から生成したコマンドが、
        ///     その値を正規化した生データを出力すること。
        /// </summary>
        /// <param name="eventCode">イベントコード表記</param>
        /// <param name="numberArgs">数値引数</param>
        /// <param name="indent">インデント</param>
        /// <param name="stringArgs">文字列引数</param>
        /// <param name="expansionString">拡張文字列</param>
        /// <param name="expectedNumberArgs">正規化後に出力される数値引数</param>
        /// <param name="reason">正規化の理由</param>
        [TestCaseSource(nameof(CreateRawTest_Success_OracleNormalizedRoundTrip_TestCaseSource))]
        public static void CreateRawTest_Success_OracleNormalizedRoundTrip(
            string eventCode,
            int[] numberArgs,
            int indent,
            string[] stringArgs,
            string expansionString,
            int[] expectedNumberArgs,
            string reason
        )
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    indent,
                    stringArgs,
                    expansionString,
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        AssertRawData(created, expectedNumberArgs, (sbyte)indent, stringArgs, expansionString);
                        CollectionAssert.IsEmpty(created.ExpansionNumberArgList, "数値引数の一部が拡張数値引数として扱われました。");
                        CollectionAssert.IsEmpty(created.ExpansionStringArgList, "文字列引数の一部が拡張文字列引数として扱われました。");
                    }
                )
            );
        }

        #endregion

        #region Unknown

        /// <summary>
        ///     既知のいずれのコマンドコードにも一致しない生データの場合、
        ///     <see cref="Unknown"/> が生成され、元と同じ生データを出力すること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Success_UnknownCode()
        {
            // どのイベントコマンドコードにも該当しない値
            var numberArgs = new[] { 88888888, 1, 2 };
            var stringArgs = new[] { "a" };

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    0,
                    stringArgs,
                    "",
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(
                            IsInstanceOfCommand(created, nameof(Unknown)),
                            "未知コードから Unknown が生成されませんでした。"
                        );
                        AssertRawData(created, numberArgs, 0, stringArgs, "");
                    }
                )
            );
        }

        /// <summary>
        ///     既知のコマンドコードの生データからは <see cref="Unknown"/> が生成されないこと。
        /// </summary>
        /// <remarks>
        ///     コード以降の引数は 0 埋めとするため、解読に失敗して例外となるコードもある。
        ///     その場合も、<see cref="Unknown"/> の構築失敗（既知コードの拒否）による例外ではないことを検証する。<br/>
        ///     成功・失敗のどちらの結果も許すため、成功／失敗を前提とするテスト用テンプレートは使わない。
        /// </remarks>
        [TestCaseSource(nameof(KnownCodes))]
        public static void CreateRawTest_KnownCode_NotUnknown(int knownCode)
        {
            EventCommand? created = null;
            Exception? exception = null;
            try
            {
                created = EventCommandFactory.CreateRaw(
                    new[] { knownCode }.Concat(Enumerable.Repeat(0, 16)).ToArray(),
                    0,
                    Enumerable.Repeat("", 8).ToArray(),
                    "",
                    null
                );
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            Assert.AreNotEqual(
                ErrorMessage.Unsuitable("settings.RawEventCommandCode", knownCode),
                exception?.Message,
                "既知コードが Unknown として構築されようとしました。"
            );
            if (created is not null)
            {
                Assert.IsFalse(
                    IsInstanceOfCommand(created, nameof(Unknown)),
                    "既知コードから Unknown が生成されました。"
                );
            }
        }

        #endregion

        #region 動作指定

        private static readonly object[] CreateRawTest_Success_ArgsCountDependOnOwnValue_TestCaseSource =
        {
            new object[]
                { "ピクチャ表示・発動ディレイ", new PictureShowLoadFileDirect(new PictureShowLoadFileDirectSettings { Delay = 5 }) },
            new object[]
            {
                "ピクチャ表示・カラー",
                new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings { ColorR = 50, ColorG = 60, ColorB = 70 }
                ),
            },
            new object[] { "ピクチャ移動・発動ディレイ", new PictureMove(new PictureMoveSettings { Delay = 5 }) },
            new object[] { "ピクチャ消去・発動ディレイ", new PictureErase(new PictureEraseSettings { Delay = 5 }) },
        };

        /// <summary>
        ///     数値引数の数が数値引数自身の値によって決まるコマンドの生データを渡した場合、
        ///     すべての数値引数が通常の引数として読み込まれ（拡張引数にならず）、元と同じ内容のコマンドが生成されること。
        /// </summary>
        [TestCaseSource(nameof(CreateRawTest_Success_ArgsCountDependOnOwnValue_TestCaseSource))]
        public static void CreateRawTest_Success_ArgsCountDependOnOwnValue(
            string description,
            IReadOnlyEventCommand src
        )
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    src.AllNumberArgs,
                    0,
                    src.AllStringArgs,
                    "",
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.AreEqual(0, created.ExpansionNumberArgList.Count, description);
                        Assert.AreEqual(src.AllNumberArgs.ToArray(), created.AllNumberArgs.ToArray(), description);
                        Assert.IsTrue(created.ItemEquals((IEventCommandSettings)src), description);
                    }
                )
            );
        }

        /// <summary>
        ///     <see cref="MoveRoute"/> の生データと動作指定を渡した場合、
        ///     生成した <see cref="MoveRoute"/> に渡した動作指定が設定されること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Success_MoveRouteWithActionEntry()
        {
            var src = new MoveRoute();
            var actionEntry = new ActionEntry(
                new ActionEntrySettings
                {
                    IsWaitForComplete = true,
                    IsRepeatAction = true,
                    CommandList = new CharaMoveCommandListSettings(
                        new List<ICharaMoveCommandSettings> { new AddValueSettings() }
                    ),
                }
            );

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    src.AllNumberArgs,
                    0,
                    src.AllStringArgs,
                    "",
                    actionEntry
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(created.TryCastMoveRoute(out var moveRoute), "MoveRoute が生成されませんでした。");
                        Assert.IsTrue(moveRoute!.ActionEntry.ItemEquals(actionEntry), "渡した動作指定が設定されていません。");
                    }
                )
            );
        }

        /// <summary>
        ///     <see cref="MoveRoute"/> の生データで動作指定に <see langword="null"/> を渡した場合、
        ///     生成した <see cref="MoveRoute"/> に既定の動作指定が設定されること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Success_MoveRouteWithNullActionEntry()
        {
            var src = new MoveRoute();

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    src.AllNumberArgs,
                    0,
                    src.AllStringArgs,
                    "",
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(created.TryCastMoveRoute(out var moveRoute), "MoveRoute が生成されませんでした。");
                        Assert.IsTrue(moveRoute!.ActionEntry.ItemEquals(new ActionEntry()), "既定の動作指定が設定されていません。");
                    }
                )
            );
        }

        #endregion

        #region Failure

        private static readonly object[][] CreateRawTest_Failure_UnsupportedSubCode_TestCaseSource =
        {
            // [説明, 数値引数（コード以降は先頭から指定。残りは 0 埋め）]
            new object[] { "選択肢分岐：分岐種別不正", new[] { EventCommandCode.ChoiceStartForkingEtc.Code, 0x01 } },
            new object[] { "変数操作+：処理種別不正", new[] { EventCommandCode.SetVariablePlus.Code, 0, 0xF000 } },
            new object[] { "キー入力受付：入力種別不正", new[] { EventCommandCode.KeyInput.Code, 0, 0x0F00 } },
            new object[] { "キー自動入力：入力種別不正", new[] { EventCommandCode.KeyInputAuto.Code, unchecked((int)0xF0000000) } },
            new object[]
            {
                "キー入力禁止/許可：対象種別不正", new[] { EventCommandCode.StandardKeyInputControl.Code, unchecked((int)0xF0000000) },
            },
            new object[] { "ピクチャ：処理種別不正", new[] { EventCommandCode.Picture.Code, 0x0F } },
            new object[] { "ピクチャ表示：表示種別不正", new[] { EventCommandCode.Picture.Code, 0xF0 } },
            new object[] { "エフェクト：対象種別不正", new[] { EventCommandCode.Effect.Code, 0x0F } },
            new object[] { "サウンド：処理種別不正", new[] { EventCommandCode.Sound.Code, 0x0F } },
            new object[] { "セーブ・ロード：処理種別不正", new[] { EventCommandCode.Save.Code, 0x0F } },
            new object[] { "パーティ画像：処理種別不正", new[] { EventCommandCode.PartyGraphic.Code, 0x0F } },
            new object[] { "チェックポイント：種別不正", new[] { EventCommandCode.CheckPoint.Code, 2 } },
        };

        /// <summary>
        ///     既知のコマンドコードだが、コード以降の引数が示す種別に対応するコマンドが存在しない場合、
        ///     <see cref="ArgumentException"/> が発生すること。
        /// </summary>
        /// <param name="description">ケースの説明</param>
        /// <param name="headNumberArgs">先頭の数値引数</param>
        [TestCaseSource(nameof(CreateRawTest_Failure_UnsupportedSubCode_TestCaseSource))]
        public static void CreateRawTest_Failure_UnsupportedSubCode(string description, int[] headNumberArgs)
        {
            var numberArgs = headNumberArgs.Concat(Enumerable.Repeat(0, 16 - headNumberArgs.Length)).ToArray();

            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    0,
                    Enumerable.Repeat("", 8).ToArray(),
                    "",
                    null
                ),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(typeof(ArgumentException), FailSearchMessage)
            );
        }

        /// <summary>
        ///     数値引数・文字列引数・拡張文字列が <see langword="null"/> の場合、
        ///     <see cref="ArgumentNullException"/> が発生すること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Failure_NullArgs(
            [Values("intValues", "strValues", "expansionString")]
            string nullTarget
        )
        {
            var ints = new[] { 0 };
            var strs = Array.Empty<string>();
            var expansion = "";

            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateRaw(
                    nullTarget == "intValues"
                        ? null!
                        : ints,
                    0,
                    nullTarget == "strValues"
                        ? null!
                        : strs,
                    nullTarget == "expansionString"
                        ? null!
                        : expansion,
                    null
                ),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nullTarget)
                )
            );
        }

        /// <summary>
        ///     文字列引数に <see langword="null"/> 要素が含まれる場合、
        ///     <see cref="ArgumentException"/> が発生すること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Failure_StrValuesHasNullItem()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateRaw(
                    new[] { 0 },
                    0,
                    new string[] { null! },
                    "",
                    null
                ),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNullInList("strValues")
                )
            );
        }

        /// <summary>
        ///     数値引数の要素数がコマンドの最低必要数を下回る場合、
        ///     <see cref="ArgumentException"/> が発生すること。
        /// </summary>
        /// <remarks>
        ///     文字列引数を必要としない <see cref="ChangeMapChipConfig"/>（数値引数 3 個必要）で、数値引数の不足だけを起こす。
        /// </remarks>
        [Test]
        public static void CreateRawTest_Failure_TooFewNumberArgs()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateRaw(
                    new[] { EventCommandCode.ChangeMapChipConfig.Code },
                    0,
                    Array.Empty<string>(),
                    "",
                    null
                ),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.UnderListLength(3, "intValues")
                )
            );
        }

        /// <summary>
        ///     最低限必要な引数の数がコマンドの状態（数値引数の内容）によって変わる場合、
        ///     データが示す状態での最低必要数を下回ると <see cref="ArgumentException"/> が発生すること。
        /// </summary>
        /// <param name="description">ケースの説明</param>
        /// <param name="numberArgs">数値引数</param>
        /// <param name="stringArgs">文字列引数</param>
        /// <param name="expectedMessage">期待するエラーメッセージ</param>
        [TestCase(
            "サウンド・ファイル名指定（BGM）は数値引数 8 個必要",
            new[] { 140, 33554432, 6, 0, 10 },
            new[] { "BGM/sample.wav" },
            "intValues",
            8
        )]
        [TestCase(
            "サウンド・ファイル名指定は文字列引数 1 個必要",
            new[] { 140, 33554432, 6, 0, 10, 120, 85, 4 },
            new string[0],
            "strValues",
            1
        )]
        public static void CreateRawTest_Failure_TooFewArgsForState(
            string description,
            int[] numberArgs,
            string[] stringArgs,
            string itemName,
            int limit
        )
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    0,
                    stringArgs,
                    "",
                    null
                ),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.UnderListLength(limit, itemName)
                )
            );
        }

        /// <summary>
        ///     最低限必要な引数の数がコマンドの状態によって変わる場合、
        ///     既定状態の必要数より少なくても、データが示す状態での必要数を満たしていれば生成できること。
        /// </summary>
        [Test]
        public static void CreateRawTest_Success_ArgsCountForState()
        {
            // サウンド・SDB直接指定・通常再生（既定状態のファイル名指定より少ない数値引数 5 個・文字列引数 0 個）
            var numberArgs = new[] { 140, 256, 6, 0, 5 };
            var stringArgs = Array.Empty<string>();

            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandFactory.CreateRaw(
                    numberArgs,
                    0,
                    stringArgs,
                    "",
                    null
                ),
                resultValueVerifier: new ValueVerifier<EventCommand>(created =>
                    {
                        Assert.IsTrue(IsInstanceOfCommand(created, nameof(SoundPlayback)), "SoundPlayback が生成されませんでした。");
                        AssertRawData(created, numberArgs, 0, stringArgs, "");
                    }
                )
            );
        }

        #endregion

        #endregion

        #region Helper

        /// <summary>
        ///     <paramref name="command"/> が出力する生データが、指定した生データと一致することを検証する。
        /// </summary>
        private static void AssertRawData(
            EventCommand command,
            IEnumerable<int> expectedNumberArgs,
            sbyte expectedIndent,
            IEnumerable<string> expectedStringArgs,
            string expectedExpansionString
        )
        {
            CollectionAssert.AreEqual(expectedNumberArgs, command.AllNumberArgs, "数値引数が一致しません。");
            CollectionAssert.AreEqual(expectedStringArgs, command.AllStringArgs, "文字列引数が一致しません。");
            Assert.AreEqual(expectedIndent, (sbyte)command.Indent, "インデントが一致しません。");
            Assert.AreEqual(expectedExpansionString, command.ExpansionString, "拡張文字列が一致しません。");
        }

        /// <summary>
        ///     生成された <paramref name="command"/> が、名称 <paramref name="commandTypeName"/> の
        ///     イベントコマンドであるかどうかを、対応する <c>TryCast{名称}</c> メソッドで判定する。
        /// </summary>
        /// <remarks>
        ///     Factory の戻り値はラッパー型 <see cref="WodiLib.Event.EventCommand"/> であり
        ///     <see cref="object.GetType"/> では具象型を判別できないため、
        ///     公開 API である <c>TryCast{名称}</c> を用いる。
        ///     これは <see cref="EventCommandCode"/> が一意でないコマンド族
        ///     （DBManagement・Picture・KeyInput 等）も正しく判別する。
        /// </remarks>
        private static bool IsInstanceOfCommand(EventCommand command, string commandTypeName)
        {
            var tryCastMethod = typeof(EventCommand).GetMethods()
                .First(m => m.Name == "TryCast" + commandTypeName
                            && m.GetParameters().Length == 1
                            && m.GetParameters()[0].IsOut
                );

            object?[] args = { null };
            return (bool)tryCastMethod.Invoke(command, args)!;
        }

        #endregion
    }
}
