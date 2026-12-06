using System.Collections.Generic;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial class AddValue
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ApproachEvent
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ApproachPosition
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class AssignValue
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangeGraphic
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangeHeight
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePatternFifth
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePatternFirst
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePatternFourth
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePatternSecond
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePatternThird
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ChangePenetration
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class InvalidDrawForefront
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class InvalidFixDirection
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class InvalidMoveAnimation
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class InvalidReadinessAnimation
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class InvalidSnake
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class Jump
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookLeft
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookLeftDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookLeftUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookRight
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookRightDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookRightUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class LookUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveAwayFromHero
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveLeft
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveLeftDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveLeftUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveRandom
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveRight
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveRightDown
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveRightUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveTowardHero
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class MoveUp
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class PlaySE
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class SetAnimateSpeed
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class SetMoveFrequency
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class SetMoveSpeed
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class SetStepFull
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class SetStepHalf
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class StepBackward
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class StepForward
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnLeft
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnLorR
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnRandom
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnRight
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnRound
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class TurnTail
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ValidDrawForefront
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ValidFixDirection
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ValidMoveAnimation
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ValidReadinessAnimation
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class ValidSnake
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

    public partial class WaitMoveCommand
    {
        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte ValueLengthByte => impl.ValueLengthByte;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => impl.ValueLength;

        /// <inheritdoc cref="ICharaMoveCommandSettings.ListCommandValues"/>
        [ImmutableProperty]
        [Pure]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => impl.ListCommandValues;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => impl.GetNumberValue(index);

        /// <inheritdoc/>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => impl.SetNumberValue(index, value);
    }

}