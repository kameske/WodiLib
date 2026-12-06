using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    #region AddValue

    public partial record AddValueSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastAddValueSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class AddValue
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastAddValueSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IAddValueSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ApproachEvent

    public partial record ApproachEventSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastApproachEventSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ApproachEvent
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastApproachEventSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IApproachEventSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ApproachPosition

    public partial record ApproachPositionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastApproachPositionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ApproachPosition
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastApproachPositionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IApproachPositionSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region AssignValue

    public partial record AssignValueSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastAssignValueSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class AssignValue
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastAssignValueSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IAssignValueSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangeGraphic

    public partial record ChangeGraphicSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeGraphicSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangeGraphic
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeGraphicSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangeGraphicSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangeHeight

    public partial record ChangeHeightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeHeightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangeHeight
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangeHeightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangeHeightSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePatternFifth

    public partial record ChangePatternFifthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFifthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePatternFifth
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFifthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePatternFifthSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePatternFirst

    public partial record ChangePatternFirstSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFirstSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePatternFirst
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFirstSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePatternFirstSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePatternFourth

    public partial record ChangePatternFourthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFourthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePatternFourth
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternFourthSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePatternFourthSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePatternSecond

    public partial record ChangePatternSecondSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternSecondSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePatternSecond
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternSecondSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePatternSecondSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePatternThird

    public partial record ChangePatternThirdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternThirdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePatternThird
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePatternThirdSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePatternThirdSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ChangePenetration

    public partial record ChangePenetrationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePenetrationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ChangePenetration
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastChangePenetrationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangePenetrationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region InvalidDrawForefront

    public partial record InvalidDrawForefrontSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidDrawForefrontSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class InvalidDrawForefront
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidDrawForefrontSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IInvalidDrawForefrontSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region InvalidFixDirection

    public partial record InvalidFixDirectionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidFixDirectionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class InvalidFixDirection
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidFixDirectionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IInvalidFixDirectionSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region InvalidMoveAnimation

    public partial record InvalidMoveAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidMoveAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class InvalidMoveAnimation
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidMoveAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IInvalidMoveAnimationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region InvalidReadinessAnimation

    public partial record InvalidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidReadinessAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class InvalidReadinessAnimation
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidReadinessAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IInvalidReadinessAnimationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region InvalidSnake

    public partial record InvalidSnakeSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidSnakeSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class InvalidSnake
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastInvalidSnakeSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IInvalidSnakeSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region Jump

    public partial record JumpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastJumpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class Jump
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastJumpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IJumpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookDown

    public partial record LookDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookLeft

    public partial record LookLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookLeft
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookLeftSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookLeftDown

    public partial record LookLeftDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookLeftDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookLeftDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookLeftUp

    public partial record LookLeftUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookLeftUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookLeftUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookLeftUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookRight

    public partial record LookRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookRight
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookRightSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookRightDown

    public partial record LookRightDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookRightDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookRightDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookRightUp

    public partial record LookRightUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookRightUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookRightUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookRightUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region LookUp

    public partial record LookUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class LookUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastLookUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ILookUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveAwayFromHero

    public partial record MoveAwayFromHeroSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveAwayFromHeroSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveAwayFromHero
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveAwayFromHeroSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveAwayFromHeroSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveDown

    public partial record MoveDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveLeft

    public partial record MoveLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveLeft
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveLeftSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveLeftDown

    public partial record MoveLeftDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveLeftDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveLeftDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveLeftUp

    public partial record MoveLeftUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveLeftUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveLeftUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveLeftUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveRandom

    public partial record MoveRandomSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRandomSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveRandom
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRandomSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveRandomSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveRight

    public partial record MoveRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveRight
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveRightSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveRightDown

    public partial record MoveRightDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveRightDown
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightDownSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveRightDownSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveRightUp

    public partial record MoveRightUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveRightUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveRightUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveRightUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveTowardHero

    public partial record MoveTowardHeroSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveTowardHeroSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveTowardHero
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveTowardHeroSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveTowardHeroSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region MoveUp

    public partial record MoveUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class MoveUp
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastMoveUpSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IMoveUpSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region PlaySE

    public partial record PlaySESettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPlaySESettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class PlaySE
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastPlaySESettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPlaySESettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region SetAnimateSpeed

    public partial record SetAnimateSpeedSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetAnimateSpeedSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetAnimateSpeed
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetAnimateSpeedSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetAnimateSpeedSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region SetMoveFrequency

    public partial record SetMoveFrequencySettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetMoveFrequencySettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetMoveFrequency
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetMoveFrequencySettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetMoveFrequencySettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region SetMoveSpeed

    public partial record SetMoveSpeedSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetMoveSpeedSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetMoveSpeed
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetMoveSpeedSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetMoveSpeedSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region SetStepFull

    public partial record SetStepFullSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStepFullSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStepFull
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStepFullSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetStepFullSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region SetStepHalf

    public partial record SetStepHalfSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStepHalfSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class SetStepHalf
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastSetStepHalfSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetStepHalfSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region StepBackward

    public partial record StepBackwardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStepBackwardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class StepBackward
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStepBackwardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IStepBackwardSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region StepForward

    public partial record StepForwardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStepForwardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class StepForward
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastStepForwardSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IStepForwardSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnLeft

    public partial record TurnLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnLeft
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnLeftSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnLeftSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnLorR

    public partial record TurnLorRSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnLorRSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnLorR
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnLorRSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnLorRSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnRandom

    public partial record TurnRandomSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRandomSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnRandom
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRandomSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnRandomSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnRight

    public partial record TurnRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnRight
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRightSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnRightSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnRound

    public partial record TurnRoundSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRoundSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnRound
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnRoundSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnRoundSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region TurnTail

    public partial record TurnTailSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnTailSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class TurnTail
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastTurnTailSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ITurnTailSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ValidDrawForefront

    public partial record ValidDrawForefrontSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidDrawForefrontSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ValidDrawForefront
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidDrawForefrontSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IValidDrawForefrontSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ValidFixDirection

    public partial record ValidFixDirectionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidFixDirectionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ValidFixDirection
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidFixDirectionSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IValidFixDirectionSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ValidMoveAnimation

    public partial record ValidMoveAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidMoveAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ValidMoveAnimation
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidMoveAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IValidMoveAnimationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ValidReadinessAnimation

    public partial record ValidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidReadinessAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ValidReadinessAnimation
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidReadinessAnimationSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IValidReadinessAnimationSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region ValidSnake

    public partial record ValidSnakeSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidSnakeSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class ValidSnake
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastValidSnakeSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IValidSnakeSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion

    #region WaitMoveCommand

    public partial record WaitMoveCommandSettings
    {
        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastWaitMoveCommandSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }
    }

    public partial class WaitMoveCommand
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(ICharaMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other.TryCastWaitMoveCommandSettings(out var otherCasted))
            {
                return ItemEquals(otherCasted);
            }

            return false;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => ItemEquals(other as ICharaMoveCommandSettings);

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IWaitMoveCommandSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return ListCommandValues.SequenceEqual(other.ListCommandValues);
        }
    }

    #endregion
}
