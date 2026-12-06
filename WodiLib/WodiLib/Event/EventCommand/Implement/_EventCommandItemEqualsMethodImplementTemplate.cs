using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    #region Blank

    public partial record BlankSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastBlankSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Blank
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastBlankSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastBlankSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastBlankSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region BreakChoiceForce

    public partial record BreakChoiceForceSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastBreakChoiceForceSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class BreakChoiceForce
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastBreakChoiceForceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastBreakChoiceForceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastBreakChoiceForceSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CallCommonEventById

    public partial record CallCommonEventByIdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCallCommonEventByIdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CallCommonEventById
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCallCommonEventByIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCallCommonEventByIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCallCommonEventByIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CallCommonEventByName

    public partial record CallCommonEventByNameSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCallCommonEventByNameSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CallCommonEventByName
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCallCommonEventByNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCallCommonEventByNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCallCommonEventByNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChangeMapChipConfig

    public partial record ChangeMapChipConfigSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeMapChipConfigSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangeMapChipConfig
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChangeMapChipConfigSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChangeMapChipConfigSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChangeMapChipConfigSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChangeScreenColor

    public partial record ChangeScreenColorSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeScreenColorSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangeScreenColor
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChangeScreenColorSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChangeScreenColorSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChangeScreenColorSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CharacterEffect

    public partial record CharacterEffectSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCharacterEffectSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CharacterEffect
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCharacterEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCharacterEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCharacterEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CheckPoint

    public partial record CheckPointSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCheckPointSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CheckPoint
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChoiceStart

    public partial record ChoiceStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChoiceStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChoiceStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChoiceStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChoiceStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChoiceStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChoiceStartForkingCancel

    public partial record ChoiceStartForkingCancelSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChoiceStartForkingCancelSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChoiceStartForkingCancel
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChoiceStartForkingCancelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingCancelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingCancelSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChoiceStartForkingForceExit

    public partial record ChoiceStartForkingForceExitSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChoiceStartForkingForceExitSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChoiceStartForkingForceExit
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChoiceStartForkingForceExitSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingForceExitSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingForceExitSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChoiceStartForkingLeftKey

    public partial record ChoiceStartForkingLeftKeySettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChoiceStartForkingLeftKeySettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChoiceStartForkingLeftKey
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChoiceStartForkingLeftKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingLeftKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingLeftKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ChoiceStartForkingRightKey

    public partial record ChoiceStartForkingRightKeySettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChoiceStartForkingRightKeySettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChoiceStartForkingRightKey
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastChoiceStartForkingRightKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingRightKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastChoiceStartForkingRightKeySettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ClearDebugText

    public partial record ClearDebugTextSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastClearDebugTextSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ClearDebugText
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastClearDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastClearDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastClearDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Comment

    public partial record CommentSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCommentSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Comment
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCommentSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCommentSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCommentSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CommonEventReserve

    public partial record CommonEventReserveSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCommonEventReserveSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CommonEventReserve
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCommonEventReserveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCommonEventReserveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCommonEventReserveSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ConditionElse

    public partial record ConditionElseSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastConditionElseSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ConditionElse
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastConditionElseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastConditionElseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastConditionElseSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ConditionNumberStart

    public partial record ConditionNumberStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastConditionNumberStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ConditionNumberStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastConditionNumberStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastConditionNumberStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastConditionNumberStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ConditionStringStart

    public partial record ConditionStringStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastConditionStringStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ConditionStringStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastConditionStringStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastConditionStringStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastConditionStringStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region CsvIO

    public partial record CsvIOSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastCsvIOSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class CsvIO
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastCsvIOSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastCsvIOSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastCsvIOSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementClearData

    public partial record DBManagementClearDataSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementClearDataSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementClearData
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementClearDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementClearDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementClearDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementClearField

    public partial record DBManagementClearFieldSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementClearFieldSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementClearField
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementClearFieldSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementClearFieldSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementClearFieldSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetDataId

    public partial record DBManagementGetDataIdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetDataIdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetDataId
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetDataIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetDataLength

    public partial record DBManagementGetDataLengthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetDataLengthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetDataLength
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetDataLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetDataName

    public partial record DBManagementGetDataNameSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetDataNameSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetDataName
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetDataNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetDataNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetFieldId

    public partial record DBManagementGetFieldIdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetFieldIdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetFieldId
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetFieldIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetFieldLength

    public partial record DBManagementGetFieldLengthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetFieldLengthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetFieldLength
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetFieldLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldLengthSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetFieldName

    public partial record DBManagementGetFieldNameSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetFieldNameSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetFieldName
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetFieldNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetFieldNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetTypeId

    public partial record DBManagementGetTypeIdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetTypeIdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetTypeId
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetTypeIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetTypeIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetTypeIdSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementGetTypeName

    public partial record DBManagementGetTypeNameSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementGetTypeNameSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementGetTypeName
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementGetTypeNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementGetTypeNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementGetTypeNameSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementInputNumber

    public partial record DBManagementInputNumberSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementInputNumberSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementInputNumber
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementInputNumberSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementInputNumberSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementInputNumberSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementInputString

    public partial record DBManagementInputStringSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementInputStringSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementInputString
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementInputStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementInputStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementInputStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DBManagementOutput

    public partial record DBManagementOutputSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDBManagementOutputSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DBManagementOutput
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDBManagementOutputSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDBManagementOutputSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDBManagementOutputSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DebugText

    public partial record DebugTextSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDebugTextSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DebugText
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDebugTextSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region DeviceInputControl

    public partial record DeviceInputControlSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDeviceInputControlSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class DeviceInputControl
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDeviceInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDeviceInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDeviceInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Download

    public partial record DownloadSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastDownloadSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Download
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastDownloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastDownloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastDownloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region EraseEvent

    public partial record EraseEventSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastEraseEventSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class EraseEvent
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastEraseEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastEraseEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastEraseEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ExecutionTransition

    public partial record ExecutionTransitionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastExecutionTransitionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ExecutionTransition
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastExecutionTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastExecutionTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastExecutionTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ForceExitEvent

    public partial record ForceExitEventSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastForceExitEventSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ForceExitEvent
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastForceExitEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastForceExitEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastForceExitEventSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ForkEnd

    public partial record ForkEndSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastForkEndSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ForkEnd
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastForkEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastForkEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastForkEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ForkStart

    public partial record ForkStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastForkStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ForkStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastForkStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastForkStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastForkStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region GameEnd

    public partial record GameEndSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastGameEndSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class GameEnd
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastGameEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastGameEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastGameEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region GoToTitleScreen

    public partial record GoToTitleScreenSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastGoToTitleScreenSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class GoToTitleScreen
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastGoToTitleScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastGoToTitleScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastGoToTitleScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region HaltNonPictureUpdate

    public partial record HaltNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastHaltNonPictureUpdateSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class HaltNonPictureUpdate
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastHaltNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastHaltNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastHaltNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region JumpToLabel

    public partial record JumpToLabelSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastJumpToLabelSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class JumpToLabel
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastJumpToLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastJumpToLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastJumpToLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputAutoBasic

    public partial record KeyInputAutoBasicSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputAutoBasicSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputAutoBasic
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputAutoBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputAutoKeyboard

    public partial record KeyInputAutoKeyboardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputAutoKeyboardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputAutoKeyboard
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputAutoKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputAutoMouse

    public partial record KeyInputAutoMouseSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputAutoMouseSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputAutoMouse
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputAutoMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputAutoMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputBasic

    public partial record KeyInputBasicSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputBasicSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputBasic
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputBasicSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputKeyboard

    public partial record KeyInputKeyboardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputKeyboardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputKeyboard
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputKeyboardSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputMouse

    public partial record KeyInputMouseSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputMouseSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputMouse
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputMouseSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region KeyInputPad

    public partial record KeyInputPadSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastKeyInputPadSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class KeyInputPad
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastKeyInputPadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastKeyInputPadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastKeyInputPadSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Load

    public partial record LoadSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoadSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Load
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoadSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoadSpecificSaveData

    public partial record LoadSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoadSpecificSaveDataSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoadSpecificSaveData
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoadSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoadSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoadSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoopBreak

    public partial record LoopBreakSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoopBreakSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoopBreak
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoopBreakSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoopBreakSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoopBreakSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoopContinue

    public partial record LoopContinueSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoopContinueSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoopContinue
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoopContinueSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoopContinueSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoopContinueSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoopEnd

    public partial record LoopEndSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoopEndSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoopEnd
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoopEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoopEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoopEndSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoopFiniteStart

    public partial record LoopFiniteStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoopFiniteStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoopFiniteStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoopFiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoopFiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoopFiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region LoopInfiniteStart

    public partial record LoopInfiniteStartSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLoopInfiniteStartSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LoopInfiniteStart
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastLoopInfiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastLoopInfiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastLoopInfiniteStartSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region MapEffectShake

    public partial record MapEffectShakeSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMapEffectShakeSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MapEffectShake
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMapEffectShakeSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMapEffectShakeSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMapEffectShakeSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region MapEffectZoom

    public partial record MapEffectZoomSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMapEffectZoomSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MapEffectZoom
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMapEffectZoomSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMapEffectZoomSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMapEffectZoomSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Message

    public partial record MessageSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMessageSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Message
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region MoveDuringEventsOff

    public partial record MoveDuringEventsOffSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveDuringEventsOffSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveDuringEventsOff
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMoveDuringEventsOffSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMoveDuringEventsOffSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMoveDuringEventsOffSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region MoveDuringEventsOn

    public partial record MoveDuringEventsOnSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveDuringEventsOnSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveDuringEventsOn
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMoveDuringEventsOnSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMoveDuringEventsOnSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMoveDuringEventsOnSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region MoveRoute

    public partial record MoveRouteSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRouteSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveRoute
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastMoveRouteSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastMoveRouteSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastMoveRouteSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region OverwriteMapChips

    public partial record OverwriteMapChipsSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastOverwriteMapChipsSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class OverwriteMapChips
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastOverwriteMapChipsSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastOverwriteMapChipsSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastOverwriteMapChipsSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PartyGraphicInsert

    public partial record PartyGraphicInsertSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPartyGraphicInsertSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PartyGraphicInsert
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPartyGraphicInsertSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPartyGraphicInsertSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPartyGraphicInsertSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PartyGraphicRemove

    public partial record PartyGraphicRemoveSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPartyGraphicRemoveSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PartyGraphicRemove
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPartyGraphicRemoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPartyGraphicRemoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPartyGraphicRemoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PartyGraphicRemoveGraphic

    public partial record PartyGraphicRemoveGraphicSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPartyGraphicRemoveGraphicSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PartyGraphicRemoveGraphic
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPartyGraphicRemoveGraphicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPartyGraphicRemoveGraphicSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPartyGraphicRemoveGraphicSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PartyGraphicReplace

    public partial record PartyGraphicReplaceSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPartyGraphicReplaceSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PartyGraphicReplace
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPartyGraphicReplaceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPartyGraphicReplaceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPartyGraphicReplaceSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PartyGraphicSpecial

    public partial record PartyGraphicSpecialSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPartyGraphicSpecialSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PartyGraphicSpecial
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPartyGraphicSpecialSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPartyGraphicSpecialSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPartyGraphicSpecialSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureDelayReset

    public partial record PictureDelayResetSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureDelayResetSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureDelayReset
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureDelayResetSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureDelayResetSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureDelayResetSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureEffect

    public partial record PictureEffectSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureEffectSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureEffect
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureEffectSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureErase

    public partial record PictureEraseSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureEraseSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureErase
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureEraseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureEraseSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureEraseSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureMove

    public partial record PictureMoveSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureMoveSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureMove
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureMoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureMoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureMoveSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureShowLoadFileDirect

    public partial record PictureShowLoadFileDirectSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureShowLoadFileDirectSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureShowLoadFileDirect
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureShowLoadFileDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureShowLoadFileDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureShowLoadFileDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureShowLoadFileVariable

    public partial record PictureShowLoadFileVariableSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureShowLoadFileVariableSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureShowLoadFileVariable
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureShowLoadFileVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureShowLoadFileVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureShowLoadFileVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureShowSimpleWindowDirect

    public partial record PictureShowSimpleWindowDirectSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureShowSimpleWindowDirectSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureShowSimpleWindowDirect
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureShowSimpleWindowDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureShowSimpleWindowDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureShowSimpleWindowDirectSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureShowSimpleWindowVariable

    public partial record PictureShowSimpleWindowVariableSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureShowSimpleWindowVariableSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureShowSimpleWindowVariable
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureShowSimpleWindowVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureShowSimpleWindowVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureShowSimpleWindowVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PictureShowString

    public partial record PictureShowStringSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPictureShowStringSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PictureShowString
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPictureShowStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPictureShowStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPictureShowStringSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region PreparationTransition

    public partial record PreparationTransitionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPreparationTransitionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PreparationTransition
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastPreparationTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastPreparationTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastPreparationTransitionSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ResumeNonPictureUpdate

    public partial record ResumeNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastResumeNonPictureUpdateSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ResumeNonPictureUpdate
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastResumeNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastResumeNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastResumeNonPictureUpdateSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Save

    public partial record SaveSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSaveSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Save
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSaveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSaveSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSaveSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SaveSpecificSaveData

    public partial record SaveSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSaveSpecificSaveDataSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SaveSpecificSaveData
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSaveSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSaveSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSaveSpecificSaveDataSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region ScrollScreen

    public partial record ScrollScreenSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastScrollScreenSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ScrollScreen
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastScrollScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastScrollScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastScrollScreenSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetLabel

    public partial record SetLabelSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetLabelSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetLabel
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetLabelSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetStringKeyboardInput

    public partial record SetStringKeyboardInputSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStringKeyboardInputSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStringKeyboardInput
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetStringKeyboardInputSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetStringKeyboardInputSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetStringKeyboardInputSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetStringManual

    public partial record SetStringManualSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStringManualSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStringManual
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetStringManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetStringManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetStringManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetStringReferVar

    public partial record SetStringReferVarSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStringReferVarSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStringReferVar
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetStringReferVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetStringReferVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetStringReferVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetStringStringVar

    public partial record SetStringStringVarSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStringStringVarSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStringStringVar
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetStringStringVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetStringStringVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetStringStringVarSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariable

    public partial record SetVariableSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariableSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariable
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariableSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariableChangeableDB

    public partial record SetVariableChangeableDBSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariableChangeableDBSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariableChangeableDB
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariableChangeableDBSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariableChangeableDBSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariableChangeableDBSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariablePlusChara

    public partial record SetVariablePlusCharaSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariablePlusCharaSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariablePlusChara
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariablePlusCharaSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusCharaSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusCharaSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariablePlusEtc

    public partial record SetVariablePlusEtcSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariablePlusEtcSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariablePlusEtc
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariablePlusEtcSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusEtcSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusEtcSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariablePlusPicture

    public partial record SetVariablePlusPictureSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariablePlusPictureSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariablePlusPicture
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariablePlusPictureSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusPictureSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusPictureSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SetVariablePlusPosition

    public partial record SetVariablePlusPositionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetVariablePlusPositionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetVariablePlusPosition
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSetVariablePlusPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSetVariablePlusPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SoundPlayback

    public partial record SoundPlaybackSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSoundPlaybackSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SoundPlayback
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSoundPlaybackSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSoundPlaybackSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSoundPlaybackSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SoundPreload

    public partial record SoundPreloadSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSoundPreloadSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SoundPreload
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSoundPreloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSoundPreloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSoundPreloadSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SoundReleaseAll

    public partial record SoundReleaseAllSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSoundReleaseAllSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SoundReleaseAll
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSoundReleaseAllSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSoundReleaseAllSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSoundReleaseAllSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SoundReleaseManual

    public partial record SoundReleaseManualSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSoundReleaseManualSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SoundReleaseManual
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSoundReleaseManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSoundReleaseManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSoundReleaseManualSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SpecialCheckPoint

    public partial record SpecialCheckPointSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSpecialCheckPointSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SpecialCheckPoint
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSpecialCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSpecialCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSpecialCheckPointSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region StandardKeyInputControl

    public partial record StandardKeyInputControlSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStandardKeyInputControlSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class StandardKeyInputControl
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastStandardKeyInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastStandardKeyInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastStandardKeyInputControlSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region StopForceMessage

    public partial record StopForceMessageSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStopForceMessageSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class StopForceMessage
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastStopForceMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastStopForceMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastStopForceMessageSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SwitchChipSet

    public partial record SwitchChipSetSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSwitchChipSetSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SwitchChipSet
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSwitchChipSetSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSwitchChipSetSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSwitchChipSetSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region SyntheticVoice

    public partial record SyntheticVoiceSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSyntheticVoiceSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SyntheticVoice
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastSyntheticVoiceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastSyntheticVoiceSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastSyntheticVoiceSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region TransferDestination

    public partial record TransferDestinationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTransferDestinationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TransferDestination
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastTransferDestinationSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastTransferDestinationSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastTransferDestinationSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region TransferSavedPosition

    public partial record TransferSavedPositionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTransferSavedPositionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TransferSavedPosition
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastTransferSavedPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastTransferSavedPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastTransferSavedPositionSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region TransitionWithOption

    public partial record TransitionWithOptionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTransitionWithOptionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TransitionWithOption
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastTransitionWithOptionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastTransitionWithOptionSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastTransitionWithOptionSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region Unknown

    public partial record UnknownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastUnknownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Unknown
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastUnknownSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastUnknownSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastUnknownSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region WaitEventCommand

    public partial record WaitEventCommandSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastWaitEventCommandSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class WaitEventCommand
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastWaitEventCommandSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastWaitEventCommandSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastWaitEventCommandSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

    #region WaitForMovement

    public partial record WaitForMovementSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastWaitForMovementSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class WaitForMovement
    {

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IEventCommandSettings? other)
            => other is not null && other.TryCastWaitForMovementSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyEventCommand? other)
            => other is not null && other.TryCastWaitForMovementSettings(out var otherCasted) && ItemEquals(otherCasted);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IEventCommand? other)
            => other is not null && other.TryCastWaitForMovementSettings(out var otherCasted) && ItemEquals(otherCasted);

        [Pure]
        internal bool ItemEquals(EventCommandInternal other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && AllNumberArgs.SequenceEqual(other.AllNumberArgs)
                   && AllStringArgs.SequenceEqual(other.AllStringArgs);
        }
    }

    #endregion

}
