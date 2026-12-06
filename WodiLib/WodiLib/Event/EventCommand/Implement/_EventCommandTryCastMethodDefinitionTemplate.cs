using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace WodiLib.Event
{
    #region Blank

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyBlank"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBlank([NotNullWhen(true)] out ReadOnlyBlank? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Blank"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBlank([NotNullWhen(true)] out Blank? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IBlankSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBlankSettings([NotNullWhen(true)] out IBlankSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastBlankSettings([NotNullWhen(true)] out IBlankSettings? result)
            => Impl.TryCastBlankSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastBlankSettings([NotNullWhen(true)] out IBlankSettings? result)
            => MutableInstance.TryCastBlankSettings(out result);

        /// <inheritdoc/>
        public bool TryCastBlank([NotNullWhen(true)] out ReadOnlyBlank? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastBlank(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastBlankSettings([NotNullWhen(true)] out IBlankSettings? result)
            => Impl.TryCastBlankSettings(out result);

        /// <inheritdoc/>
        public bool TryCastBlank([NotNullWhen(true)] out Blank? result)
            => Impl.TryCastBlank(out result);

        bool IReadOnlyEventCommand.TryCastBlank([NotNullWhen(true)] out ReadOnlyBlank? result)
            => Impl.TryCastBlank(out result);
    }

    #endregion

    #region BreakChoiceForce

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyBreakChoiceForce"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBreakChoiceForce([NotNullWhen(true)] out ReadOnlyBreakChoiceForce? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="BreakChoiceForce"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBreakChoiceForce([NotNullWhen(true)] out BreakChoiceForce? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IBreakChoiceForceSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastBreakChoiceForceSettings([NotNullWhen(true)] out IBreakChoiceForceSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastBreakChoiceForceSettings([NotNullWhen(true)] out IBreakChoiceForceSettings? result)
            => Impl.TryCastBreakChoiceForceSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastBreakChoiceForceSettings([NotNullWhen(true)] out IBreakChoiceForceSettings? result)
            => MutableInstance.TryCastBreakChoiceForceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastBreakChoiceForce([NotNullWhen(true)] out ReadOnlyBreakChoiceForce? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastBreakChoiceForce(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastBreakChoiceForceSettings([NotNullWhen(true)] out IBreakChoiceForceSettings? result)
            => Impl.TryCastBreakChoiceForceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastBreakChoiceForce([NotNullWhen(true)] out BreakChoiceForce? result)
            => Impl.TryCastBreakChoiceForce(out result);

        bool IReadOnlyEventCommand.TryCastBreakChoiceForce([NotNullWhen(true)] out ReadOnlyBreakChoiceForce? result)
            => Impl.TryCastBreakChoiceForce(out result);
    }

    #endregion

    #region CallCommonEventById

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCallCommonEventById"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventById([NotNullWhen(true)] out ReadOnlyCallCommonEventById? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CallCommonEventById"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventById([NotNullWhen(true)] out CallCommonEventById? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICallCommonEventByIdSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventByIdSettings([NotNullWhen(true)] out ICallCommonEventByIdSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByIdSettings([NotNullWhen(true)] out ICallCommonEventByIdSettings? result)
            => Impl.TryCastCallCommonEventByIdSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByIdSettings([NotNullWhen(true)] out ICallCommonEventByIdSettings? result)
            => MutableInstance.TryCastCallCommonEventByIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCallCommonEventById([NotNullWhen(true)] out ReadOnlyCallCommonEventById? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCallCommonEventById(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByIdSettings([NotNullWhen(true)] out ICallCommonEventByIdSettings? result)
            => Impl.TryCastCallCommonEventByIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCallCommonEventById([NotNullWhen(true)] out CallCommonEventById? result)
            => Impl.TryCastCallCommonEventById(out result);

        bool IReadOnlyEventCommand.TryCastCallCommonEventById(
            [NotNullWhen(true)] out ReadOnlyCallCommonEventById? result
        )
            => Impl.TryCastCallCommonEventById(out result);
    }

    #endregion

    #region CallCommonEventByName

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCallCommonEventByName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventByName([NotNullWhen(true)] out ReadOnlyCallCommonEventByName? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CallCommonEventByName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventByName([NotNullWhen(true)] out CallCommonEventByName? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICallCommonEventByNameSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCallCommonEventByNameSettings(
            [NotNullWhen(true)] out ICallCommonEventByNameSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByNameSettings([NotNullWhen(true)] out ICallCommonEventByNameSettings? result)
            => Impl.TryCastCallCommonEventByNameSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByNameSettings([NotNullWhen(true)] out ICallCommonEventByNameSettings? result)
            => MutableInstance.TryCastCallCommonEventByNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCallCommonEventByName([NotNullWhen(true)] out ReadOnlyCallCommonEventByName? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCallCommonEventByName(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCallCommonEventByNameSettings([NotNullWhen(true)] out ICallCommonEventByNameSettings? result)
            => Impl.TryCastCallCommonEventByNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCallCommonEventByName([NotNullWhen(true)] out CallCommonEventByName? result)
            => Impl.TryCastCallCommonEventByName(out result);

        bool IReadOnlyEventCommand.TryCastCallCommonEventByName(
            [NotNullWhen(true)] out ReadOnlyCallCommonEventByName? result
        )
            => Impl.TryCastCallCommonEventByName(out result);
    }

    #endregion

    #region ChangeMapChipConfig

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChangeMapChipConfig"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeMapChipConfig([NotNullWhen(true)] out ReadOnlyChangeMapChipConfig? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChangeMapChipConfig"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeMapChipConfig([NotNullWhen(true)] out ChangeMapChipConfig? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChangeMapChipConfigSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeMapChipConfigSettings([NotNullWhen(true)] out IChangeMapChipConfigSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChangeMapChipConfigSettings([NotNullWhen(true)] out IChangeMapChipConfigSettings? result)
            => Impl.TryCastChangeMapChipConfigSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChangeMapChipConfigSettings([NotNullWhen(true)] out IChangeMapChipConfigSettings? result)
            => MutableInstance.TryCastChangeMapChipConfigSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeMapChipConfig([NotNullWhen(true)] out ReadOnlyChangeMapChipConfig? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChangeMapChipConfig(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChangeMapChipConfigSettings([NotNullWhen(true)] out IChangeMapChipConfigSettings? result)
            => Impl.TryCastChangeMapChipConfigSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeMapChipConfig([NotNullWhen(true)] out ChangeMapChipConfig? result)
            => Impl.TryCastChangeMapChipConfig(out result);

        bool IReadOnlyEventCommand.TryCastChangeMapChipConfig(
            [NotNullWhen(true)] out ReadOnlyChangeMapChipConfig? result
        )
            => Impl.TryCastChangeMapChipConfig(out result);
    }

    #endregion

    #region ChangeScreenColor

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChangeScreenColor"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeScreenColor([NotNullWhen(true)] out ReadOnlyChangeScreenColor? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChangeScreenColor"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeScreenColor([NotNullWhen(true)] out ChangeScreenColor? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChangeScreenColorSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeScreenColorSettings([NotNullWhen(true)] out IChangeScreenColorSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChangeScreenColorSettings([NotNullWhen(true)] out IChangeScreenColorSettings? result)
            => Impl.TryCastChangeScreenColorSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChangeScreenColorSettings([NotNullWhen(true)] out IChangeScreenColorSettings? result)
            => MutableInstance.TryCastChangeScreenColorSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeScreenColor([NotNullWhen(true)] out ReadOnlyChangeScreenColor? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChangeScreenColor(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChangeScreenColorSettings([NotNullWhen(true)] out IChangeScreenColorSettings? result)
            => Impl.TryCastChangeScreenColorSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeScreenColor([NotNullWhen(true)] out ChangeScreenColor? result)
            => Impl.TryCastChangeScreenColor(out result);

        bool IReadOnlyEventCommand.TryCastChangeScreenColor([NotNullWhen(true)] out ReadOnlyChangeScreenColor? result)
            => Impl.TryCastChangeScreenColor(out result);
    }

    #endregion

    #region CharacterEffect

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCharacterEffect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCharacterEffect([NotNullWhen(true)] out ReadOnlyCharacterEffect? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CharacterEffect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCharacterEffect([NotNullWhen(true)] out CharacterEffect? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICharacterEffectSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCharacterEffectSettings([NotNullWhen(true)] out ICharacterEffectSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCharacterEffectSettings([NotNullWhen(true)] out ICharacterEffectSettings? result)
            => Impl.TryCastCharacterEffectSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCharacterEffectSettings([NotNullWhen(true)] out ICharacterEffectSettings? result)
            => MutableInstance.TryCastCharacterEffectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCharacterEffect([NotNullWhen(true)] out ReadOnlyCharacterEffect? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCharacterEffect(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCharacterEffectSettings([NotNullWhen(true)] out ICharacterEffectSettings? result)
            => Impl.TryCastCharacterEffectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCharacterEffect([NotNullWhen(true)] out CharacterEffect? result)
            => Impl.TryCastCharacterEffect(out result);

        bool IReadOnlyEventCommand.TryCastCharacterEffect([NotNullWhen(true)] out ReadOnlyCharacterEffect? result)
            => Impl.TryCastCharacterEffect(out result);
    }

    #endregion

    #region CheckPoint

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCheckPoint"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCheckPoint([NotNullWhen(true)] out ReadOnlyCheckPoint? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CheckPoint"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCheckPoint([NotNullWhen(true)] out CheckPoint? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICheckPointSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCheckPointSettings([NotNullWhen(true)] out ICheckPointSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCheckPointSettings([NotNullWhen(true)] out ICheckPointSettings? result)
            => Impl.TryCastCheckPointSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCheckPointSettings([NotNullWhen(true)] out ICheckPointSettings? result)
            => MutableInstance.TryCastCheckPointSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCheckPoint([NotNullWhen(true)] out ReadOnlyCheckPoint? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCheckPoint(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCheckPointSettings([NotNullWhen(true)] out ICheckPointSettings? result)
            => Impl.TryCastCheckPointSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCheckPoint([NotNullWhen(true)] out CheckPoint? result)
            => Impl.TryCastCheckPoint(out result);

        bool IReadOnlyEventCommand.TryCastCheckPoint([NotNullWhen(true)] out ReadOnlyCheckPoint? result)
            => Impl.TryCastCheckPoint(out result);
    }

    #endregion

    #region ChoiceStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChoiceStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStart([NotNullWhen(true)] out ReadOnlyChoiceStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChoiceStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStart([NotNullWhen(true)] out ChoiceStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChoiceStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartSettings([NotNullWhen(true)] out IChoiceStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartSettings([NotNullWhen(true)] out IChoiceStartSettings? result)
            => Impl.TryCastChoiceStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartSettings([NotNullWhen(true)] out IChoiceStartSettings? result)
            => MutableInstance.TryCastChoiceStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStart([NotNullWhen(true)] out ReadOnlyChoiceStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChoiceStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartSettings([NotNullWhen(true)] out IChoiceStartSettings? result)
            => Impl.TryCastChoiceStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStart([NotNullWhen(true)] out ChoiceStart? result)
            => Impl.TryCastChoiceStart(out result);

        bool IReadOnlyEventCommand.TryCastChoiceStart([NotNullWhen(true)] out ReadOnlyChoiceStart? result)
            => Impl.TryCastChoiceStart(out result);
    }

    #endregion

    #region ChoiceStartForkingCancel

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChoiceStartForkingCancel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingCancel([NotNullWhen(true)] out ReadOnlyChoiceStartForkingCancel? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChoiceStartForkingCancel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingCancel([NotNullWhen(true)] out ChoiceStartForkingCancel? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChoiceStartForkingCancelSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingCancelSettings(
            [NotNullWhen(true)] out IChoiceStartForkingCancelSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingCancelSettings(
            [NotNullWhen(true)] out IChoiceStartForkingCancelSettings? result
        )
            => Impl.TryCastChoiceStartForkingCancelSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingCancelSettings(
            [NotNullWhen(true)] out IChoiceStartForkingCancelSettings? result
        )
            => MutableInstance.TryCastChoiceStartForkingCancelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingCancel([NotNullWhen(true)] out ReadOnlyChoiceStartForkingCancel? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChoiceStartForkingCancel(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingCancelSettings(
            [NotNullWhen(true)] out IChoiceStartForkingCancelSettings? result
        )
            => Impl.TryCastChoiceStartForkingCancelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingCancel([NotNullWhen(true)] out ChoiceStartForkingCancel? result)
            => Impl.TryCastChoiceStartForkingCancel(out result);

        bool IReadOnlyEventCommand.TryCastChoiceStartForkingCancel(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingCancel? result
        )
            => Impl.TryCastChoiceStartForkingCancel(out result);
    }

    #endregion

    #region ChoiceStartForkingForceExit

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChoiceStartForkingForceExit"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingForceExit(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingForceExit? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChoiceStartForkingForceExit"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingForceExit([NotNullWhen(true)] out ChoiceStartForkingForceExit? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChoiceStartForkingForceExitSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingForceExitSettings(
            [NotNullWhen(true)] out IChoiceStartForkingForceExitSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingForceExitSettings(
            [NotNullWhen(true)] out IChoiceStartForkingForceExitSettings? result
        )
            => Impl.TryCastChoiceStartForkingForceExitSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingForceExitSettings(
            [NotNullWhen(true)] out IChoiceStartForkingForceExitSettings? result
        )
            => MutableInstance.TryCastChoiceStartForkingForceExitSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingForceExit(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingForceExit? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChoiceStartForkingForceExit(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingForceExitSettings(
            [NotNullWhen(true)] out IChoiceStartForkingForceExitSettings? result
        )
            => Impl.TryCastChoiceStartForkingForceExitSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingForceExit([NotNullWhen(true)] out ChoiceStartForkingForceExit? result)
            => Impl.TryCastChoiceStartForkingForceExit(out result);

        bool IReadOnlyEventCommand.TryCastChoiceStartForkingForceExit(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingForceExit? result
        )
            => Impl.TryCastChoiceStartForkingForceExit(out result);
    }

    #endregion

    #region ChoiceStartForkingLeftKey

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChoiceStartForkingLeftKey"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingLeftKey([NotNullWhen(true)] out ReadOnlyChoiceStartForkingLeftKey? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChoiceStartForkingLeftKey"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingLeftKey([NotNullWhen(true)] out ChoiceStartForkingLeftKey? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChoiceStartForkingLeftKeySettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingLeftKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingLeftKeySettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingLeftKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingLeftKeySettings? result
        )
            => Impl.TryCastChoiceStartForkingLeftKeySettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingLeftKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingLeftKeySettings? result
        )
            => MutableInstance.TryCastChoiceStartForkingLeftKeySettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingLeftKey([NotNullWhen(true)] out ReadOnlyChoiceStartForkingLeftKey? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChoiceStartForkingLeftKey(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingLeftKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingLeftKeySettings? result
        )
            => Impl.TryCastChoiceStartForkingLeftKeySettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingLeftKey([NotNullWhen(true)] out ChoiceStartForkingLeftKey? result)
            => Impl.TryCastChoiceStartForkingLeftKey(out result);

        bool IReadOnlyEventCommand.TryCastChoiceStartForkingLeftKey(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingLeftKey? result
        )
            => Impl.TryCastChoiceStartForkingLeftKey(out result);
    }

    #endregion

    #region ChoiceStartForkingRightKey

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyChoiceStartForkingRightKey"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingRightKey(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingRightKey? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ChoiceStartForkingRightKey"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingRightKey([NotNullWhen(true)] out ChoiceStartForkingRightKey? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IChoiceStartForkingRightKeySettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChoiceStartForkingRightKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingRightKeySettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingRightKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingRightKeySettings? result
        )
            => Impl.TryCastChoiceStartForkingRightKeySettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingRightKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingRightKeySettings? result
        )
            => MutableInstance.TryCastChoiceStartForkingRightKeySettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingRightKey(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingRightKey? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastChoiceStartForkingRightKey(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingRightKeySettings(
            [NotNullWhen(true)] out IChoiceStartForkingRightKeySettings? result
        )
            => Impl.TryCastChoiceStartForkingRightKeySettings(out result);

        /// <inheritdoc/>
        public bool TryCastChoiceStartForkingRightKey([NotNullWhen(true)] out ChoiceStartForkingRightKey? result)
            => Impl.TryCastChoiceStartForkingRightKey(out result);

        bool IReadOnlyEventCommand.TryCastChoiceStartForkingRightKey(
            [NotNullWhen(true)] out ReadOnlyChoiceStartForkingRightKey? result
        )
            => Impl.TryCastChoiceStartForkingRightKey(out result);
    }

    #endregion

    #region ClearDebugText

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyClearDebugText"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastClearDebugText([NotNullWhen(true)] out ReadOnlyClearDebugText? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ClearDebugText"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastClearDebugText([NotNullWhen(true)] out ClearDebugText? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IClearDebugTextSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastClearDebugTextSettings([NotNullWhen(true)] out IClearDebugTextSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastClearDebugTextSettings([NotNullWhen(true)] out IClearDebugTextSettings? result)
            => Impl.TryCastClearDebugTextSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastClearDebugTextSettings([NotNullWhen(true)] out IClearDebugTextSettings? result)
            => MutableInstance.TryCastClearDebugTextSettings(out result);

        /// <inheritdoc/>
        public bool TryCastClearDebugText([NotNullWhen(true)] out ReadOnlyClearDebugText? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastClearDebugText(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastClearDebugTextSettings([NotNullWhen(true)] out IClearDebugTextSettings? result)
            => Impl.TryCastClearDebugTextSettings(out result);

        /// <inheritdoc/>
        public bool TryCastClearDebugText([NotNullWhen(true)] out ClearDebugText? result)
            => Impl.TryCastClearDebugText(out result);

        bool IReadOnlyEventCommand.TryCastClearDebugText([NotNullWhen(true)] out ReadOnlyClearDebugText? result)
            => Impl.TryCastClearDebugText(out result);
    }

    #endregion

    #region Comment

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyComment"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastComment([NotNullWhen(true)] out ReadOnlyComment? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Comment"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastComment([NotNullWhen(true)] out Comment? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICommentSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCommentSettings([NotNullWhen(true)] out ICommentSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCommentSettings([NotNullWhen(true)] out ICommentSettings? result)
            => Impl.TryCastCommentSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCommentSettings([NotNullWhen(true)] out ICommentSettings? result)
            => MutableInstance.TryCastCommentSettings(out result);

        /// <inheritdoc/>
        public bool TryCastComment([NotNullWhen(true)] out ReadOnlyComment? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastComment(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCommentSettings([NotNullWhen(true)] out ICommentSettings? result)
            => Impl.TryCastCommentSettings(out result);

        /// <inheritdoc/>
        public bool TryCastComment([NotNullWhen(true)] out Comment? result)
            => Impl.TryCastComment(out result);

        bool IReadOnlyEventCommand.TryCastComment([NotNullWhen(true)] out ReadOnlyComment? result)
            => Impl.TryCastComment(out result);
    }

    #endregion

    #region CommonEventReserve

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCommonEventReserve"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCommonEventReserve([NotNullWhen(true)] out ReadOnlyCommonEventReserve? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CommonEventReserve"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCommonEventReserve([NotNullWhen(true)] out CommonEventReserve? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICommonEventReserveSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCommonEventReserveSettings([NotNullWhen(true)] out ICommonEventReserveSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCommonEventReserveSettings([NotNullWhen(true)] out ICommonEventReserveSettings? result)
            => Impl.TryCastCommonEventReserveSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCommonEventReserveSettings([NotNullWhen(true)] out ICommonEventReserveSettings? result)
            => MutableInstance.TryCastCommonEventReserveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCommonEventReserve([NotNullWhen(true)] out ReadOnlyCommonEventReserve? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCommonEventReserve(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCommonEventReserveSettings([NotNullWhen(true)] out ICommonEventReserveSettings? result)
            => Impl.TryCastCommonEventReserveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCommonEventReserve([NotNullWhen(true)] out CommonEventReserve? result)
            => Impl.TryCastCommonEventReserve(out result);

        bool IReadOnlyEventCommand.TryCastCommonEventReserve([NotNullWhen(true)] out ReadOnlyCommonEventReserve? result)
            => Impl.TryCastCommonEventReserve(out result);
    }

    #endregion

    #region ConditionElse

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyConditionElse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionElse([NotNullWhen(true)] out ReadOnlyConditionElse? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ConditionElse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionElse([NotNullWhen(true)] out ConditionElse? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IConditionElseSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionElseSettings([NotNullWhen(true)] out IConditionElseSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastConditionElseSettings([NotNullWhen(true)] out IConditionElseSettings? result)
            => Impl.TryCastConditionElseSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionElseSettings([NotNullWhen(true)] out IConditionElseSettings? result)
            => MutableInstance.TryCastConditionElseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionElse([NotNullWhen(true)] out ReadOnlyConditionElse? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastConditionElse(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionElseSettings([NotNullWhen(true)] out IConditionElseSettings? result)
            => Impl.TryCastConditionElseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionElse([NotNullWhen(true)] out ConditionElse? result)
            => Impl.TryCastConditionElse(out result);

        bool IReadOnlyEventCommand.TryCastConditionElse([NotNullWhen(true)] out ReadOnlyConditionElse? result)
            => Impl.TryCastConditionElse(out result);
    }

    #endregion

    #region ConditionNumberStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyConditionNumberStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionNumberStart([NotNullWhen(true)] out ReadOnlyConditionNumberStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ConditionNumberStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionNumberStart([NotNullWhen(true)] out ConditionNumberStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IConditionNumberStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionNumberStartSettings([NotNullWhen(true)] out IConditionNumberStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastConditionNumberStartSettings([NotNullWhen(true)] out IConditionNumberStartSettings? result)
            => Impl.TryCastConditionNumberStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionNumberStartSettings([NotNullWhen(true)] out IConditionNumberStartSettings? result)
            => MutableInstance.TryCastConditionNumberStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionNumberStart([NotNullWhen(true)] out ReadOnlyConditionNumberStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastConditionNumberStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionNumberStartSettings([NotNullWhen(true)] out IConditionNumberStartSettings? result)
            => Impl.TryCastConditionNumberStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionNumberStart([NotNullWhen(true)] out ConditionNumberStart? result)
            => Impl.TryCastConditionNumberStart(out result);

        bool IReadOnlyEventCommand.TryCastConditionNumberStart(
            [NotNullWhen(true)] out ReadOnlyConditionNumberStart? result
        )
            => Impl.TryCastConditionNumberStart(out result);
    }

    #endregion

    #region ConditionStringStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyConditionStringStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionStringStart([NotNullWhen(true)] out ReadOnlyConditionStringStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ConditionStringStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionStringStart([NotNullWhen(true)] out ConditionStringStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IConditionStringStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastConditionStringStartSettings([NotNullWhen(true)] out IConditionStringStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastConditionStringStartSettings([NotNullWhen(true)] out IConditionStringStartSettings? result)
            => Impl.TryCastConditionStringStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionStringStartSettings([NotNullWhen(true)] out IConditionStringStartSettings? result)
            => MutableInstance.TryCastConditionStringStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionStringStart([NotNullWhen(true)] out ReadOnlyConditionStringStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastConditionStringStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastConditionStringStartSettings([NotNullWhen(true)] out IConditionStringStartSettings? result)
            => Impl.TryCastConditionStringStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastConditionStringStart([NotNullWhen(true)] out ConditionStringStart? result)
            => Impl.TryCastConditionStringStart(out result);

        bool IReadOnlyEventCommand.TryCastConditionStringStart(
            [NotNullWhen(true)] out ReadOnlyConditionStringStart? result
        )
            => Impl.TryCastConditionStringStart(out result);
    }

    #endregion

    #region CsvIO

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyCsvIO"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCsvIO([NotNullWhen(true)] out ReadOnlyCsvIO? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="CsvIO"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCsvIO([NotNullWhen(true)] out CsvIO? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ICsvIOSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastCsvIOSettings([NotNullWhen(true)] out ICsvIOSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastCsvIOSettings([NotNullWhen(true)] out ICsvIOSettings? result)
            => Impl.TryCastCsvIOSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCsvIOSettings([NotNullWhen(true)] out ICsvIOSettings? result)
            => MutableInstance.TryCastCsvIOSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCsvIO([NotNullWhen(true)] out ReadOnlyCsvIO? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastCsvIO(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastCsvIOSettings([NotNullWhen(true)] out ICsvIOSettings? result)
            => Impl.TryCastCsvIOSettings(out result);

        /// <inheritdoc/>
        public bool TryCastCsvIO([NotNullWhen(true)] out CsvIO? result)
            => Impl.TryCastCsvIO(out result);

        bool IReadOnlyEventCommand.TryCastCsvIO([NotNullWhen(true)] out ReadOnlyCsvIO? result)
            => Impl.TryCastCsvIO(out result);
    }

    #endregion

    #region DBManagementClearData

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementClearData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearData([NotNullWhen(true)] out ReadOnlyDBManagementClearData? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementClearData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearData([NotNullWhen(true)] out DBManagementClearData? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementClearDataSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearDataSettings(
            [NotNullWhen(true)] out IDBManagementClearDataSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearDataSettings([NotNullWhen(true)] out IDBManagementClearDataSettings? result)
            => Impl.TryCastDBManagementClearDataSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearDataSettings([NotNullWhen(true)] out IDBManagementClearDataSettings? result)
            => MutableInstance.TryCastDBManagementClearDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementClearData([NotNullWhen(true)] out ReadOnlyDBManagementClearData? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementClearData(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearDataSettings([NotNullWhen(true)] out IDBManagementClearDataSettings? result)
            => Impl.TryCastDBManagementClearDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementClearData([NotNullWhen(true)] out DBManagementClearData? result)
            => Impl.TryCastDBManagementClearData(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementClearData(
            [NotNullWhen(true)] out ReadOnlyDBManagementClearData? result
        )
            => Impl.TryCastDBManagementClearData(out result);
    }

    #endregion

    #region DBManagementClearField

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementClearField"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearField([NotNullWhen(true)] out ReadOnlyDBManagementClearField? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementClearField"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearField([NotNullWhen(true)] out DBManagementClearField? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementClearFieldSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementClearFieldSettings(
            [NotNullWhen(true)] out IDBManagementClearFieldSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearFieldSettings(
            [NotNullWhen(true)] out IDBManagementClearFieldSettings? result
        )
            => Impl.TryCastDBManagementClearFieldSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearFieldSettings(
            [NotNullWhen(true)] out IDBManagementClearFieldSettings? result
        )
            => MutableInstance.TryCastDBManagementClearFieldSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementClearField([NotNullWhen(true)] out ReadOnlyDBManagementClearField? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementClearField(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementClearFieldSettings(
            [NotNullWhen(true)] out IDBManagementClearFieldSettings? result
        )
            => Impl.TryCastDBManagementClearFieldSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementClearField([NotNullWhen(true)] out DBManagementClearField? result)
            => Impl.TryCastDBManagementClearField(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementClearField(
            [NotNullWhen(true)] out ReadOnlyDBManagementClearField? result
        )
            => Impl.TryCastDBManagementClearField(out result);
    }

    #endregion

    #region DBManagementGetDataId

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetDataId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataId([NotNullWhen(true)] out ReadOnlyDBManagementGetDataId? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetDataId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataId([NotNullWhen(true)] out DBManagementGetDataId? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetDataIdSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataIdSettings(
            [NotNullWhen(true)] out IDBManagementGetDataIdSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataIdSettings([NotNullWhen(true)] out IDBManagementGetDataIdSettings? result)
            => Impl.TryCastDBManagementGetDataIdSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataIdSettings([NotNullWhen(true)] out IDBManagementGetDataIdSettings? result)
            => MutableInstance.TryCastDBManagementGetDataIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataId([NotNullWhen(true)] out ReadOnlyDBManagementGetDataId? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetDataId(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataIdSettings([NotNullWhen(true)] out IDBManagementGetDataIdSettings? result)
            => Impl.TryCastDBManagementGetDataIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataId([NotNullWhen(true)] out DBManagementGetDataId? result)
            => Impl.TryCastDBManagementGetDataId(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetDataId(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetDataId? result
        )
            => Impl.TryCastDBManagementGetDataId(out result);
    }

    #endregion

    #region DBManagementGetDataLength

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetDataLength"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataLength([NotNullWhen(true)] out ReadOnlyDBManagementGetDataLength? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetDataLength"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataLength([NotNullWhen(true)] out DBManagementGetDataLength? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetDataLengthSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetDataLengthSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetDataLengthSettings? result
        )
            => Impl.TryCastDBManagementGetDataLengthSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetDataLengthSettings? result
        )
            => MutableInstance.TryCastDBManagementGetDataLengthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataLength([NotNullWhen(true)] out ReadOnlyDBManagementGetDataLength? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetDataLength(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetDataLengthSettings? result
        )
            => Impl.TryCastDBManagementGetDataLengthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataLength([NotNullWhen(true)] out DBManagementGetDataLength? result)
            => Impl.TryCastDBManagementGetDataLength(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetDataLength(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetDataLength? result
        )
            => Impl.TryCastDBManagementGetDataLength(out result);
    }

    #endregion

    #region DBManagementGetDataName

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetDataName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataName([NotNullWhen(true)] out ReadOnlyDBManagementGetDataName? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetDataName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataName([NotNullWhen(true)] out DBManagementGetDataName? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetDataNameSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetDataNameSettings(
            [NotNullWhen(true)] out IDBManagementGetDataNameSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataNameSettings(
            [NotNullWhen(true)] out IDBManagementGetDataNameSettings? result
        )
            => Impl.TryCastDBManagementGetDataNameSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataNameSettings(
            [NotNullWhen(true)] out IDBManagementGetDataNameSettings? result
        )
            => MutableInstance.TryCastDBManagementGetDataNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataName([NotNullWhen(true)] out ReadOnlyDBManagementGetDataName? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetDataName(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataNameSettings(
            [NotNullWhen(true)] out IDBManagementGetDataNameSettings? result
        )
            => Impl.TryCastDBManagementGetDataNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetDataName([NotNullWhen(true)] out DBManagementGetDataName? result)
            => Impl.TryCastDBManagementGetDataName(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetDataName(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetDataName? result
        )
            => Impl.TryCastDBManagementGetDataName(out result);
    }

    #endregion

    #region DBManagementGetFieldId

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetFieldId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldId([NotNullWhen(true)] out ReadOnlyDBManagementGetFieldId? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetFieldId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldId([NotNullWhen(true)] out DBManagementGetFieldId? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetFieldIdSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldIdSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldIdSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldIdSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldIdSettings? result
        )
            => Impl.TryCastDBManagementGetFieldIdSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldIdSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldIdSettings? result
        )
            => MutableInstance.TryCastDBManagementGetFieldIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldId([NotNullWhen(true)] out ReadOnlyDBManagementGetFieldId? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetFieldId(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldIdSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldIdSettings? result
        )
            => Impl.TryCastDBManagementGetFieldIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldId([NotNullWhen(true)] out DBManagementGetFieldId? result)
            => Impl.TryCastDBManagementGetFieldId(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetFieldId(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetFieldId? result
        )
            => Impl.TryCastDBManagementGetFieldId(out result);
    }

    #endregion

    #region DBManagementGetFieldLength

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetFieldLength"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldLength(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetFieldLength? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetFieldLength"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldLength([NotNullWhen(true)] out DBManagementGetFieldLength? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetFieldLengthSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldLengthSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldLengthSettings? result
        )
            => Impl.TryCastDBManagementGetFieldLengthSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldLengthSettings? result
        )
            => MutableInstance.TryCastDBManagementGetFieldLengthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldLength(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetFieldLength? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetFieldLength(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldLengthSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldLengthSettings? result
        )
            => Impl.TryCastDBManagementGetFieldLengthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldLength([NotNullWhen(true)] out DBManagementGetFieldLength? result)
            => Impl.TryCastDBManagementGetFieldLength(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetFieldLength(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetFieldLength? result
        )
            => Impl.TryCastDBManagementGetFieldLength(out result);
    }

    #endregion

    #region DBManagementGetFieldName

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetFieldName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldName([NotNullWhen(true)] out ReadOnlyDBManagementGetFieldName? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetFieldName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldName([NotNullWhen(true)] out DBManagementGetFieldName? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetFieldNameSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetFieldNameSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldNameSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldNameSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldNameSettings? result
        )
            => Impl.TryCastDBManagementGetFieldNameSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldNameSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldNameSettings? result
        )
            => MutableInstance.TryCastDBManagementGetFieldNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldName([NotNullWhen(true)] out ReadOnlyDBManagementGetFieldName? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetFieldName(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldNameSettings(
            [NotNullWhen(true)] out IDBManagementGetFieldNameSettings? result
        )
            => Impl.TryCastDBManagementGetFieldNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetFieldName([NotNullWhen(true)] out DBManagementGetFieldName? result)
            => Impl.TryCastDBManagementGetFieldName(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetFieldName(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetFieldName? result
        )
            => Impl.TryCastDBManagementGetFieldName(out result);
    }

    #endregion

    #region DBManagementGetTypeId

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetTypeId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeId([NotNullWhen(true)] out ReadOnlyDBManagementGetTypeId? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetTypeId"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeId([NotNullWhen(true)] out DBManagementGetTypeId? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetTypeIdSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeIdSettings(
            [NotNullWhen(true)] out IDBManagementGetTypeIdSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeIdSettings([NotNullWhen(true)] out IDBManagementGetTypeIdSettings? result)
            => Impl.TryCastDBManagementGetTypeIdSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeIdSettings([NotNullWhen(true)] out IDBManagementGetTypeIdSettings? result)
            => MutableInstance.TryCastDBManagementGetTypeIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeId([NotNullWhen(true)] out ReadOnlyDBManagementGetTypeId? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetTypeId(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeIdSettings([NotNullWhen(true)] out IDBManagementGetTypeIdSettings? result)
            => Impl.TryCastDBManagementGetTypeIdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeId([NotNullWhen(true)] out DBManagementGetTypeId? result)
            => Impl.TryCastDBManagementGetTypeId(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetTypeId(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetTypeId? result
        )
            => Impl.TryCastDBManagementGetTypeId(out result);
    }

    #endregion

    #region DBManagementGetTypeName

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementGetTypeName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeName([NotNullWhen(true)] out ReadOnlyDBManagementGetTypeName? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementGetTypeName"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeName([NotNullWhen(true)] out DBManagementGetTypeName? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementGetTypeNameSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementGetTypeNameSettings(
            [NotNullWhen(true)] out IDBManagementGetTypeNameSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeNameSettings(
            [NotNullWhen(true)] out IDBManagementGetTypeNameSettings? result
        )
            => Impl.TryCastDBManagementGetTypeNameSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeNameSettings(
            [NotNullWhen(true)] out IDBManagementGetTypeNameSettings? result
        )
            => MutableInstance.TryCastDBManagementGetTypeNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeName([NotNullWhen(true)] out ReadOnlyDBManagementGetTypeName? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementGetTypeName(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeNameSettings(
            [NotNullWhen(true)] out IDBManagementGetTypeNameSettings? result
        )
            => Impl.TryCastDBManagementGetTypeNameSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementGetTypeName([NotNullWhen(true)] out DBManagementGetTypeName? result)
            => Impl.TryCastDBManagementGetTypeName(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementGetTypeName(
            [NotNullWhen(true)] out ReadOnlyDBManagementGetTypeName? result
        )
            => Impl.TryCastDBManagementGetTypeName(out result);
    }

    #endregion

    #region DBManagementInputNumber

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementInputNumber"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputNumber([NotNullWhen(true)] out ReadOnlyDBManagementInputNumber? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementInputNumber"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputNumber([NotNullWhen(true)] out DBManagementInputNumber? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementInputNumberSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputNumberSettings(
            [NotNullWhen(true)] out IDBManagementInputNumberSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputNumberSettings(
            [NotNullWhen(true)] out IDBManagementInputNumberSettings? result
        )
            => Impl.TryCastDBManagementInputNumberSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputNumberSettings(
            [NotNullWhen(true)] out IDBManagementInputNumberSettings? result
        )
            => MutableInstance.TryCastDBManagementInputNumberSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementInputNumber([NotNullWhen(true)] out ReadOnlyDBManagementInputNumber? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementInputNumber(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputNumberSettings(
            [NotNullWhen(true)] out IDBManagementInputNumberSettings? result
        )
            => Impl.TryCastDBManagementInputNumberSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementInputNumber([NotNullWhen(true)] out DBManagementInputNumber? result)
            => Impl.TryCastDBManagementInputNumber(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementInputNumber(
            [NotNullWhen(true)] out ReadOnlyDBManagementInputNumber? result
        )
            => Impl.TryCastDBManagementInputNumber(out result);
    }

    #endregion

    #region DBManagementInputString

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementInputString"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputString([NotNullWhen(true)] out ReadOnlyDBManagementInputString? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementInputString"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputString([NotNullWhen(true)] out DBManagementInputString? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementInputStringSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementInputStringSettings(
            [NotNullWhen(true)] out IDBManagementInputStringSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputStringSettings(
            [NotNullWhen(true)] out IDBManagementInputStringSettings? result
        )
            => Impl.TryCastDBManagementInputStringSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputStringSettings(
            [NotNullWhen(true)] out IDBManagementInputStringSettings? result
        )
            => MutableInstance.TryCastDBManagementInputStringSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementInputString([NotNullWhen(true)] out ReadOnlyDBManagementInputString? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementInputString(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementInputStringSettings(
            [NotNullWhen(true)] out IDBManagementInputStringSettings? result
        )
            => Impl.TryCastDBManagementInputStringSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementInputString([NotNullWhen(true)] out DBManagementInputString? result)
            => Impl.TryCastDBManagementInputString(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementInputString(
            [NotNullWhen(true)] out ReadOnlyDBManagementInputString? result
        )
            => Impl.TryCastDBManagementInputString(out result);
    }

    #endregion

    #region DBManagementOutput

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDBManagementOutput"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementOutput([NotNullWhen(true)] out ReadOnlyDBManagementOutput? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DBManagementOutput"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementOutput([NotNullWhen(true)] out DBManagementOutput? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDBManagementOutputSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDBManagementOutputSettings([NotNullWhen(true)] out IDBManagementOutputSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementOutputSettings([NotNullWhen(true)] out IDBManagementOutputSettings? result)
            => Impl.TryCastDBManagementOutputSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementOutputSettings([NotNullWhen(true)] out IDBManagementOutputSettings? result)
            => MutableInstance.TryCastDBManagementOutputSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementOutput([NotNullWhen(true)] out ReadOnlyDBManagementOutput? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDBManagementOutput(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDBManagementOutputSettings([NotNullWhen(true)] out IDBManagementOutputSettings? result)
            => Impl.TryCastDBManagementOutputSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDBManagementOutput([NotNullWhen(true)] out DBManagementOutput? result)
            => Impl.TryCastDBManagementOutput(out result);

        bool IReadOnlyEventCommand.TryCastDBManagementOutput([NotNullWhen(true)] out ReadOnlyDBManagementOutput? result)
            => Impl.TryCastDBManagementOutput(out result);
    }

    #endregion

    #region DebugText

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDebugText"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDebugText([NotNullWhen(true)] out ReadOnlyDebugText? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DebugText"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDebugText([NotNullWhen(true)] out DebugText? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDebugTextSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDebugTextSettings([NotNullWhen(true)] out IDebugTextSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDebugTextSettings([NotNullWhen(true)] out IDebugTextSettings? result)
            => Impl.TryCastDebugTextSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDebugTextSettings([NotNullWhen(true)] out IDebugTextSettings? result)
            => MutableInstance.TryCastDebugTextSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDebugText([NotNullWhen(true)] out ReadOnlyDebugText? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDebugText(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDebugTextSettings([NotNullWhen(true)] out IDebugTextSettings? result)
            => Impl.TryCastDebugTextSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDebugText([NotNullWhen(true)] out DebugText? result)
            => Impl.TryCastDebugText(out result);

        bool IReadOnlyEventCommand.TryCastDebugText([NotNullWhen(true)] out ReadOnlyDebugText? result)
            => Impl.TryCastDebugText(out result);
    }

    #endregion

    #region DeviceInputControl

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDeviceInputControl"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDeviceInputControl([NotNullWhen(true)] out ReadOnlyDeviceInputControl? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="DeviceInputControl"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDeviceInputControl([NotNullWhen(true)] out DeviceInputControl? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDeviceInputControlSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDeviceInputControlSettings([NotNullWhen(true)] out IDeviceInputControlSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDeviceInputControlSettings([NotNullWhen(true)] out IDeviceInputControlSettings? result)
            => Impl.TryCastDeviceInputControlSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDeviceInputControlSettings([NotNullWhen(true)] out IDeviceInputControlSettings? result)
            => MutableInstance.TryCastDeviceInputControlSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDeviceInputControl([NotNullWhen(true)] out ReadOnlyDeviceInputControl? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDeviceInputControl(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDeviceInputControlSettings([NotNullWhen(true)] out IDeviceInputControlSettings? result)
            => Impl.TryCastDeviceInputControlSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDeviceInputControl([NotNullWhen(true)] out DeviceInputControl? result)
            => Impl.TryCastDeviceInputControl(out result);

        bool IReadOnlyEventCommand.TryCastDeviceInputControl([NotNullWhen(true)] out ReadOnlyDeviceInputControl? result)
            => Impl.TryCastDeviceInputControl(out result);
    }

    #endregion

    #region Download

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyDownload"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDownload([NotNullWhen(true)] out ReadOnlyDownload? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Download"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDownload([NotNullWhen(true)] out Download? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IDownloadSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastDownloadSettings([NotNullWhen(true)] out IDownloadSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastDownloadSettings([NotNullWhen(true)] out IDownloadSettings? result)
            => Impl.TryCastDownloadSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDownloadSettings([NotNullWhen(true)] out IDownloadSettings? result)
            => MutableInstance.TryCastDownloadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDownload([NotNullWhen(true)] out ReadOnlyDownload? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastDownload(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastDownloadSettings([NotNullWhen(true)] out IDownloadSettings? result)
            => Impl.TryCastDownloadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastDownload([NotNullWhen(true)] out Download? result)
            => Impl.TryCastDownload(out result);

        bool IReadOnlyEventCommand.TryCastDownload([NotNullWhen(true)] out ReadOnlyDownload? result)
            => Impl.TryCastDownload(out result);
    }

    #endregion

    #region EraseEvent

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyEraseEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastEraseEvent([NotNullWhen(true)] out ReadOnlyEraseEvent? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="EraseEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastEraseEvent([NotNullWhen(true)] out EraseEvent? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IEraseEventSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastEraseEventSettings([NotNullWhen(true)] out IEraseEventSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastEraseEventSettings([NotNullWhen(true)] out IEraseEventSettings? result)
            => Impl.TryCastEraseEventSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastEraseEventSettings([NotNullWhen(true)] out IEraseEventSettings? result)
            => MutableInstance.TryCastEraseEventSettings(out result);

        /// <inheritdoc/>
        public bool TryCastEraseEvent([NotNullWhen(true)] out ReadOnlyEraseEvent? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastEraseEvent(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastEraseEventSettings([NotNullWhen(true)] out IEraseEventSettings? result)
            => Impl.TryCastEraseEventSettings(out result);

        /// <inheritdoc/>
        public bool TryCastEraseEvent([NotNullWhen(true)] out EraseEvent? result)
            => Impl.TryCastEraseEvent(out result);

        bool IReadOnlyEventCommand.TryCastEraseEvent([NotNullWhen(true)] out ReadOnlyEraseEvent? result)
            => Impl.TryCastEraseEvent(out result);
    }

    #endregion

    #region ExecutionTransition

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyExecutionTransition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastExecutionTransition([NotNullWhen(true)] out ReadOnlyExecutionTransition? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ExecutionTransition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastExecutionTransition([NotNullWhen(true)] out ExecutionTransition? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IExecutionTransitionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastExecutionTransitionSettings([NotNullWhen(true)] out IExecutionTransitionSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastExecutionTransitionSettings([NotNullWhen(true)] out IExecutionTransitionSettings? result)
            => Impl.TryCastExecutionTransitionSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastExecutionTransitionSettings([NotNullWhen(true)] out IExecutionTransitionSettings? result)
            => MutableInstance.TryCastExecutionTransitionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastExecutionTransition([NotNullWhen(true)] out ReadOnlyExecutionTransition? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastExecutionTransition(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastExecutionTransitionSettings([NotNullWhen(true)] out IExecutionTransitionSettings? result)
            => Impl.TryCastExecutionTransitionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastExecutionTransition([NotNullWhen(true)] out ExecutionTransition? result)
            => Impl.TryCastExecutionTransition(out result);

        bool IReadOnlyEventCommand.TryCastExecutionTransition(
            [NotNullWhen(true)] out ReadOnlyExecutionTransition? result
        )
            => Impl.TryCastExecutionTransition(out result);
    }

    #endregion

    #region ForceExitEvent

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyForceExitEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForceExitEvent([NotNullWhen(true)] out ReadOnlyForceExitEvent? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ForceExitEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForceExitEvent([NotNullWhen(true)] out ForceExitEvent? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IForceExitEventSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForceExitEventSettings([NotNullWhen(true)] out IForceExitEventSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastForceExitEventSettings([NotNullWhen(true)] out IForceExitEventSettings? result)
            => Impl.TryCastForceExitEventSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForceExitEventSettings([NotNullWhen(true)] out IForceExitEventSettings? result)
            => MutableInstance.TryCastForceExitEventSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForceExitEvent([NotNullWhen(true)] out ReadOnlyForceExitEvent? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastForceExitEvent(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForceExitEventSettings([NotNullWhen(true)] out IForceExitEventSettings? result)
            => Impl.TryCastForceExitEventSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForceExitEvent([NotNullWhen(true)] out ForceExitEvent? result)
            => Impl.TryCastForceExitEvent(out result);

        bool IReadOnlyEventCommand.TryCastForceExitEvent([NotNullWhen(true)] out ReadOnlyForceExitEvent? result)
            => Impl.TryCastForceExitEvent(out result);
    }

    #endregion

    #region ForkEnd

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyForkEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkEnd([NotNullWhen(true)] out ReadOnlyForkEnd? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ForkEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkEnd([NotNullWhen(true)] out ForkEnd? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IForkEndSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkEndSettings([NotNullWhen(true)] out IForkEndSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastForkEndSettings([NotNullWhen(true)] out IForkEndSettings? result)
            => Impl.TryCastForkEndSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForkEndSettings([NotNullWhen(true)] out IForkEndSettings? result)
            => MutableInstance.TryCastForkEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForkEnd([NotNullWhen(true)] out ReadOnlyForkEnd? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastForkEnd(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForkEndSettings([NotNullWhen(true)] out IForkEndSettings? result)
            => Impl.TryCastForkEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForkEnd([NotNullWhen(true)] out ForkEnd? result)
            => Impl.TryCastForkEnd(out result);

        bool IReadOnlyEventCommand.TryCastForkEnd([NotNullWhen(true)] out ReadOnlyForkEnd? result)
            => Impl.TryCastForkEnd(out result);
    }

    #endregion

    #region ForkStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyForkStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkStart([NotNullWhen(true)] out ReadOnlyForkStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ForkStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkStart([NotNullWhen(true)] out ForkStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IForkStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastForkStartSettings([NotNullWhen(true)] out IForkStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastForkStartSettings([NotNullWhen(true)] out IForkStartSettings? result)
            => Impl.TryCastForkStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForkStartSettings([NotNullWhen(true)] out IForkStartSettings? result)
            => MutableInstance.TryCastForkStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForkStart([NotNullWhen(true)] out ReadOnlyForkStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastForkStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastForkStartSettings([NotNullWhen(true)] out IForkStartSettings? result)
            => Impl.TryCastForkStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastForkStart([NotNullWhen(true)] out ForkStart? result)
            => Impl.TryCastForkStart(out result);

        bool IReadOnlyEventCommand.TryCastForkStart([NotNullWhen(true)] out ReadOnlyForkStart? result)
            => Impl.TryCastForkStart(out result);
    }

    #endregion

    #region GameEnd

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyGameEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGameEnd([NotNullWhen(true)] out ReadOnlyGameEnd? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="GameEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGameEnd([NotNullWhen(true)] out GameEnd? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IGameEndSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGameEndSettings([NotNullWhen(true)] out IGameEndSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastGameEndSettings([NotNullWhen(true)] out IGameEndSettings? result)
            => Impl.TryCastGameEndSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastGameEndSettings([NotNullWhen(true)] out IGameEndSettings? result)
            => MutableInstance.TryCastGameEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastGameEnd([NotNullWhen(true)] out ReadOnlyGameEnd? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastGameEnd(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastGameEndSettings([NotNullWhen(true)] out IGameEndSettings? result)
            => Impl.TryCastGameEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastGameEnd([NotNullWhen(true)] out GameEnd? result)
            => Impl.TryCastGameEnd(out result);

        bool IReadOnlyEventCommand.TryCastGameEnd([NotNullWhen(true)] out ReadOnlyGameEnd? result)
            => Impl.TryCastGameEnd(out result);
    }

    #endregion

    #region GoToTitleScreen

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyGoToTitleScreen"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGoToTitleScreen([NotNullWhen(true)] out ReadOnlyGoToTitleScreen? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="GoToTitleScreen"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGoToTitleScreen([NotNullWhen(true)] out GoToTitleScreen? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IGoToTitleScreenSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastGoToTitleScreenSettings([NotNullWhen(true)] out IGoToTitleScreenSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastGoToTitleScreenSettings([NotNullWhen(true)] out IGoToTitleScreenSettings? result)
            => Impl.TryCastGoToTitleScreenSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastGoToTitleScreenSettings([NotNullWhen(true)] out IGoToTitleScreenSettings? result)
            => MutableInstance.TryCastGoToTitleScreenSettings(out result);

        /// <inheritdoc/>
        public bool TryCastGoToTitleScreen([NotNullWhen(true)] out ReadOnlyGoToTitleScreen? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastGoToTitleScreen(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastGoToTitleScreenSettings([NotNullWhen(true)] out IGoToTitleScreenSettings? result)
            => Impl.TryCastGoToTitleScreenSettings(out result);

        /// <inheritdoc/>
        public bool TryCastGoToTitleScreen([NotNullWhen(true)] out GoToTitleScreen? result)
            => Impl.TryCastGoToTitleScreen(out result);

        bool IReadOnlyEventCommand.TryCastGoToTitleScreen([NotNullWhen(true)] out ReadOnlyGoToTitleScreen? result)
            => Impl.TryCastGoToTitleScreen(out result);
    }

    #endregion

    #region HaltNonPictureUpdate

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyHaltNonPictureUpdate"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastHaltNonPictureUpdate([NotNullWhen(true)] out ReadOnlyHaltNonPictureUpdate? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="HaltNonPictureUpdate"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastHaltNonPictureUpdate([NotNullWhen(true)] out HaltNonPictureUpdate? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IHaltNonPictureUpdateSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastHaltNonPictureUpdateSettings([NotNullWhen(true)] out IHaltNonPictureUpdateSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastHaltNonPictureUpdateSettings([NotNullWhen(true)] out IHaltNonPictureUpdateSettings? result)
            => Impl.TryCastHaltNonPictureUpdateSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastHaltNonPictureUpdateSettings([NotNullWhen(true)] out IHaltNonPictureUpdateSettings? result)
            => MutableInstance.TryCastHaltNonPictureUpdateSettings(out result);

        /// <inheritdoc/>
        public bool TryCastHaltNonPictureUpdate([NotNullWhen(true)] out ReadOnlyHaltNonPictureUpdate? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastHaltNonPictureUpdate(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastHaltNonPictureUpdateSettings([NotNullWhen(true)] out IHaltNonPictureUpdateSettings? result)
            => Impl.TryCastHaltNonPictureUpdateSettings(out result);

        /// <inheritdoc/>
        public bool TryCastHaltNonPictureUpdate([NotNullWhen(true)] out HaltNonPictureUpdate? result)
            => Impl.TryCastHaltNonPictureUpdate(out result);

        bool IReadOnlyEventCommand.TryCastHaltNonPictureUpdate(
            [NotNullWhen(true)] out ReadOnlyHaltNonPictureUpdate? result
        )
            => Impl.TryCastHaltNonPictureUpdate(out result);
    }

    #endregion

    #region JumpToLabel

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyJumpToLabel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastJumpToLabel([NotNullWhen(true)] out ReadOnlyJumpToLabel? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="JumpToLabel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastJumpToLabel([NotNullWhen(true)] out JumpToLabel? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IJumpToLabelSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastJumpToLabelSettings([NotNullWhen(true)] out IJumpToLabelSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastJumpToLabelSettings([NotNullWhen(true)] out IJumpToLabelSettings? result)
            => Impl.TryCastJumpToLabelSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastJumpToLabelSettings([NotNullWhen(true)] out IJumpToLabelSettings? result)
            => MutableInstance.TryCastJumpToLabelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastJumpToLabel([NotNullWhen(true)] out ReadOnlyJumpToLabel? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastJumpToLabel(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastJumpToLabelSettings([NotNullWhen(true)] out IJumpToLabelSettings? result)
            => Impl.TryCastJumpToLabelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastJumpToLabel([NotNullWhen(true)] out JumpToLabel? result)
            => Impl.TryCastJumpToLabel(out result);

        bool IReadOnlyEventCommand.TryCastJumpToLabel([NotNullWhen(true)] out ReadOnlyJumpToLabel? result)
            => Impl.TryCastJumpToLabel(out result);
    }

    #endregion

    #region KeyInputAutoBasic

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputAutoBasic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoBasic([NotNullWhen(true)] out ReadOnlyKeyInputAutoBasic? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputAutoBasic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoBasic([NotNullWhen(true)] out KeyInputAutoBasic? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputAutoBasicSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoBasicSettings([NotNullWhen(true)] out IKeyInputAutoBasicSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoBasicSettings([NotNullWhen(true)] out IKeyInputAutoBasicSettings? result)
            => Impl.TryCastKeyInputAutoBasicSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoBasicSettings([NotNullWhen(true)] out IKeyInputAutoBasicSettings? result)
            => MutableInstance.TryCastKeyInputAutoBasicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoBasic([NotNullWhen(true)] out ReadOnlyKeyInputAutoBasic? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputAutoBasic(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoBasicSettings([NotNullWhen(true)] out IKeyInputAutoBasicSettings? result)
            => Impl.TryCastKeyInputAutoBasicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoBasic([NotNullWhen(true)] out KeyInputAutoBasic? result)
            => Impl.TryCastKeyInputAutoBasic(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputAutoBasic([NotNullWhen(true)] out ReadOnlyKeyInputAutoBasic? result)
            => Impl.TryCastKeyInputAutoBasic(out result);
    }

    #endregion

    #region KeyInputAutoKeyboard

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputAutoKeyboard"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoKeyboard([NotNullWhen(true)] out ReadOnlyKeyInputAutoKeyboard? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputAutoKeyboard"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoKeyboard([NotNullWhen(true)] out KeyInputAutoKeyboard? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputAutoKeyboardSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoKeyboardSettings([NotNullWhen(true)] out IKeyInputAutoKeyboardSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoKeyboardSettings([NotNullWhen(true)] out IKeyInputAutoKeyboardSettings? result)
            => Impl.TryCastKeyInputAutoKeyboardSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoKeyboardSettings([NotNullWhen(true)] out IKeyInputAutoKeyboardSettings? result)
            => MutableInstance.TryCastKeyInputAutoKeyboardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoKeyboard([NotNullWhen(true)] out ReadOnlyKeyInputAutoKeyboard? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputAutoKeyboard(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoKeyboardSettings([NotNullWhen(true)] out IKeyInputAutoKeyboardSettings? result)
            => Impl.TryCastKeyInputAutoKeyboardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoKeyboard([NotNullWhen(true)] out KeyInputAutoKeyboard? result)
            => Impl.TryCastKeyInputAutoKeyboard(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputAutoKeyboard(
            [NotNullWhen(true)] out ReadOnlyKeyInputAutoKeyboard? result
        )
            => Impl.TryCastKeyInputAutoKeyboard(out result);
    }

    #endregion

    #region KeyInputAutoMouse

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputAutoMouse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoMouse([NotNullWhen(true)] out ReadOnlyKeyInputAutoMouse? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputAutoMouse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoMouse([NotNullWhen(true)] out KeyInputAutoMouse? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputAutoMouseSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputAutoMouseSettings([NotNullWhen(true)] out IKeyInputAutoMouseSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoMouseSettings([NotNullWhen(true)] out IKeyInputAutoMouseSettings? result)
            => Impl.TryCastKeyInputAutoMouseSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoMouseSettings([NotNullWhen(true)] out IKeyInputAutoMouseSettings? result)
            => MutableInstance.TryCastKeyInputAutoMouseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoMouse([NotNullWhen(true)] out ReadOnlyKeyInputAutoMouse? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputAutoMouse(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputAutoMouseSettings([NotNullWhen(true)] out IKeyInputAutoMouseSettings? result)
            => Impl.TryCastKeyInputAutoMouseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputAutoMouse([NotNullWhen(true)] out KeyInputAutoMouse? result)
            => Impl.TryCastKeyInputAutoMouse(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputAutoMouse([NotNullWhen(true)] out ReadOnlyKeyInputAutoMouse? result)
            => Impl.TryCastKeyInputAutoMouse(out result);
    }

    #endregion

    #region KeyInputBasic

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputBasic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputBasic([NotNullWhen(true)] out ReadOnlyKeyInputBasic? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputBasic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputBasic([NotNullWhen(true)] out KeyInputBasic? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputBasicSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputBasicSettings([NotNullWhen(true)] out IKeyInputBasicSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputBasicSettings([NotNullWhen(true)] out IKeyInputBasicSettings? result)
            => Impl.TryCastKeyInputBasicSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputBasicSettings([NotNullWhen(true)] out IKeyInputBasicSettings? result)
            => MutableInstance.TryCastKeyInputBasicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputBasic([NotNullWhen(true)] out ReadOnlyKeyInputBasic? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputBasic(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputBasicSettings([NotNullWhen(true)] out IKeyInputBasicSettings? result)
            => Impl.TryCastKeyInputBasicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputBasic([NotNullWhen(true)] out KeyInputBasic? result)
            => Impl.TryCastKeyInputBasic(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputBasic([NotNullWhen(true)] out ReadOnlyKeyInputBasic? result)
            => Impl.TryCastKeyInputBasic(out result);
    }

    #endregion

    #region KeyInputKeyboard

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputKeyboard"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputKeyboard([NotNullWhen(true)] out ReadOnlyKeyInputKeyboard? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputKeyboard"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputKeyboard([NotNullWhen(true)] out KeyInputKeyboard? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputKeyboardSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputKeyboardSettings([NotNullWhen(true)] out IKeyInputKeyboardSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputKeyboardSettings([NotNullWhen(true)] out IKeyInputKeyboardSettings? result)
            => Impl.TryCastKeyInputKeyboardSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputKeyboardSettings([NotNullWhen(true)] out IKeyInputKeyboardSettings? result)
            => MutableInstance.TryCastKeyInputKeyboardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputKeyboard([NotNullWhen(true)] out ReadOnlyKeyInputKeyboard? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputKeyboard(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputKeyboardSettings([NotNullWhen(true)] out IKeyInputKeyboardSettings? result)
            => Impl.TryCastKeyInputKeyboardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputKeyboard([NotNullWhen(true)] out KeyInputKeyboard? result)
            => Impl.TryCastKeyInputKeyboard(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputKeyboard([NotNullWhen(true)] out ReadOnlyKeyInputKeyboard? result)
            => Impl.TryCastKeyInputKeyboard(out result);
    }

    #endregion

    #region KeyInputMouse

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputMouse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputMouse([NotNullWhen(true)] out ReadOnlyKeyInputMouse? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputMouse"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputMouse([NotNullWhen(true)] out KeyInputMouse? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputMouseSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputMouseSettings([NotNullWhen(true)] out IKeyInputMouseSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputMouseSettings([NotNullWhen(true)] out IKeyInputMouseSettings? result)
            => Impl.TryCastKeyInputMouseSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputMouseSettings([NotNullWhen(true)] out IKeyInputMouseSettings? result)
            => MutableInstance.TryCastKeyInputMouseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputMouse([NotNullWhen(true)] out ReadOnlyKeyInputMouse? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputMouse(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputMouseSettings([NotNullWhen(true)] out IKeyInputMouseSettings? result)
            => Impl.TryCastKeyInputMouseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputMouse([NotNullWhen(true)] out KeyInputMouse? result)
            => Impl.TryCastKeyInputMouse(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputMouse([NotNullWhen(true)] out ReadOnlyKeyInputMouse? result)
            => Impl.TryCastKeyInputMouse(out result);
    }

    #endregion

    #region KeyInputPad

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyKeyInputPad"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputPad([NotNullWhen(true)] out ReadOnlyKeyInputPad? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="KeyInputPad"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputPad([NotNullWhen(true)] out KeyInputPad? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IKeyInputPadSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastKeyInputPadSettings([NotNullWhen(true)] out IKeyInputPadSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputPadSettings([NotNullWhen(true)] out IKeyInputPadSettings? result)
            => Impl.TryCastKeyInputPadSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputPadSettings([NotNullWhen(true)] out IKeyInputPadSettings? result)
            => MutableInstance.TryCastKeyInputPadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputPad([NotNullWhen(true)] out ReadOnlyKeyInputPad? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastKeyInputPad(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastKeyInputPadSettings([NotNullWhen(true)] out IKeyInputPadSettings? result)
            => Impl.TryCastKeyInputPadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastKeyInputPad([NotNullWhen(true)] out KeyInputPad? result)
            => Impl.TryCastKeyInputPad(out result);

        bool IReadOnlyEventCommand.TryCastKeyInputPad([NotNullWhen(true)] out ReadOnlyKeyInputPad? result)
            => Impl.TryCastKeyInputPad(out result);
    }

    #endregion

    #region Load

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoad"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoad([NotNullWhen(true)] out ReadOnlyLoad? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Load"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoad([NotNullWhen(true)] out Load? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoadSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoadSettings([NotNullWhen(true)] out ILoadSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoadSettings([NotNullWhen(true)] out ILoadSettings? result)
            => Impl.TryCastLoadSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoadSettings([NotNullWhen(true)] out ILoadSettings? result)
            => MutableInstance.TryCastLoadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoad([NotNullWhen(true)] out ReadOnlyLoad? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoad(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoadSettings([NotNullWhen(true)] out ILoadSettings? result)
            => Impl.TryCastLoadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoad([NotNullWhen(true)] out Load? result)
            => Impl.TryCastLoad(out result);

        bool IReadOnlyEventCommand.TryCastLoad([NotNullWhen(true)] out ReadOnlyLoad? result)
            => Impl.TryCastLoad(out result);
    }

    #endregion

    #region LoadSpecificSaveData

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoadSpecificSaveData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoadSpecificSaveData([NotNullWhen(true)] out ReadOnlyLoadSpecificSaveData? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoadSpecificSaveData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoadSpecificSaveData([NotNullWhen(true)] out LoadSpecificSaveData? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoadSpecificSaveDataSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoadSpecificSaveDataSettings([NotNullWhen(true)] out ILoadSpecificSaveDataSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoadSpecificSaveDataSettings([NotNullWhen(true)] out ILoadSpecificSaveDataSettings? result)
            => Impl.TryCastLoadSpecificSaveDataSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoadSpecificSaveDataSettings([NotNullWhen(true)] out ILoadSpecificSaveDataSettings? result)
            => MutableInstance.TryCastLoadSpecificSaveDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoadSpecificSaveData([NotNullWhen(true)] out ReadOnlyLoadSpecificSaveData? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoadSpecificSaveData(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoadSpecificSaveDataSettings([NotNullWhen(true)] out ILoadSpecificSaveDataSettings? result)
            => Impl.TryCastLoadSpecificSaveDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoadSpecificSaveData([NotNullWhen(true)] out LoadSpecificSaveData? result)
            => Impl.TryCastLoadSpecificSaveData(out result);

        bool IReadOnlyEventCommand.TryCastLoadSpecificSaveData(
            [NotNullWhen(true)] out ReadOnlyLoadSpecificSaveData? result
        )
            => Impl.TryCastLoadSpecificSaveData(out result);
    }

    #endregion

    #region LoopBreak

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoopBreak"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopBreak([NotNullWhen(true)] out ReadOnlyLoopBreak? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoopBreak"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopBreak([NotNullWhen(true)] out LoopBreak? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoopBreakSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopBreakSettings([NotNullWhen(true)] out ILoopBreakSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoopBreakSettings([NotNullWhen(true)] out ILoopBreakSettings? result)
            => Impl.TryCastLoopBreakSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopBreakSettings([NotNullWhen(true)] out ILoopBreakSettings? result)
            => MutableInstance.TryCastLoopBreakSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopBreak([NotNullWhen(true)] out ReadOnlyLoopBreak? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoopBreak(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopBreakSettings([NotNullWhen(true)] out ILoopBreakSettings? result)
            => Impl.TryCastLoopBreakSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopBreak([NotNullWhen(true)] out LoopBreak? result)
            => Impl.TryCastLoopBreak(out result);

        bool IReadOnlyEventCommand.TryCastLoopBreak([NotNullWhen(true)] out ReadOnlyLoopBreak? result)
            => Impl.TryCastLoopBreak(out result);
    }

    #endregion

    #region LoopContinue

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoopContinue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopContinue([NotNullWhen(true)] out ReadOnlyLoopContinue? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoopContinue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopContinue([NotNullWhen(true)] out LoopContinue? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoopContinueSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopContinueSettings([NotNullWhen(true)] out ILoopContinueSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoopContinueSettings([NotNullWhen(true)] out ILoopContinueSettings? result)
            => Impl.TryCastLoopContinueSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopContinueSettings([NotNullWhen(true)] out ILoopContinueSettings? result)
            => MutableInstance.TryCastLoopContinueSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopContinue([NotNullWhen(true)] out ReadOnlyLoopContinue? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoopContinue(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopContinueSettings([NotNullWhen(true)] out ILoopContinueSettings? result)
            => Impl.TryCastLoopContinueSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopContinue([NotNullWhen(true)] out LoopContinue? result)
            => Impl.TryCastLoopContinue(out result);

        bool IReadOnlyEventCommand.TryCastLoopContinue([NotNullWhen(true)] out ReadOnlyLoopContinue? result)
            => Impl.TryCastLoopContinue(out result);
    }

    #endregion

    #region LoopEnd

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoopEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopEnd([NotNullWhen(true)] out ReadOnlyLoopEnd? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoopEnd"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopEnd([NotNullWhen(true)] out LoopEnd? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoopEndSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopEndSettings([NotNullWhen(true)] out ILoopEndSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoopEndSettings([NotNullWhen(true)] out ILoopEndSettings? result)
            => Impl.TryCastLoopEndSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopEndSettings([NotNullWhen(true)] out ILoopEndSettings? result)
            => MutableInstance.TryCastLoopEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopEnd([NotNullWhen(true)] out ReadOnlyLoopEnd? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoopEnd(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopEndSettings([NotNullWhen(true)] out ILoopEndSettings? result)
            => Impl.TryCastLoopEndSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopEnd([NotNullWhen(true)] out LoopEnd? result)
            => Impl.TryCastLoopEnd(out result);

        bool IReadOnlyEventCommand.TryCastLoopEnd([NotNullWhen(true)] out ReadOnlyLoopEnd? result)
            => Impl.TryCastLoopEnd(out result);
    }

    #endregion

    #region LoopFiniteStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoopFiniteStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopFiniteStart([NotNullWhen(true)] out ReadOnlyLoopFiniteStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoopFiniteStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopFiniteStart([NotNullWhen(true)] out LoopFiniteStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoopFiniteStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopFiniteStartSettings([NotNullWhen(true)] out ILoopFiniteStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoopFiniteStartSettings([NotNullWhen(true)] out ILoopFiniteStartSettings? result)
            => Impl.TryCastLoopFiniteStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopFiniteStartSettings([NotNullWhen(true)] out ILoopFiniteStartSettings? result)
            => MutableInstance.TryCastLoopFiniteStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopFiniteStart([NotNullWhen(true)] out ReadOnlyLoopFiniteStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoopFiniteStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopFiniteStartSettings([NotNullWhen(true)] out ILoopFiniteStartSettings? result)
            => Impl.TryCastLoopFiniteStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopFiniteStart([NotNullWhen(true)] out LoopFiniteStart? result)
            => Impl.TryCastLoopFiniteStart(out result);

        bool IReadOnlyEventCommand.TryCastLoopFiniteStart([NotNullWhen(true)] out ReadOnlyLoopFiniteStart? result)
            => Impl.TryCastLoopFiniteStart(out result);
    }

    #endregion

    #region LoopInfiniteStart

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyLoopInfiniteStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopInfiniteStart([NotNullWhen(true)] out ReadOnlyLoopInfiniteStart? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="LoopInfiniteStart"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopInfiniteStart([NotNullWhen(true)] out LoopInfiniteStart? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ILoopInfiniteStartSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLoopInfiniteStartSettings([NotNullWhen(true)] out ILoopInfiniteStartSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastLoopInfiniteStartSettings([NotNullWhen(true)] out ILoopInfiniteStartSettings? result)
            => Impl.TryCastLoopInfiniteStartSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopInfiniteStartSettings([NotNullWhen(true)] out ILoopInfiniteStartSettings? result)
            => MutableInstance.TryCastLoopInfiniteStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopInfiniteStart([NotNullWhen(true)] out ReadOnlyLoopInfiniteStart? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastLoopInfiniteStart(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastLoopInfiniteStartSettings([NotNullWhen(true)] out ILoopInfiniteStartSettings? result)
            => Impl.TryCastLoopInfiniteStartSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLoopInfiniteStart([NotNullWhen(true)] out LoopInfiniteStart? result)
            => Impl.TryCastLoopInfiniteStart(out result);

        bool IReadOnlyEventCommand.TryCastLoopInfiniteStart([NotNullWhen(true)] out ReadOnlyLoopInfiniteStart? result)
            => Impl.TryCastLoopInfiniteStart(out result);
    }

    #endregion

    #region MapEffectShake

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMapEffectShake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectShake([NotNullWhen(true)] out ReadOnlyMapEffectShake? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="MapEffectShake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectShake([NotNullWhen(true)] out MapEffectShake? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMapEffectShakeSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectShakeSettings([NotNullWhen(true)] out IMapEffectShakeSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectShakeSettings([NotNullWhen(true)] out IMapEffectShakeSettings? result)
            => Impl.TryCastMapEffectShakeSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectShakeSettings([NotNullWhen(true)] out IMapEffectShakeSettings? result)
            => MutableInstance.TryCastMapEffectShakeSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMapEffectShake([NotNullWhen(true)] out ReadOnlyMapEffectShake? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMapEffectShake(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectShakeSettings([NotNullWhen(true)] out IMapEffectShakeSettings? result)
            => Impl.TryCastMapEffectShakeSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMapEffectShake([NotNullWhen(true)] out MapEffectShake? result)
            => Impl.TryCastMapEffectShake(out result);

        bool IReadOnlyEventCommand.TryCastMapEffectShake([NotNullWhen(true)] out ReadOnlyMapEffectShake? result)
            => Impl.TryCastMapEffectShake(out result);
    }

    #endregion

    #region MapEffectZoom

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMapEffectZoom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectZoom([NotNullWhen(true)] out ReadOnlyMapEffectZoom? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="MapEffectZoom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectZoom([NotNullWhen(true)] out MapEffectZoom? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMapEffectZoomSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMapEffectZoomSettings([NotNullWhen(true)] out IMapEffectZoomSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectZoomSettings([NotNullWhen(true)] out IMapEffectZoomSettings? result)
            => Impl.TryCastMapEffectZoomSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectZoomSettings([NotNullWhen(true)] out IMapEffectZoomSettings? result)
            => MutableInstance.TryCastMapEffectZoomSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMapEffectZoom([NotNullWhen(true)] out ReadOnlyMapEffectZoom? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMapEffectZoom(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMapEffectZoomSettings([NotNullWhen(true)] out IMapEffectZoomSettings? result)
            => Impl.TryCastMapEffectZoomSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMapEffectZoom([NotNullWhen(true)] out MapEffectZoom? result)
            => Impl.TryCastMapEffectZoom(out result);

        bool IReadOnlyEventCommand.TryCastMapEffectZoom([NotNullWhen(true)] out ReadOnlyMapEffectZoom? result)
            => Impl.TryCastMapEffectZoom(out result);
    }

    #endregion

    #region Message

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMessage"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMessage([NotNullWhen(true)] out ReadOnlyMessage? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Message"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMessage([NotNullWhen(true)] out Message? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMessageSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMessageSettings([NotNullWhen(true)] out IMessageSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMessageSettings([NotNullWhen(true)] out IMessageSettings? result)
            => Impl.TryCastMessageSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMessageSettings([NotNullWhen(true)] out IMessageSettings? result)
            => MutableInstance.TryCastMessageSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMessage([NotNullWhen(true)] out ReadOnlyMessage? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMessage(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMessageSettings([NotNullWhen(true)] out IMessageSettings? result)
            => Impl.TryCastMessageSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMessage([NotNullWhen(true)] out Message? result)
            => Impl.TryCastMessage(out result);

        bool IReadOnlyEventCommand.TryCastMessage([NotNullWhen(true)] out ReadOnlyMessage? result)
            => Impl.TryCastMessage(out result);
    }

    #endregion

    #region MoveDuringEventsOff

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMoveDuringEventsOff"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOff([NotNullWhen(true)] out ReadOnlyMoveDuringEventsOff? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="MoveDuringEventsOff"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOff([NotNullWhen(true)] out MoveDuringEventsOff? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMoveDuringEventsOffSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOffSettings([NotNullWhen(true)] out IMoveDuringEventsOffSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOffSettings([NotNullWhen(true)] out IMoveDuringEventsOffSettings? result)
            => Impl.TryCastMoveDuringEventsOffSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOffSettings([NotNullWhen(true)] out IMoveDuringEventsOffSettings? result)
            => MutableInstance.TryCastMoveDuringEventsOffSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOff([NotNullWhen(true)] out ReadOnlyMoveDuringEventsOff? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMoveDuringEventsOff(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOffSettings([NotNullWhen(true)] out IMoveDuringEventsOffSettings? result)
            => Impl.TryCastMoveDuringEventsOffSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOff([NotNullWhen(true)] out MoveDuringEventsOff? result)
            => Impl.TryCastMoveDuringEventsOff(out result);

        bool IReadOnlyEventCommand.TryCastMoveDuringEventsOff(
            [NotNullWhen(true)] out ReadOnlyMoveDuringEventsOff? result
        )
            => Impl.TryCastMoveDuringEventsOff(out result);
    }

    #endregion

    #region MoveDuringEventsOn

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMoveDuringEventsOn"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOn([NotNullWhen(true)] out ReadOnlyMoveDuringEventsOn? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="MoveDuringEventsOn"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOn([NotNullWhen(true)] out MoveDuringEventsOn? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMoveDuringEventsOnSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDuringEventsOnSettings([NotNullWhen(true)] out IMoveDuringEventsOnSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOnSettings([NotNullWhen(true)] out IMoveDuringEventsOnSettings? result)
            => Impl.TryCastMoveDuringEventsOnSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOnSettings([NotNullWhen(true)] out IMoveDuringEventsOnSettings? result)
            => MutableInstance.TryCastMoveDuringEventsOnSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOn([NotNullWhen(true)] out ReadOnlyMoveDuringEventsOn? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMoveDuringEventsOn(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOnSettings([NotNullWhen(true)] out IMoveDuringEventsOnSettings? result)
            => Impl.TryCastMoveDuringEventsOnSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveDuringEventsOn([NotNullWhen(true)] out MoveDuringEventsOn? result)
            => Impl.TryCastMoveDuringEventsOn(out result);

        bool IReadOnlyEventCommand.TryCastMoveDuringEventsOn([NotNullWhen(true)] out ReadOnlyMoveDuringEventsOn? result)
            => Impl.TryCastMoveDuringEventsOn(out result);
    }

    #endregion

    #region MoveRoute

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyMoveRoute"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRoute([NotNullWhen(true)] out ReadOnlyMoveRoute? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="MoveRoute"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRoute([NotNullWhen(true)] out MoveRoute? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IMoveRouteSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRouteSettings([NotNullWhen(true)] out IMoveRouteSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastMoveRouteSettings([NotNullWhen(true)] out IMoveRouteSettings? result)
            => Impl.TryCastMoveRouteSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveRouteSettings([NotNullWhen(true)] out IMoveRouteSettings? result)
            => MutableInstance.TryCastMoveRouteSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRoute([NotNullWhen(true)] out ReadOnlyMoveRoute? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastMoveRoute(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastMoveRouteSettings([NotNullWhen(true)] out IMoveRouteSettings? result)
            => Impl.TryCastMoveRouteSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRoute([NotNullWhen(true)] out MoveRoute? result)
            => Impl.TryCastMoveRoute(out result);

        bool IReadOnlyEventCommand.TryCastMoveRoute([NotNullWhen(true)] out ReadOnlyMoveRoute? result)
            => Impl.TryCastMoveRoute(out result);
    }

    #endregion

    #region OverwriteMapChips

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyOverwriteMapChips"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastOverwriteMapChips([NotNullWhen(true)] out ReadOnlyOverwriteMapChips? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="OverwriteMapChips"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastOverwriteMapChips([NotNullWhen(true)] out OverwriteMapChips? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IOverwriteMapChipsSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastOverwriteMapChipsSettings([NotNullWhen(true)] out IOverwriteMapChipsSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastOverwriteMapChipsSettings([NotNullWhen(true)] out IOverwriteMapChipsSettings? result)
            => Impl.TryCastOverwriteMapChipsSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastOverwriteMapChipsSettings([NotNullWhen(true)] out IOverwriteMapChipsSettings? result)
            => MutableInstance.TryCastOverwriteMapChipsSettings(out result);

        /// <inheritdoc/>
        public bool TryCastOverwriteMapChips([NotNullWhen(true)] out ReadOnlyOverwriteMapChips? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastOverwriteMapChips(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastOverwriteMapChipsSettings([NotNullWhen(true)] out IOverwriteMapChipsSettings? result)
            => Impl.TryCastOverwriteMapChipsSettings(out result);

        /// <inheritdoc/>
        public bool TryCastOverwriteMapChips([NotNullWhen(true)] out OverwriteMapChips? result)
            => Impl.TryCastOverwriteMapChips(out result);

        bool IReadOnlyEventCommand.TryCastOverwriteMapChips([NotNullWhen(true)] out ReadOnlyOverwriteMapChips? result)
            => Impl.TryCastOverwriteMapChips(out result);
    }

    #endregion

    #region PartyGraphicInsert

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPartyGraphicInsert"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicInsert([NotNullWhen(true)] out ReadOnlyPartyGraphicInsert? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PartyGraphicInsert"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicInsert([NotNullWhen(true)] out PartyGraphicInsert? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPartyGraphicInsertSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicInsertSettings([NotNullWhen(true)] out IPartyGraphicInsertSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicInsertSettings([NotNullWhen(true)] out IPartyGraphicInsertSettings? result)
            => Impl.TryCastPartyGraphicInsertSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicInsertSettings([NotNullWhen(true)] out IPartyGraphicInsertSettings? result)
            => MutableInstance.TryCastPartyGraphicInsertSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicInsert([NotNullWhen(true)] out ReadOnlyPartyGraphicInsert? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPartyGraphicInsert(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicInsertSettings([NotNullWhen(true)] out IPartyGraphicInsertSettings? result)
            => Impl.TryCastPartyGraphicInsertSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicInsert([NotNullWhen(true)] out PartyGraphicInsert? result)
            => Impl.TryCastPartyGraphicInsert(out result);

        bool IReadOnlyEventCommand.TryCastPartyGraphicInsert([NotNullWhen(true)] out ReadOnlyPartyGraphicInsert? result)
            => Impl.TryCastPartyGraphicInsert(out result);
    }

    #endregion

    #region PartyGraphicRemove

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPartyGraphicRemove"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemove([NotNullWhen(true)] out ReadOnlyPartyGraphicRemove? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PartyGraphicRemove"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemove([NotNullWhen(true)] out PartyGraphicRemove? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPartyGraphicRemoveSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemoveSettings([NotNullWhen(true)] out IPartyGraphicRemoveSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveSettings([NotNullWhen(true)] out IPartyGraphicRemoveSettings? result)
            => Impl.TryCastPartyGraphicRemoveSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveSettings([NotNullWhen(true)] out IPartyGraphicRemoveSettings? result)
            => MutableInstance.TryCastPartyGraphicRemoveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemove([NotNullWhen(true)] out ReadOnlyPartyGraphicRemove? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPartyGraphicRemove(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveSettings([NotNullWhen(true)] out IPartyGraphicRemoveSettings? result)
            => Impl.TryCastPartyGraphicRemoveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemove([NotNullWhen(true)] out PartyGraphicRemove? result)
            => Impl.TryCastPartyGraphicRemove(out result);

        bool IReadOnlyEventCommand.TryCastPartyGraphicRemove([NotNullWhen(true)] out ReadOnlyPartyGraphicRemove? result)
            => Impl.TryCastPartyGraphicRemove(out result);
    }

    #endregion

    #region PartyGraphicRemoveGraphic

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPartyGraphicRemoveGraphic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemoveGraphic([NotNullWhen(true)] out ReadOnlyPartyGraphicRemoveGraphic? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PartyGraphicRemoveGraphic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemoveGraphic([NotNullWhen(true)] out PartyGraphicRemoveGraphic? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPartyGraphicRemoveGraphicSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicRemoveGraphicSettings(
            [NotNullWhen(true)] out IPartyGraphicRemoveGraphicSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveGraphicSettings(
            [NotNullWhen(true)] out IPartyGraphicRemoveGraphicSettings? result
        )
            => Impl.TryCastPartyGraphicRemoveGraphicSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveGraphicSettings(
            [NotNullWhen(true)] out IPartyGraphicRemoveGraphicSettings? result
        )
            => MutableInstance.TryCastPartyGraphicRemoveGraphicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveGraphic([NotNullWhen(true)] out ReadOnlyPartyGraphicRemoveGraphic? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPartyGraphicRemoveGraphic(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveGraphicSettings(
            [NotNullWhen(true)] out IPartyGraphicRemoveGraphicSettings? result
        )
            => Impl.TryCastPartyGraphicRemoveGraphicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicRemoveGraphic([NotNullWhen(true)] out PartyGraphicRemoveGraphic? result)
            => Impl.TryCastPartyGraphicRemoveGraphic(out result);

        bool IReadOnlyEventCommand.TryCastPartyGraphicRemoveGraphic(
            [NotNullWhen(true)] out ReadOnlyPartyGraphicRemoveGraphic? result
        )
            => Impl.TryCastPartyGraphicRemoveGraphic(out result);
    }

    #endregion

    #region PartyGraphicReplace

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPartyGraphicReplace"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicReplace([NotNullWhen(true)] out ReadOnlyPartyGraphicReplace? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PartyGraphicReplace"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicReplace([NotNullWhen(true)] out PartyGraphicReplace? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPartyGraphicReplaceSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicReplaceSettings([NotNullWhen(true)] out IPartyGraphicReplaceSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicReplaceSettings([NotNullWhen(true)] out IPartyGraphicReplaceSettings? result)
            => Impl.TryCastPartyGraphicReplaceSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicReplaceSettings([NotNullWhen(true)] out IPartyGraphicReplaceSettings? result)
            => MutableInstance.TryCastPartyGraphicReplaceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicReplace([NotNullWhen(true)] out ReadOnlyPartyGraphicReplace? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPartyGraphicReplace(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicReplaceSettings([NotNullWhen(true)] out IPartyGraphicReplaceSettings? result)
            => Impl.TryCastPartyGraphicReplaceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicReplace([NotNullWhen(true)] out PartyGraphicReplace? result)
            => Impl.TryCastPartyGraphicReplace(out result);

        bool IReadOnlyEventCommand.TryCastPartyGraphicReplace(
            [NotNullWhen(true)] out ReadOnlyPartyGraphicReplace? result
        )
            => Impl.TryCastPartyGraphicReplace(out result);
    }

    #endregion

    #region PartyGraphicSpecial

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPartyGraphicSpecial"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicSpecial([NotNullWhen(true)] out ReadOnlyPartyGraphicSpecial? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PartyGraphicSpecial"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicSpecial([NotNullWhen(true)] out PartyGraphicSpecial? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPartyGraphicSpecialSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPartyGraphicSpecialSettings([NotNullWhen(true)] out IPartyGraphicSpecialSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicSpecialSettings([NotNullWhen(true)] out IPartyGraphicSpecialSettings? result)
            => Impl.TryCastPartyGraphicSpecialSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicSpecialSettings([NotNullWhen(true)] out IPartyGraphicSpecialSettings? result)
            => MutableInstance.TryCastPartyGraphicSpecialSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicSpecial([NotNullWhen(true)] out ReadOnlyPartyGraphicSpecial? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPartyGraphicSpecial(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPartyGraphicSpecialSettings([NotNullWhen(true)] out IPartyGraphicSpecialSettings? result)
            => Impl.TryCastPartyGraphicSpecialSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPartyGraphicSpecial([NotNullWhen(true)] out PartyGraphicSpecial? result)
            => Impl.TryCastPartyGraphicSpecial(out result);

        bool IReadOnlyEventCommand.TryCastPartyGraphicSpecial(
            [NotNullWhen(true)] out ReadOnlyPartyGraphicSpecial? result
        )
            => Impl.TryCastPartyGraphicSpecial(out result);
    }

    #endregion

    #region PictureDelayReset

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureDelayReset"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureDelayReset([NotNullWhen(true)] out ReadOnlyPictureDelayReset? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureDelayReset"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureDelayReset([NotNullWhen(true)] out PictureDelayReset? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureDelayResetSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureDelayResetSettings([NotNullWhen(true)] out IPictureDelayResetSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureDelayResetSettings([NotNullWhen(true)] out IPictureDelayResetSettings? result)
            => Impl.TryCastPictureDelayResetSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureDelayResetSettings([NotNullWhen(true)] out IPictureDelayResetSettings? result)
            => MutableInstance.TryCastPictureDelayResetSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureDelayReset([NotNullWhen(true)] out ReadOnlyPictureDelayReset? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureDelayReset(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureDelayResetSettings([NotNullWhen(true)] out IPictureDelayResetSettings? result)
            => Impl.TryCastPictureDelayResetSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureDelayReset([NotNullWhen(true)] out PictureDelayReset? result)
            => Impl.TryCastPictureDelayReset(out result);

        bool IReadOnlyEventCommand.TryCastPictureDelayReset([NotNullWhen(true)] out ReadOnlyPictureDelayReset? result)
            => Impl.TryCastPictureDelayReset(out result);
    }

    #endregion

    #region PictureEffect

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureEffect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureEffect([NotNullWhen(true)] out ReadOnlyPictureEffect? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureEffect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureEffect([NotNullWhen(true)] out PictureEffect? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureEffectSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureEffectSettings([NotNullWhen(true)] out IPictureEffectSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureEffectSettings([NotNullWhen(true)] out IPictureEffectSettings? result)
            => Impl.TryCastPictureEffectSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureEffectSettings([NotNullWhen(true)] out IPictureEffectSettings? result)
            => MutableInstance.TryCastPictureEffectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureEffect([NotNullWhen(true)] out ReadOnlyPictureEffect? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureEffect(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureEffectSettings([NotNullWhen(true)] out IPictureEffectSettings? result)
            => Impl.TryCastPictureEffectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureEffect([NotNullWhen(true)] out PictureEffect? result)
            => Impl.TryCastPictureEffect(out result);

        bool IReadOnlyEventCommand.TryCastPictureEffect([NotNullWhen(true)] out ReadOnlyPictureEffect? result)
            => Impl.TryCastPictureEffect(out result);
    }

    #endregion

    #region PictureErase

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureErase"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureErase([NotNullWhen(true)] out ReadOnlyPictureErase? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureErase"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureErase([NotNullWhen(true)] out PictureErase? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureEraseSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureEraseSettings([NotNullWhen(true)] out IPictureEraseSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureEraseSettings([NotNullWhen(true)] out IPictureEraseSettings? result)
            => Impl.TryCastPictureEraseSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureEraseSettings([NotNullWhen(true)] out IPictureEraseSettings? result)
            => MutableInstance.TryCastPictureEraseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureErase([NotNullWhen(true)] out ReadOnlyPictureErase? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureErase(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureEraseSettings([NotNullWhen(true)] out IPictureEraseSettings? result)
            => Impl.TryCastPictureEraseSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureErase([NotNullWhen(true)] out PictureErase? result)
            => Impl.TryCastPictureErase(out result);

        bool IReadOnlyEventCommand.TryCastPictureErase([NotNullWhen(true)] out ReadOnlyPictureErase? result)
            => Impl.TryCastPictureErase(out result);
    }

    #endregion

    #region PictureMove

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureMove"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureMove([NotNullWhen(true)] out ReadOnlyPictureMove? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureMove"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureMove([NotNullWhen(true)] out PictureMove? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureMoveSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureMoveSettings([NotNullWhen(true)] out IPictureMoveSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureMoveSettings([NotNullWhen(true)] out IPictureMoveSettings? result)
            => Impl.TryCastPictureMoveSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureMoveSettings([NotNullWhen(true)] out IPictureMoveSettings? result)
            => MutableInstance.TryCastPictureMoveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureMove([NotNullWhen(true)] out ReadOnlyPictureMove? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureMove(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureMoveSettings([NotNullWhen(true)] out IPictureMoveSettings? result)
            => Impl.TryCastPictureMoveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureMove([NotNullWhen(true)] out PictureMove? result)
            => Impl.TryCastPictureMove(out result);

        bool IReadOnlyEventCommand.TryCastPictureMove([NotNullWhen(true)] out ReadOnlyPictureMove? result)
            => Impl.TryCastPictureMove(out result);
    }

    #endregion

    #region PictureShowLoadFileDirect

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureShowLoadFileDirect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileDirect([NotNullWhen(true)] out ReadOnlyPictureShowLoadFileDirect? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureShowLoadFileDirect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileDirect([NotNullWhen(true)] out PictureShowLoadFileDirect? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureShowLoadFileDirectSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileDirectSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileDirectSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileDirectSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileDirectSettings? result
        )
            => Impl.TryCastPictureShowLoadFileDirectSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileDirectSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileDirectSettings? result
        )
            => MutableInstance.TryCastPictureShowLoadFileDirectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileDirect([NotNullWhen(true)] out ReadOnlyPictureShowLoadFileDirect? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureShowLoadFileDirect(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileDirectSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileDirectSettings? result
        )
            => Impl.TryCastPictureShowLoadFileDirectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileDirect([NotNullWhen(true)] out PictureShowLoadFileDirect? result)
            => Impl.TryCastPictureShowLoadFileDirect(out result);

        bool IReadOnlyEventCommand.TryCastPictureShowLoadFileDirect(
            [NotNullWhen(true)] out ReadOnlyPictureShowLoadFileDirect? result
        )
            => Impl.TryCastPictureShowLoadFileDirect(out result);
    }

    #endregion

    #region PictureShowLoadFileVariable

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureShowLoadFileVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowLoadFileVariable? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureShowLoadFileVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileVariable([NotNullWhen(true)] out PictureShowLoadFileVariable? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureShowLoadFileVariableSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowLoadFileVariableSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileVariableSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileVariableSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileVariableSettings? result
        )
            => Impl.TryCastPictureShowLoadFileVariableSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileVariableSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileVariableSettings? result
        )
            => MutableInstance.TryCastPictureShowLoadFileVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowLoadFileVariable? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureShowLoadFileVariable(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileVariableSettings(
            [NotNullWhen(true)] out IPictureShowLoadFileVariableSettings? result
        )
            => Impl.TryCastPictureShowLoadFileVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowLoadFileVariable([NotNullWhen(true)] out PictureShowLoadFileVariable? result)
            => Impl.TryCastPictureShowLoadFileVariable(out result);

        bool IReadOnlyEventCommand.TryCastPictureShowLoadFileVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowLoadFileVariable? result
        )
            => Impl.TryCastPictureShowLoadFileVariable(out result);
    }

    #endregion

    #region PictureShowSimpleWindowDirect

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureShowSimpleWindowDirect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowDirect(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowDirect? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureShowSimpleWindowDirect"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowDirect([NotNullWhen(true)] out PictureShowSimpleWindowDirect? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureShowSimpleWindowDirectSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowDirectSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowDirectSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowDirectSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowDirectSettings? result
        )
            => Impl.TryCastPictureShowSimpleWindowDirectSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowDirectSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowDirectSettings? result
        )
            => MutableInstance.TryCastPictureShowSimpleWindowDirectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowDirect(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowDirect? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureShowSimpleWindowDirect(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowDirectSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowDirectSettings? result
        )
            => Impl.TryCastPictureShowSimpleWindowDirectSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowDirect([NotNullWhen(true)] out PictureShowSimpleWindowDirect? result)
            => Impl.TryCastPictureShowSimpleWindowDirect(out result);

        bool IReadOnlyEventCommand.TryCastPictureShowSimpleWindowDirect(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowDirect? result
        )
            => Impl.TryCastPictureShowSimpleWindowDirect(out result);
    }

    #endregion

    #region PictureShowSimpleWindowVariable

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureShowSimpleWindowVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowVariable? result
        );
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureShowSimpleWindowVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowVariable(
            [NotNullWhen(true)] out PictureShowSimpleWindowVariable? result
        );
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureShowSimpleWindowVariableSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowSimpleWindowVariableSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowVariableSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowVariableSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowVariableSettings? result
        )
            => Impl.TryCastPictureShowSimpleWindowVariableSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowVariableSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowVariableSettings? result
        )
            => MutableInstance.TryCastPictureShowSimpleWindowVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowVariable? result
        )
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureShowSimpleWindowVariable(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowVariableSettings(
            [NotNullWhen(true)] out IPictureShowSimpleWindowVariableSettings? result
        )
            => Impl.TryCastPictureShowSimpleWindowVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowSimpleWindowVariable(
            [NotNullWhen(true)] out PictureShowSimpleWindowVariable? result
        )
            => Impl.TryCastPictureShowSimpleWindowVariable(out result);

        bool IReadOnlyEventCommand.TryCastPictureShowSimpleWindowVariable(
            [NotNullWhen(true)] out ReadOnlyPictureShowSimpleWindowVariable? result
        )
            => Impl.TryCastPictureShowSimpleWindowVariable(out result);
    }

    #endregion

    #region PictureShowString

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPictureShowString"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowString([NotNullWhen(true)] out ReadOnlyPictureShowString? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PictureShowString"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowString([NotNullWhen(true)] out PictureShowString? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPictureShowStringSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPictureShowStringSettings([NotNullWhen(true)] out IPictureShowStringSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowStringSettings([NotNullWhen(true)] out IPictureShowStringSettings? result)
            => Impl.TryCastPictureShowStringSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowStringSettings([NotNullWhen(true)] out IPictureShowStringSettings? result)
            => MutableInstance.TryCastPictureShowStringSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowString([NotNullWhen(true)] out ReadOnlyPictureShowString? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPictureShowString(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPictureShowStringSettings([NotNullWhen(true)] out IPictureShowStringSettings? result)
            => Impl.TryCastPictureShowStringSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPictureShowString([NotNullWhen(true)] out PictureShowString? result)
            => Impl.TryCastPictureShowString(out result);

        bool IReadOnlyEventCommand.TryCastPictureShowString([NotNullWhen(true)] out ReadOnlyPictureShowString? result)
            => Impl.TryCastPictureShowString(out result);
    }

    #endregion

    #region PreparationTransition

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyPreparationTransition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPreparationTransition([NotNullWhen(true)] out ReadOnlyPreparationTransition? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="PreparationTransition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPreparationTransition([NotNullWhen(true)] out PreparationTransition? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IPreparationTransitionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPreparationTransitionSettings(
            [NotNullWhen(true)] out IPreparationTransitionSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastPreparationTransitionSettings([NotNullWhen(true)] out IPreparationTransitionSettings? result)
            => Impl.TryCastPreparationTransitionSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPreparationTransitionSettings([NotNullWhen(true)] out IPreparationTransitionSettings? result)
            => MutableInstance.TryCastPreparationTransitionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPreparationTransition([NotNullWhen(true)] out ReadOnlyPreparationTransition? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastPreparationTransition(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastPreparationTransitionSettings([NotNullWhen(true)] out IPreparationTransitionSettings? result)
            => Impl.TryCastPreparationTransitionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPreparationTransition([NotNullWhen(true)] out PreparationTransition? result)
            => Impl.TryCastPreparationTransition(out result);

        bool IReadOnlyEventCommand.TryCastPreparationTransition(
            [NotNullWhen(true)] out ReadOnlyPreparationTransition? result
        )
            => Impl.TryCastPreparationTransition(out result);
    }

    #endregion

    #region ResumeNonPictureUpdate

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyResumeNonPictureUpdate"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastResumeNonPictureUpdate([NotNullWhen(true)] out ReadOnlyResumeNonPictureUpdate? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ResumeNonPictureUpdate"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastResumeNonPictureUpdate([NotNullWhen(true)] out ResumeNonPictureUpdate? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IResumeNonPictureUpdateSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastResumeNonPictureUpdateSettings(
            [NotNullWhen(true)] out IResumeNonPictureUpdateSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastResumeNonPictureUpdateSettings(
            [NotNullWhen(true)] out IResumeNonPictureUpdateSettings? result
        )
            => Impl.TryCastResumeNonPictureUpdateSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastResumeNonPictureUpdateSettings(
            [NotNullWhen(true)] out IResumeNonPictureUpdateSettings? result
        )
            => MutableInstance.TryCastResumeNonPictureUpdateSettings(out result);

        /// <inheritdoc/>
        public bool TryCastResumeNonPictureUpdate([NotNullWhen(true)] out ReadOnlyResumeNonPictureUpdate? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastResumeNonPictureUpdate(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastResumeNonPictureUpdateSettings(
            [NotNullWhen(true)] out IResumeNonPictureUpdateSettings? result
        )
            => Impl.TryCastResumeNonPictureUpdateSettings(out result);

        /// <inheritdoc/>
        public bool TryCastResumeNonPictureUpdate([NotNullWhen(true)] out ResumeNonPictureUpdate? result)
            => Impl.TryCastResumeNonPictureUpdate(out result);

        bool IReadOnlyEventCommand.TryCastResumeNonPictureUpdate(
            [NotNullWhen(true)] out ReadOnlyResumeNonPictureUpdate? result
        )
            => Impl.TryCastResumeNonPictureUpdate(out result);
    }

    #endregion

    #region Save

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySave"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSave([NotNullWhen(true)] out ReadOnlySave? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Save"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSave([NotNullWhen(true)] out Save? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISaveSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSaveSettings([NotNullWhen(true)] out ISaveSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSaveSettings([NotNullWhen(true)] out ISaveSettings? result)
            => Impl.TryCastSaveSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSaveSettings([NotNullWhen(true)] out ISaveSettings? result)
            => MutableInstance.TryCastSaveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSave([NotNullWhen(true)] out ReadOnlySave? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSave(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSaveSettings([NotNullWhen(true)] out ISaveSettings? result)
            => Impl.TryCastSaveSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSave([NotNullWhen(true)] out Save? result)
            => Impl.TryCastSave(out result);

        bool IReadOnlyEventCommand.TryCastSave([NotNullWhen(true)] out ReadOnlySave? result)
            => Impl.TryCastSave(out result);
    }

    #endregion

    #region SaveSpecificSaveData

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySaveSpecificSaveData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSaveSpecificSaveData([NotNullWhen(true)] out ReadOnlySaveSpecificSaveData? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SaveSpecificSaveData"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSaveSpecificSaveData([NotNullWhen(true)] out SaveSpecificSaveData? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISaveSpecificSaveDataSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSaveSpecificSaveDataSettings([NotNullWhen(true)] out ISaveSpecificSaveDataSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSaveSpecificSaveDataSettings([NotNullWhen(true)] out ISaveSpecificSaveDataSettings? result)
            => Impl.TryCastSaveSpecificSaveDataSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSaveSpecificSaveDataSettings([NotNullWhen(true)] out ISaveSpecificSaveDataSettings? result)
            => MutableInstance.TryCastSaveSpecificSaveDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSaveSpecificSaveData([NotNullWhen(true)] out ReadOnlySaveSpecificSaveData? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSaveSpecificSaveData(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSaveSpecificSaveDataSettings([NotNullWhen(true)] out ISaveSpecificSaveDataSettings? result)
            => Impl.TryCastSaveSpecificSaveDataSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSaveSpecificSaveData([NotNullWhen(true)] out SaveSpecificSaveData? result)
            => Impl.TryCastSaveSpecificSaveData(out result);

        bool IReadOnlyEventCommand.TryCastSaveSpecificSaveData(
            [NotNullWhen(true)] out ReadOnlySaveSpecificSaveData? result
        )
            => Impl.TryCastSaveSpecificSaveData(out result);
    }

    #endregion

    #region ScrollScreen

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyScrollScreen"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastScrollScreen([NotNullWhen(true)] out ReadOnlyScrollScreen? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="ScrollScreen"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastScrollScreen([NotNullWhen(true)] out ScrollScreen? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IScrollScreenSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastScrollScreenSettings([NotNullWhen(true)] out IScrollScreenSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastScrollScreenSettings([NotNullWhen(true)] out IScrollScreenSettings? result)
            => Impl.TryCastScrollScreenSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastScrollScreenSettings([NotNullWhen(true)] out IScrollScreenSettings? result)
            => MutableInstance.TryCastScrollScreenSettings(out result);

        /// <inheritdoc/>
        public bool TryCastScrollScreen([NotNullWhen(true)] out ReadOnlyScrollScreen? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastScrollScreen(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastScrollScreenSettings([NotNullWhen(true)] out IScrollScreenSettings? result)
            => Impl.TryCastScrollScreenSettings(out result);

        /// <inheritdoc/>
        public bool TryCastScrollScreen([NotNullWhen(true)] out ScrollScreen? result)
            => Impl.TryCastScrollScreen(out result);

        bool IReadOnlyEventCommand.TryCastScrollScreen([NotNullWhen(true)] out ReadOnlyScrollScreen? result)
            => Impl.TryCastScrollScreen(out result);
    }

    #endregion

    #region SetLabel

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetLabel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetLabel([NotNullWhen(true)] out ReadOnlySetLabel? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetLabel"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetLabel([NotNullWhen(true)] out SetLabel? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetLabelSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetLabelSettings([NotNullWhen(true)] out ISetLabelSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetLabelSettings([NotNullWhen(true)] out ISetLabelSettings? result)
            => Impl.TryCastSetLabelSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetLabelSettings([NotNullWhen(true)] out ISetLabelSettings? result)
            => MutableInstance.TryCastSetLabelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetLabel([NotNullWhen(true)] out ReadOnlySetLabel? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetLabel(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetLabelSettings([NotNullWhen(true)] out ISetLabelSettings? result)
            => Impl.TryCastSetLabelSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetLabel([NotNullWhen(true)] out SetLabel? result)
            => Impl.TryCastSetLabel(out result);

        bool IReadOnlyEventCommand.TryCastSetLabel([NotNullWhen(true)] out ReadOnlySetLabel? result)
            => Impl.TryCastSetLabel(out result);
    }

    #endregion

    #region SetStringKeyboardInput

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetStringKeyboardInput"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringKeyboardInput([NotNullWhen(true)] out ReadOnlySetStringKeyboardInput? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetStringKeyboardInput"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringKeyboardInput([NotNullWhen(true)] out SetStringKeyboardInput? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetStringKeyboardInputSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringKeyboardInputSettings(
            [NotNullWhen(true)] out ISetStringKeyboardInputSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetStringKeyboardInputSettings(
            [NotNullWhen(true)] out ISetStringKeyboardInputSettings? result
        )
            => Impl.TryCastSetStringKeyboardInputSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringKeyboardInputSettings(
            [NotNullWhen(true)] out ISetStringKeyboardInputSettings? result
        )
            => MutableInstance.TryCastSetStringKeyboardInputSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringKeyboardInput([NotNullWhen(true)] out ReadOnlySetStringKeyboardInput? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetStringKeyboardInput(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringKeyboardInputSettings(
            [NotNullWhen(true)] out ISetStringKeyboardInputSettings? result
        )
            => Impl.TryCastSetStringKeyboardInputSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringKeyboardInput([NotNullWhen(true)] out SetStringKeyboardInput? result)
            => Impl.TryCastSetStringKeyboardInput(out result);

        bool IReadOnlyEventCommand.TryCastSetStringKeyboardInput(
            [NotNullWhen(true)] out ReadOnlySetStringKeyboardInput? result
        )
            => Impl.TryCastSetStringKeyboardInput(out result);
    }

    #endregion

    #region SetStringManual

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetStringManual"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringManual([NotNullWhen(true)] out ReadOnlySetStringManual? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetStringManual"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringManual([NotNullWhen(true)] out SetStringManual? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetStringManualSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringManualSettings([NotNullWhen(true)] out ISetStringManualSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetStringManualSettings([NotNullWhen(true)] out ISetStringManualSettings? result)
            => Impl.TryCastSetStringManualSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringManualSettings([NotNullWhen(true)] out ISetStringManualSettings? result)
            => MutableInstance.TryCastSetStringManualSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringManual([NotNullWhen(true)] out ReadOnlySetStringManual? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetStringManual(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringManualSettings([NotNullWhen(true)] out ISetStringManualSettings? result)
            => Impl.TryCastSetStringManualSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringManual([NotNullWhen(true)] out SetStringManual? result)
            => Impl.TryCastSetStringManual(out result);

        bool IReadOnlyEventCommand.TryCastSetStringManual([NotNullWhen(true)] out ReadOnlySetStringManual? result)
            => Impl.TryCastSetStringManual(out result);
    }

    #endregion

    #region SetStringReferVar

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetStringReferVar"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringReferVar([NotNullWhen(true)] out ReadOnlySetStringReferVar? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetStringReferVar"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringReferVar([NotNullWhen(true)] out SetStringReferVar? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetStringReferVarSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringReferVarSettings([NotNullWhen(true)] out ISetStringReferVarSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetStringReferVarSettings([NotNullWhen(true)] out ISetStringReferVarSettings? result)
            => Impl.TryCastSetStringReferVarSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringReferVarSettings([NotNullWhen(true)] out ISetStringReferVarSettings? result)
            => MutableInstance.TryCastSetStringReferVarSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringReferVar([NotNullWhen(true)] out ReadOnlySetStringReferVar? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetStringReferVar(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringReferVarSettings([NotNullWhen(true)] out ISetStringReferVarSettings? result)
            => Impl.TryCastSetStringReferVarSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringReferVar([NotNullWhen(true)] out SetStringReferVar? result)
            => Impl.TryCastSetStringReferVar(out result);

        bool IReadOnlyEventCommand.TryCastSetStringReferVar([NotNullWhen(true)] out ReadOnlySetStringReferVar? result)
            => Impl.TryCastSetStringReferVar(out result);
    }

    #endregion

    #region SetStringStringVar

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetStringStringVar"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringStringVar([NotNullWhen(true)] out ReadOnlySetStringStringVar? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetStringStringVar"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringStringVar([NotNullWhen(true)] out SetStringStringVar? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetStringStringVarSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStringStringVarSettings([NotNullWhen(true)] out ISetStringStringVarSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetStringStringVarSettings([NotNullWhen(true)] out ISetStringStringVarSettings? result)
            => Impl.TryCastSetStringStringVarSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringStringVarSettings([NotNullWhen(true)] out ISetStringStringVarSettings? result)
            => MutableInstance.TryCastSetStringStringVarSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringStringVar([NotNullWhen(true)] out ReadOnlySetStringStringVar? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetStringStringVar(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetStringStringVarSettings([NotNullWhen(true)] out ISetStringStringVarSettings? result)
            => Impl.TryCastSetStringStringVarSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStringStringVar([NotNullWhen(true)] out SetStringStringVar? result)
            => Impl.TryCastSetStringStringVar(out result);

        bool IReadOnlyEventCommand.TryCastSetStringStringVar([NotNullWhen(true)] out ReadOnlySetStringStringVar? result)
            => Impl.TryCastSetStringStringVar(out result);
    }

    #endregion

    #region SetVariable

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariable([NotNullWhen(true)] out ReadOnlySetVariable? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariable"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariable([NotNullWhen(true)] out SetVariable? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariableSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariableSettings([NotNullWhen(true)] out ISetVariableSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableSettings([NotNullWhen(true)] out ISetVariableSettings? result)
            => Impl.TryCastSetVariableSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableSettings([NotNullWhen(true)] out ISetVariableSettings? result)
            => MutableInstance.TryCastSetVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariable([NotNullWhen(true)] out ReadOnlySetVariable? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariable(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableSettings([NotNullWhen(true)] out ISetVariableSettings? result)
            => Impl.TryCastSetVariableSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariable([NotNullWhen(true)] out SetVariable? result)
            => Impl.TryCastSetVariable(out result);

        bool IReadOnlyEventCommand.TryCastSetVariable([NotNullWhen(true)] out ReadOnlySetVariable? result)
            => Impl.TryCastSetVariable(out result);
    }

    #endregion

    #region SetVariableChangeableDB

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariableChangeableDB"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariableChangeableDB([NotNullWhen(true)] out ReadOnlySetVariableChangeableDB? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariableChangeableDB"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariableChangeableDB([NotNullWhen(true)] out SetVariableChangeableDB? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariableChangeableDBSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariableChangeableDBSettings(
            [NotNullWhen(true)] out ISetVariableChangeableDBSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableChangeableDBSettings(
            [NotNullWhen(true)] out ISetVariableChangeableDBSettings? result
        )
            => Impl.TryCastSetVariableChangeableDBSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableChangeableDBSettings(
            [NotNullWhen(true)] out ISetVariableChangeableDBSettings? result
        )
            => MutableInstance.TryCastSetVariableChangeableDBSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariableChangeableDB([NotNullWhen(true)] out ReadOnlySetVariableChangeableDB? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariableChangeableDB(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariableChangeableDBSettings(
            [NotNullWhen(true)] out ISetVariableChangeableDBSettings? result
        )
            => Impl.TryCastSetVariableChangeableDBSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariableChangeableDB([NotNullWhen(true)] out SetVariableChangeableDB? result)
            => Impl.TryCastSetVariableChangeableDB(out result);

        bool IReadOnlyEventCommand.TryCastSetVariableChangeableDB(
            [NotNullWhen(true)] out ReadOnlySetVariableChangeableDB? result
        )
            => Impl.TryCastSetVariableChangeableDB(out result);
    }

    #endregion

    #region SetVariablePlusChara

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariablePlusChara"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusChara([NotNullWhen(true)] out ReadOnlySetVariablePlusChara? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariablePlusChara"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusChara([NotNullWhen(true)] out SetVariablePlusChara? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariablePlusCharaSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusCharaSettings([NotNullWhen(true)] out ISetVariablePlusCharaSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusCharaSettings([NotNullWhen(true)] out ISetVariablePlusCharaSettings? result)
            => Impl.TryCastSetVariablePlusCharaSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusCharaSettings([NotNullWhen(true)] out ISetVariablePlusCharaSettings? result)
            => MutableInstance.TryCastSetVariablePlusCharaSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusChara([NotNullWhen(true)] out ReadOnlySetVariablePlusChara? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariablePlusChara(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusCharaSettings([NotNullWhen(true)] out ISetVariablePlusCharaSettings? result)
            => Impl.TryCastSetVariablePlusCharaSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusChara([NotNullWhen(true)] out SetVariablePlusChara? result)
            => Impl.TryCastSetVariablePlusChara(out result);

        bool IReadOnlyEventCommand.TryCastSetVariablePlusChara(
            [NotNullWhen(true)] out ReadOnlySetVariablePlusChara? result
        )
            => Impl.TryCastSetVariablePlusChara(out result);
    }

    #endregion

    #region SetVariablePlusEtc

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariablePlusEtc"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusEtc([NotNullWhen(true)] out ReadOnlySetVariablePlusEtc? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariablePlusEtc"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusEtc([NotNullWhen(true)] out SetVariablePlusEtc? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariablePlusEtcSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusEtcSettings([NotNullWhen(true)] out ISetVariablePlusEtcSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusEtcSettings([NotNullWhen(true)] out ISetVariablePlusEtcSettings? result)
            => Impl.TryCastSetVariablePlusEtcSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusEtcSettings([NotNullWhen(true)] out ISetVariablePlusEtcSettings? result)
            => MutableInstance.TryCastSetVariablePlusEtcSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusEtc([NotNullWhen(true)] out ReadOnlySetVariablePlusEtc? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariablePlusEtc(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusEtcSettings([NotNullWhen(true)] out ISetVariablePlusEtcSettings? result)
            => Impl.TryCastSetVariablePlusEtcSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusEtc([NotNullWhen(true)] out SetVariablePlusEtc? result)
            => Impl.TryCastSetVariablePlusEtc(out result);

        bool IReadOnlyEventCommand.TryCastSetVariablePlusEtc([NotNullWhen(true)] out ReadOnlySetVariablePlusEtc? result)
            => Impl.TryCastSetVariablePlusEtc(out result);
    }

    #endregion

    #region SetVariablePlusPicture

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariablePlusPicture"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPicture([NotNullWhen(true)] out ReadOnlySetVariablePlusPicture? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariablePlusPicture"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPicture([NotNullWhen(true)] out SetVariablePlusPicture? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariablePlusPictureSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPictureSettings(
            [NotNullWhen(true)] out ISetVariablePlusPictureSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPictureSettings(
            [NotNullWhen(true)] out ISetVariablePlusPictureSettings? result
        )
            => Impl.TryCastSetVariablePlusPictureSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPictureSettings(
            [NotNullWhen(true)] out ISetVariablePlusPictureSettings? result
        )
            => MutableInstance.TryCastSetVariablePlusPictureSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPicture([NotNullWhen(true)] out ReadOnlySetVariablePlusPicture? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariablePlusPicture(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPictureSettings(
            [NotNullWhen(true)] out ISetVariablePlusPictureSettings? result
        )
            => Impl.TryCastSetVariablePlusPictureSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPicture([NotNullWhen(true)] out SetVariablePlusPicture? result)
            => Impl.TryCastSetVariablePlusPicture(out result);

        bool IReadOnlyEventCommand.TryCastSetVariablePlusPicture(
            [NotNullWhen(true)] out ReadOnlySetVariablePlusPicture? result
        )
            => Impl.TryCastSetVariablePlusPicture(out result);
    }

    #endregion

    #region SetVariablePlusPosition

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySetVariablePlusPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPosition([NotNullWhen(true)] out ReadOnlySetVariablePlusPosition? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SetVariablePlusPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPosition([NotNullWhen(true)] out SetVariablePlusPosition? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISetVariablePlusPositionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetVariablePlusPositionSettings(
            [NotNullWhen(true)] out ISetVariablePlusPositionSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPositionSettings(
            [NotNullWhen(true)] out ISetVariablePlusPositionSettings? result
        )
            => Impl.TryCastSetVariablePlusPositionSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPositionSettings(
            [NotNullWhen(true)] out ISetVariablePlusPositionSettings? result
        )
            => MutableInstance.TryCastSetVariablePlusPositionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPosition([NotNullWhen(true)] out ReadOnlySetVariablePlusPosition? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSetVariablePlusPosition(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPositionSettings(
            [NotNullWhen(true)] out ISetVariablePlusPositionSettings? result
        )
            => Impl.TryCastSetVariablePlusPositionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetVariablePlusPosition([NotNullWhen(true)] out SetVariablePlusPosition? result)
            => Impl.TryCastSetVariablePlusPosition(out result);

        bool IReadOnlyEventCommand.TryCastSetVariablePlusPosition(
            [NotNullWhen(true)] out ReadOnlySetVariablePlusPosition? result
        )
            => Impl.TryCastSetVariablePlusPosition(out result);
    }

    #endregion

    #region SoundPlayback

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySoundPlayback"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPlayback([NotNullWhen(true)] out ReadOnlySoundPlayback? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SoundPlayback"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPlayback([NotNullWhen(true)] out SoundPlayback? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISoundPlaybackSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPlaybackSettings([NotNullWhen(true)] out ISoundPlaybackSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSoundPlaybackSettings([NotNullWhen(true)] out ISoundPlaybackSettings? result)
            => Impl.TryCastSoundPlaybackSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundPlaybackSettings([NotNullWhen(true)] out ISoundPlaybackSettings? result)
            => MutableInstance.TryCastSoundPlaybackSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundPlayback([NotNullWhen(true)] out ReadOnlySoundPlayback? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSoundPlayback(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundPlaybackSettings([NotNullWhen(true)] out ISoundPlaybackSettings? result)
            => Impl.TryCastSoundPlaybackSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundPlayback([NotNullWhen(true)] out SoundPlayback? result)
            => Impl.TryCastSoundPlayback(out result);

        bool IReadOnlyEventCommand.TryCastSoundPlayback([NotNullWhen(true)] out ReadOnlySoundPlayback? result)
            => Impl.TryCastSoundPlayback(out result);
    }

    #endregion

    #region SoundPreload

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySoundPreload"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPreload([NotNullWhen(true)] out ReadOnlySoundPreload? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SoundPreload"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPreload([NotNullWhen(true)] out SoundPreload? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISoundPreloadSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundPreloadSettings([NotNullWhen(true)] out ISoundPreloadSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSoundPreloadSettings([NotNullWhen(true)] out ISoundPreloadSettings? result)
            => Impl.TryCastSoundPreloadSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundPreloadSettings([NotNullWhen(true)] out ISoundPreloadSettings? result)
            => MutableInstance.TryCastSoundPreloadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundPreload([NotNullWhen(true)] out ReadOnlySoundPreload? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSoundPreload(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundPreloadSettings([NotNullWhen(true)] out ISoundPreloadSettings? result)
            => Impl.TryCastSoundPreloadSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundPreload([NotNullWhen(true)] out SoundPreload? result)
            => Impl.TryCastSoundPreload(out result);

        bool IReadOnlyEventCommand.TryCastSoundPreload([NotNullWhen(true)] out ReadOnlySoundPreload? result)
            => Impl.TryCastSoundPreload(out result);
    }

    #endregion

    #region SoundReleaseAll

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySoundReleaseAll"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseAll([NotNullWhen(true)] out ReadOnlySoundReleaseAll? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SoundReleaseAll"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseAll([NotNullWhen(true)] out SoundReleaseAll? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISoundReleaseAllSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseAllSettings([NotNullWhen(true)] out ISoundReleaseAllSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseAllSettings([NotNullWhen(true)] out ISoundReleaseAllSettings? result)
            => Impl.TryCastSoundReleaseAllSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseAllSettings([NotNullWhen(true)] out ISoundReleaseAllSettings? result)
            => MutableInstance.TryCastSoundReleaseAllSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundReleaseAll([NotNullWhen(true)] out ReadOnlySoundReleaseAll? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSoundReleaseAll(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseAllSettings([NotNullWhen(true)] out ISoundReleaseAllSettings? result)
            => Impl.TryCastSoundReleaseAllSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundReleaseAll([NotNullWhen(true)] out SoundReleaseAll? result)
            => Impl.TryCastSoundReleaseAll(out result);

        bool IReadOnlyEventCommand.TryCastSoundReleaseAll([NotNullWhen(true)] out ReadOnlySoundReleaseAll? result)
            => Impl.TryCastSoundReleaseAll(out result);
    }

    #endregion

    #region SoundReleaseManual

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySoundReleaseManual"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseManual([NotNullWhen(true)] out ReadOnlySoundReleaseManual? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SoundReleaseManual"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseManual([NotNullWhen(true)] out SoundReleaseManual? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISoundReleaseManualSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSoundReleaseManualSettings([NotNullWhen(true)] out ISoundReleaseManualSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseManualSettings([NotNullWhen(true)] out ISoundReleaseManualSettings? result)
            => Impl.TryCastSoundReleaseManualSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseManualSettings([NotNullWhen(true)] out ISoundReleaseManualSettings? result)
            => MutableInstance.TryCastSoundReleaseManualSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundReleaseManual([NotNullWhen(true)] out ReadOnlySoundReleaseManual? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSoundReleaseManual(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSoundReleaseManualSettings([NotNullWhen(true)] out ISoundReleaseManualSettings? result)
            => Impl.TryCastSoundReleaseManualSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSoundReleaseManual([NotNullWhen(true)] out SoundReleaseManual? result)
            => Impl.TryCastSoundReleaseManual(out result);

        bool IReadOnlyEventCommand.TryCastSoundReleaseManual([NotNullWhen(true)] out ReadOnlySoundReleaseManual? result)
            => Impl.TryCastSoundReleaseManual(out result);
    }

    #endregion

    #region SpecialCheckPoint

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySpecialCheckPoint"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSpecialCheckPoint([NotNullWhen(true)] out ReadOnlySpecialCheckPoint? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SpecialCheckPoint"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSpecialCheckPoint([NotNullWhen(true)] out SpecialCheckPoint? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISpecialCheckPointSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSpecialCheckPointSettings([NotNullWhen(true)] out ISpecialCheckPointSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSpecialCheckPointSettings([NotNullWhen(true)] out ISpecialCheckPointSettings? result)
            => Impl.TryCastSpecialCheckPointSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSpecialCheckPointSettings([NotNullWhen(true)] out ISpecialCheckPointSettings? result)
            => MutableInstance.TryCastSpecialCheckPointSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSpecialCheckPoint([NotNullWhen(true)] out ReadOnlySpecialCheckPoint? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSpecialCheckPoint(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSpecialCheckPointSettings([NotNullWhen(true)] out ISpecialCheckPointSettings? result)
            => Impl.TryCastSpecialCheckPointSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSpecialCheckPoint([NotNullWhen(true)] out SpecialCheckPoint? result)
            => Impl.TryCastSpecialCheckPoint(out result);

        bool IReadOnlyEventCommand.TryCastSpecialCheckPoint([NotNullWhen(true)] out ReadOnlySpecialCheckPoint? result)
            => Impl.TryCastSpecialCheckPoint(out result);
    }

    #endregion

    #region StandardKeyInputControl

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyStandardKeyInputControl"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStandardKeyInputControl([NotNullWhen(true)] out ReadOnlyStandardKeyInputControl? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="StandardKeyInputControl"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStandardKeyInputControl([NotNullWhen(true)] out StandardKeyInputControl? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IStandardKeyInputControlSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStandardKeyInputControlSettings(
            [NotNullWhen(true)] out IStandardKeyInputControlSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastStandardKeyInputControlSettings(
            [NotNullWhen(true)] out IStandardKeyInputControlSettings? result
        )
            => Impl.TryCastStandardKeyInputControlSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastStandardKeyInputControlSettings(
            [NotNullWhen(true)] out IStandardKeyInputControlSettings? result
        )
            => MutableInstance.TryCastStandardKeyInputControlSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStandardKeyInputControl([NotNullWhen(true)] out ReadOnlyStandardKeyInputControl? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastStandardKeyInputControl(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastStandardKeyInputControlSettings(
            [NotNullWhen(true)] out IStandardKeyInputControlSettings? result
        )
            => Impl.TryCastStandardKeyInputControlSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStandardKeyInputControl([NotNullWhen(true)] out StandardKeyInputControl? result)
            => Impl.TryCastStandardKeyInputControl(out result);

        bool IReadOnlyEventCommand.TryCastStandardKeyInputControl(
            [NotNullWhen(true)] out ReadOnlyStandardKeyInputControl? result
        )
            => Impl.TryCastStandardKeyInputControl(out result);
    }

    #endregion

    #region StopForceMessage

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyStopForceMessage"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStopForceMessage([NotNullWhen(true)] out ReadOnlyStopForceMessage? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="StopForceMessage"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStopForceMessage([NotNullWhen(true)] out StopForceMessage? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IStopForceMessageSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStopForceMessageSettings([NotNullWhen(true)] out IStopForceMessageSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastStopForceMessageSettings([NotNullWhen(true)] out IStopForceMessageSettings? result)
            => Impl.TryCastStopForceMessageSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastStopForceMessageSettings([NotNullWhen(true)] out IStopForceMessageSettings? result)
            => MutableInstance.TryCastStopForceMessageSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStopForceMessage([NotNullWhen(true)] out ReadOnlyStopForceMessage? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastStopForceMessage(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastStopForceMessageSettings([NotNullWhen(true)] out IStopForceMessageSettings? result)
            => Impl.TryCastStopForceMessageSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStopForceMessage([NotNullWhen(true)] out StopForceMessage? result)
            => Impl.TryCastStopForceMessage(out result);

        bool IReadOnlyEventCommand.TryCastStopForceMessage([NotNullWhen(true)] out ReadOnlyStopForceMessage? result)
            => Impl.TryCastStopForceMessage(out result);
    }

    #endregion

    #region SwitchChipSet

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySwitchChipSet"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSwitchChipSet([NotNullWhen(true)] out ReadOnlySwitchChipSet? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SwitchChipSet"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSwitchChipSet([NotNullWhen(true)] out SwitchChipSet? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISwitchChipSetSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSwitchChipSetSettings([NotNullWhen(true)] out ISwitchChipSetSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSwitchChipSetSettings([NotNullWhen(true)] out ISwitchChipSetSettings? result)
            => Impl.TryCastSwitchChipSetSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSwitchChipSetSettings([NotNullWhen(true)] out ISwitchChipSetSettings? result)
            => MutableInstance.TryCastSwitchChipSetSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSwitchChipSet([NotNullWhen(true)] out ReadOnlySwitchChipSet? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSwitchChipSet(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSwitchChipSetSettings([NotNullWhen(true)] out ISwitchChipSetSettings? result)
            => Impl.TryCastSwitchChipSetSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSwitchChipSet([NotNullWhen(true)] out SwitchChipSet? result)
            => Impl.TryCastSwitchChipSet(out result);

        bool IReadOnlyEventCommand.TryCastSwitchChipSet([NotNullWhen(true)] out ReadOnlySwitchChipSet? result)
            => Impl.TryCastSwitchChipSet(out result);
    }

    #endregion

    #region SyntheticVoice

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlySyntheticVoice"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSyntheticVoice([NotNullWhen(true)] out ReadOnlySyntheticVoice? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="SyntheticVoice"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSyntheticVoice([NotNullWhen(true)] out SyntheticVoice? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ISyntheticVoiceSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSyntheticVoiceSettings([NotNullWhen(true)] out ISyntheticVoiceSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastSyntheticVoiceSettings([NotNullWhen(true)] out ISyntheticVoiceSettings? result)
            => Impl.TryCastSyntheticVoiceSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSyntheticVoiceSettings([NotNullWhen(true)] out ISyntheticVoiceSettings? result)
            => MutableInstance.TryCastSyntheticVoiceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSyntheticVoice([NotNullWhen(true)] out ReadOnlySyntheticVoice? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastSyntheticVoice(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastSyntheticVoiceSettings([NotNullWhen(true)] out ISyntheticVoiceSettings? result)
            => Impl.TryCastSyntheticVoiceSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSyntheticVoice([NotNullWhen(true)] out SyntheticVoice? result)
            => Impl.TryCastSyntheticVoice(out result);

        bool IReadOnlyEventCommand.TryCastSyntheticVoice([NotNullWhen(true)] out ReadOnlySyntheticVoice? result)
            => Impl.TryCastSyntheticVoice(out result);
    }

    #endregion

    #region TransferDestination

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyTransferDestination"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferDestination([NotNullWhen(true)] out ReadOnlyTransferDestination? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="TransferDestination"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferDestination([NotNullWhen(true)] out TransferDestination? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ITransferDestinationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferDestinationSettings([NotNullWhen(true)] out ITransferDestinationSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastTransferDestinationSettings([NotNullWhen(true)] out ITransferDestinationSettings? result)
            => Impl.TryCastTransferDestinationSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransferDestinationSettings([NotNullWhen(true)] out ITransferDestinationSettings? result)
            => MutableInstance.TryCastTransferDestinationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransferDestination([NotNullWhen(true)] out ReadOnlyTransferDestination? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastTransferDestination(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransferDestinationSettings([NotNullWhen(true)] out ITransferDestinationSettings? result)
            => Impl.TryCastTransferDestinationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransferDestination([NotNullWhen(true)] out TransferDestination? result)
            => Impl.TryCastTransferDestination(out result);

        bool IReadOnlyEventCommand.TryCastTransferDestination(
            [NotNullWhen(true)] out ReadOnlyTransferDestination? result
        )
            => Impl.TryCastTransferDestination(out result);
    }

    #endregion

    #region TransferSavedPosition

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyTransferSavedPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferSavedPosition([NotNullWhen(true)] out ReadOnlyTransferSavedPosition? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="TransferSavedPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferSavedPosition([NotNullWhen(true)] out TransferSavedPosition? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ITransferSavedPositionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransferSavedPositionSettings(
            [NotNullWhen(true)] out ITransferSavedPositionSettings? result
        );
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastTransferSavedPositionSettings([NotNullWhen(true)] out ITransferSavedPositionSettings? result)
            => Impl.TryCastTransferSavedPositionSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransferSavedPositionSettings([NotNullWhen(true)] out ITransferSavedPositionSettings? result)
            => MutableInstance.TryCastTransferSavedPositionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransferSavedPosition([NotNullWhen(true)] out ReadOnlyTransferSavedPosition? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastTransferSavedPosition(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransferSavedPositionSettings([NotNullWhen(true)] out ITransferSavedPositionSettings? result)
            => Impl.TryCastTransferSavedPositionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransferSavedPosition([NotNullWhen(true)] out TransferSavedPosition? result)
            => Impl.TryCastTransferSavedPosition(out result);

        bool IReadOnlyEventCommand.TryCastTransferSavedPosition(
            [NotNullWhen(true)] out ReadOnlyTransferSavedPosition? result
        )
            => Impl.TryCastTransferSavedPosition(out result);
    }

    #endregion

    #region TransitionWithOption

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyTransitionWithOption"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransitionWithOption([NotNullWhen(true)] out ReadOnlyTransitionWithOption? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="TransitionWithOption"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransitionWithOption([NotNullWhen(true)] out TransitionWithOption? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="ITransitionWithOptionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTransitionWithOptionSettings([NotNullWhen(true)] out ITransitionWithOptionSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastTransitionWithOptionSettings([NotNullWhen(true)] out ITransitionWithOptionSettings? result)
            => Impl.TryCastTransitionWithOptionSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransitionWithOptionSettings([NotNullWhen(true)] out ITransitionWithOptionSettings? result)
            => MutableInstance.TryCastTransitionWithOptionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransitionWithOption([NotNullWhen(true)] out ReadOnlyTransitionWithOption? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastTransitionWithOption(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastTransitionWithOptionSettings([NotNullWhen(true)] out ITransitionWithOptionSettings? result)
            => Impl.TryCastTransitionWithOptionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTransitionWithOption([NotNullWhen(true)] out TransitionWithOption? result)
            => Impl.TryCastTransitionWithOption(out result);

        bool IReadOnlyEventCommand.TryCastTransitionWithOption(
            [NotNullWhen(true)] out ReadOnlyTransitionWithOption? result
        )
            => Impl.TryCastTransitionWithOption(out result);
    }

    #endregion

    #region Unknown

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyUnknown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastUnknown([NotNullWhen(true)] out ReadOnlyUnknown? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="Unknown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastUnknown([NotNullWhen(true)] out Unknown? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IUnknownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastUnknownSettings([NotNullWhen(true)] out IUnknownSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastUnknownSettings([NotNullWhen(true)] out IUnknownSettings? result)
            => Impl.TryCastUnknownSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastUnknownSettings([NotNullWhen(true)] out IUnknownSettings? result)
            => MutableInstance.TryCastUnknownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastUnknown([NotNullWhen(true)] out ReadOnlyUnknown? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastUnknown(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastUnknownSettings([NotNullWhen(true)] out IUnknownSettings? result)
            => Impl.TryCastUnknownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastUnknown([NotNullWhen(true)] out Unknown? result)
            => Impl.TryCastUnknown(out result);

        bool IReadOnlyEventCommand.TryCastUnknown([NotNullWhen(true)] out ReadOnlyUnknown? result)
            => Impl.TryCastUnknown(out result);
    }

    #endregion

    #region WaitEventCommand

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyWaitEventCommand"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitEventCommand([NotNullWhen(true)] out ReadOnlyWaitEventCommand? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="WaitEventCommand"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitEventCommand([NotNullWhen(true)] out WaitEventCommand? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IWaitEventCommandSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitEventCommandSettings([NotNullWhen(true)] out IWaitEventCommandSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastWaitEventCommandSettings([NotNullWhen(true)] out IWaitEventCommandSettings? result)
            => Impl.TryCastWaitEventCommandSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastWaitEventCommandSettings([NotNullWhen(true)] out IWaitEventCommandSettings? result)
            => MutableInstance.TryCastWaitEventCommandSettings(out result);

        /// <inheritdoc/>
        public bool TryCastWaitEventCommand([NotNullWhen(true)] out ReadOnlyWaitEventCommand? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastWaitEventCommand(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastWaitEventCommandSettings([NotNullWhen(true)] out IWaitEventCommandSettings? result)
            => Impl.TryCastWaitEventCommandSettings(out result);

        /// <inheritdoc/>
        public bool TryCastWaitEventCommand([NotNullWhen(true)] out WaitEventCommand? result)
            => Impl.TryCastWaitEventCommand(out result);

        bool IReadOnlyEventCommand.TryCastWaitEventCommand([NotNullWhen(true)] out ReadOnlyWaitEventCommand? result)
            => Impl.TryCastWaitEventCommand(out result);
    }

    #endregion

    #region WaitForMovement

    public partial interface IReadOnlyEventCommand
    {
        /// <summary>
        ///     <see cref="ReadOnlyWaitForMovement"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitForMovement([NotNullWhen(true)] out ReadOnlyWaitForMovement? result);
    }

    public partial interface IEventCommand
    {
        /// <summary>
        ///     <see cref="WaitForMovement"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitForMovement([NotNullWhen(true)] out WaitForMovement? result);
    }

    public partial interface IEventCommandSettings
    {
        /// <summary>
        ///     <see cref="IWaitForMovementSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitForMovementSettings([NotNullWhen(true)] out IWaitForMovementSettings? result);
    }

    public partial record EventCommandSettings
    {
        /// <inheritdoc/>
        public bool TryCastWaitForMovementSettings([NotNullWhen(true)] out IWaitForMovementSettings? result)
            => Impl.TryCastWaitForMovementSettings(out result);
    }

    public partial class ReadOnlyEventCommand
    {
        /// <inheritdoc/>
        public bool TryCastWaitForMovementSettings([NotNullWhen(true)] out IWaitForMovementSettings? result)
            => MutableInstance.TryCastWaitForMovementSettings(out result);

        /// <inheritdoc/>
        public bool TryCastWaitForMovement([NotNullWhen(true)] out ReadOnlyWaitForMovement? result)
            => ((IReadOnlyEventCommand)MutableInstance).TryCastWaitForMovement(out result);
    }

    public partial class EventCommand
    {
        /// <inheritdoc/>
        public bool TryCastWaitForMovementSettings([NotNullWhen(true)] out IWaitForMovementSettings? result)
            => Impl.TryCastWaitForMovementSettings(out result);

        /// <inheritdoc/>
        public bool TryCastWaitForMovement([NotNullWhen(true)] out WaitForMovement? result)
            => Impl.TryCastWaitForMovement(out result);

        bool IReadOnlyEventCommand.TryCastWaitForMovement([NotNullWhen(true)] out ReadOnlyWaitForMovement? result)
            => Impl.TryCastWaitForMovement(out result);
    }

    #endregion
}
