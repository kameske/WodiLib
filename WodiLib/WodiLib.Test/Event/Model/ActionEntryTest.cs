using System;
using System.Collections.Generic;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ActionEntryTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsWaitForComplete

        [Test]
        public static void IsWaitForCompleteGetAndSetTest_Success()
        {
            var instance = new ActionEntry();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ActionEntry.IsWaitForComplete),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsWaitForComplete = v,
                getter: x => x.IsWaitForComplete,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsRepeatAction

        [Test]
        public static void IsRepeatActionGetAndSetTest_Success()
        {
            var instance = new ActionEntry();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ActionEntry.IsRepeatAction),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsRepeatAction = v,
                getter: x => x.IsRepeatAction,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSkipIfCannotMove

        /// <summary>
        ///     プロパティ IsSkipIfCannotMove の取得・編集に成功すること。
        /// </summary>
        /// <remarks>
        ///     既定値が <see langword="true"/> であるため、変更を伴う検証として
        ///     <see langword="false"/> をセットする。
        /// </remarks>
        [Test]
        public static void IsSkipIfCannotMoveGetAndSetTest_Success()
        {
            var instance = new ActionEntry();
            var setItem = false;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ActionEntry.IsSkipIfCannotMove),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSkipIfCannotMove = v,
                getter: x => x.IsSkipIfCannotMove,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #endregion

        #region internal

        #region Owner

        /// <summary>
        ///     プロパティ Owner の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void OwnerGetAndSetTest_Success()
        {
            var instance = new ActionEntry();
            var setItem = TargetAddressOwner.MapEvent;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = setItem,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ActionEntry>(target =>
                    {
                        Assert.AreEqual(setItem, target.Owner);
                        Assert.AreEqual(setItem, target.CommandList.Owner);
                    }
                )
            );
        }

        /// <summary>
        ///     Owner に null をセットしても例外が発生せず、CommandList.Owner にも伝播すること。
        /// </summary>
        [Test]
        public static void OwnerSetTest_Null_Success()
        {
            var instance = new ActionEntry { Owner = TargetAddressOwner.MapEvent };

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = null,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ActionEntry>(target =>
                    {
                        Assert.AreEqual(null, target.Owner);
                        Assert.AreEqual(null, target.CommandList.Owner);
                    }
                )
            );
        }

        #endregion

        #endregion

        #endregion

        #region SettingsInterface

        [Test]
        public static void SettingInterfacePropertyTest()
        {
            IActionEntrySettings settings = CreateSettingsDto();

            _ = settings.IsWaitForComplete;
            _ = settings.IsRepeatAction;
            _ = settings.IsSkipIfCannotMove;
            _ = settings.CommandList;
            Assert.Pass();
        }

        #endregion

        #region SettingsDto

        [Test]
        public static void SettingsDtoPropertyTest()
        {
            var dto = CreateSettingsDto();

            _ = dto.IsWaitForComplete;
            _ = dto.IsRepeatAction;
            _ = dto.IsSkipIfCannotMove;
            _ = dto.CommandList;
            Assert.Pass();
        }

        #endregion

        #endregion

        #region Constructors

        #region NoParam

        [Test]
        public static void ConstructorTest_NoParam_Success()
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ActionEntry(),
                instanceVerifier: ValueVerifier<ActionEntry>.AreItemEquals(new ActionEntrySettings())
            );
        }

        #endregion

        #region SettingsDto

        [Test]
        public static void ConstructorTest_SettingsDto_Success()
        {
            var settings = CreateSettingsDto();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ActionEntry(settings),
                instanceVerifier: ValueVerifier<ActionEntry>.AreItemEquals(settings)
            );
        }

        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IActionEntrySettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ActionEntry(settings),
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
        [TestCase(nameof(ActionEntrySettings.CommandList))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ActionEntry(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        /// <summary>
        ///     設定DTOの CommandList.Settings が null の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_CommandListSettingsNull()
        {
            var settings = CreateSettingsDto() with
            {
                CommandList = new CharaMoveCommandListSettings(null!),
            };
            constructorTestHelper.ConstructorFailure(
                factory: () => new ActionEntry(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull("settings.CommandList.Settings")
                )
            );
        }

        /// <summary>
        ///     設定DTOの CommandList.Settings に null 要素が含まれる場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_CommandListHasNullItem()
        {
            var settings = CreateSettingsDto() with
            {
                CommandList = new CharaMoveCommandListSettings(
                    new List<ICharaMoveCommandSettings> { new AddValueSettings(), null! }
                ),
            };
            constructorTestHelper.ConstructorFailure(
                factory: () => new ActionEntry(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNullInList("settings.CommandList.Settings")
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region SetOptionFlag

        private static readonly object[] SetOptionFlagTest_Success_TestCaseSource =
        {
            // [setFlag, expectedWait, expectedRepeat, expectedSkip, expectedNotifyProperties]
            new object[]
            {
                (byte)(ActionEntry.FlgWaitForCompleteOn
                       | ActionEntry.FlgRepeatAction
                       | ActionEntry.FlgSkipIfCannotMove),
                true, true, true,
                new[]
                {
                    nameof(ActionEntry.IsWaitForComplete),
                    nameof(ActionEntry.IsRepeatAction),
                },
            },
            new object[]
            {
                (byte)0x00,
                false, false, false,
                new[]
                {
                    nameof(ActionEntry.IsSkipIfCannotMove),
                },
            },
            new object[]
            {
                ActionEntry.FlgWaitForCompleteOn,
                true, false, false,
                new[]
                {
                    nameof(ActionEntry.IsWaitForComplete),
                    nameof(ActionEntry.IsSkipIfCannotMove),
                },
            },
            new object[]
            {
                ActionEntry.FlgRepeatAction,
                false, true, false,
                new[]
                {
                    nameof(ActionEntry.IsRepeatAction),
                    nameof(ActionEntry.IsSkipIfCannotMove),
                },
            },
            new object[]
            {
                ActionEntry.FlgSkipIfCannotMove,
                false, false, true,
                Array.Empty<string>(),
            },
        };

        /// <summary>
        ///     SetOptionFlag が各ビットを対応するフラグへ反映し、
        ///     変更されたプロパティのみ変更通知すること。
        /// </summary>
        [TestCaseSource(nameof(SetOptionFlagTest_Success_TestCaseSource))]
        public static void SetOptionFlagTest_Success(
            byte setFlag,
            bool expectedWait,
            bool expectedRepeat,
            bool expectedSkip,
            string[] expectedNotifyProperties
        )
        {
            var instance = new ActionEntry();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetOptionFlag(setFlag),
                expectedNotifyProperties: expectedNotifyProperties,
                instanceVerifier: new ValueVerifier<ActionEntry>(target =>
                    {
                        Assert.AreEqual(expectedWait, target.IsWaitForComplete);
                        Assert.AreEqual(expectedRepeat, target.IsRepeatAction);
                        Assert.AreEqual(expectedSkip, target.IsSkipIfCannotMove);
                    }
                )
            );
        }

        #endregion

        #region ItemEquals

        #region Settings

        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new ActionEntry(CreateSettingsDto());
            IActionEntrySettings right = left;
            itemEqualsTestHelper.ItemEquals(left, right, expected: true);
        }

        [Test]
        public static void ItemEqualsTest_Settings_True_EqualityObject()
        {
            var left = new ActionEntry(CreateSettingsDto());
            IActionEntrySettings right = CreateSettingsDto();
            itemEqualsTestHelper.ItemEquals(left, right, expected: true);
        }

        [Test]
        public static void ItemEqualsTest_Settings_False_NullObject()
        {
            var left = new ActionEntry(CreateSettingsDto());
            IActionEntrySettings? right = null;
            itemEqualsTestHelper.ItemEquals(left, right, expected: false);
        }

        [TestCase(nameof(ActionEntrySettings.IsWaitForComplete))]
        [TestCase(nameof(ActionEntrySettings.IsRepeatAction))]
        [TestCase(nameof(ActionEntrySettings.IsSkipIfCannotMove))]
        [TestCase(nameof(ActionEntrySettings.CommandList))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ActionEntry(CreateSettingsDto());
            IActionEntrySettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(left, right, expected: false);
        }

        #endregion

        #endregion

        #region DeepClone

        [Test]
        public static void DeepCloneTest()
        {
            var instance = new ActionEntry(CreateSettingsDto());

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

        private static ActionEntrySettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ActionEntrySettings
            {
                IsWaitForComplete = replaceProperty != nameof(ActionEntrySettings.IsWaitForComplete)
                    ? true
                    : false,
                IsRepeatAction = replaceProperty != nameof(ActionEntrySettings.IsRepeatAction)
                    ? true
                    : false,
                IsSkipIfCannotMove = replaceProperty != nameof(ActionEntrySettings.IsSkipIfCannotMove)
                    ? true
                    : false,
                CommandList = (nullProperty == nameof(ActionEntrySettings.CommandList), replaceProperty == nameof(ActionEntrySettings.CommandList)) switch
                {
                    // 既定は空リスト。replace 時のみ 1 要素を持つ別リストにして差分を作る。
                    (  false, false) => new CharaMoveCommandListSettings(),
                    (  false, true ) => new CharaMoveCommandListSettings(
                        new List<ICharaMoveCommandSettings> { new AddValueSettings() }
                    ),
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}
