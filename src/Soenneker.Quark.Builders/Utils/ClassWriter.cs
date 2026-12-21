using System;
using Soenneker.Utils.PooledStringBuilders;

namespace Soenneker.Quark;

// Render up to four plain or individually modified tokens directly.
internal ref struct ClassWriter
{
    private PooledStringBuilder _buffer;
    private string? _first;
    private string? _second;
    private string? _third;
    private string? _breakpoint;
    private string? _modifiers;
    private string? _secondModifiers;
    private string? _thirdModifiers;
    private string? _fourth;
    private string? _fourthModifiers;
    private bool _hasBuffer;

    public void Add(string value, string breakpoint = "", string? modifiers = null)
    {
        if (value.Length == 0)
            return;

        if (_first is null)
        {
            _first = value;
            _breakpoint = breakpoint;
            _modifiers = modifiers;
            return;
        }

        if (!_hasBuffer && _fourth is null && _breakpoint!.Length == 0 && breakpoint.Length == 0 &&
            (_second is not null || string.IsNullOrEmpty(_modifiers) || BreakpointUtil.IsSimpleToken(_first)) &&
            (string.IsNullOrEmpty(modifiers) || BreakpointUtil.IsSimpleToken(value)))
        {
            if (_second is null)
            {
                _second = value;
                _secondModifiers = modifiers;
            }
            else if (_third is null)
            {
                _third = value;
                _thirdModifiers = modifiers;
            }
            else
            {
                _fourth = value;
                _fourthModifiers = modifiers;
            }
            return;
        }

        AppendBuffered(value, breakpoint, modifiers);
    }

    private void AppendBuffered(string value, string breakpoint, string? modifiers)
    {
        if (!_hasBuffer)
        {
            _buffer = new PooledStringBuilder();
            _hasBuffer = true;
            if (_second is null)
                Append(_first!, _breakpoint!, _modifiers);
            else
            {
                AppendToken(_first!, _modifiers);
                AppendNextToken(_second, _secondModifiers);
                if (_third is not null)
                    AppendNextToken(_third, _thirdModifiers);
                if (_fourth is not null)
                    AppendNextToken(_fourth, _fourthModifiers);
            }
        }

        _buffer.Append(' ');
        Append(value, breakpoint, modifiers);
    }

    private void AppendNextToken(string value, string? modifiers)
    {
        _buffer.Append(' ');
        AppendToken(value, modifiers);
    }

    private void AppendToken(string value, string? modifiers)
    {
        if (!string.IsNullOrEmpty(modifiers))
        {
            _buffer.Append(modifiers);
            _buffer.Append(':');
        }
        _buffer.Append(value);
    }

    private void Append(string value, string breakpoint, string? modifiers)
    {
        if (breakpoint.Length == 0 && string.IsNullOrEmpty(modifiers))
            _buffer.Append(value);
        else
            BreakpointUtil.AppendClassGroupWithModifierChain(ref _buffer, value, modifiers, breakpoint);
    }

    public override string ToString()
    {
        if (_hasBuffer)
            return _buffer.ToString();
        if (_first is null)
            return string.Empty;

        if (_second is null)
            return Render(_first, _breakpoint!, _modifiers);

        if (_fourth is null && string.IsNullOrEmpty(_modifiers) && string.IsNullOrEmpty(_secondModifiers) && string.IsNullOrEmpty(_thirdModifiers))
        {
            if (_third is null)
                return string.Concat(_first, " ", _second);

            return string.Create(checked(_first.Length + _second.Length + _third.Length + 2), (_first, _second, _third),
                static (destination, tokens) =>
                {
                    tokens._first.CopyTo(destination);
                    int offset = tokens._first.Length;
                    destination[offset++] = ' ';
                    tokens._second.CopyTo(destination[offset..]);
                    offset += tokens._second.Length;
                    destination[offset++] = ' ';
                    tokens._third.CopyTo(destination[offset..]);
                });
        }

        int length = checked(_first.Length + _second.Length + 1 + PrefixLength(_modifiers) + PrefixLength(_secondModifiers) +
            (_third is null ? 0 : _third.Length + 1 + PrefixLength(_thirdModifiers)) +
            (_fourth is null ? 0 : _fourth.Length + 1 + PrefixLength(_fourthModifiers)));
        return string.Create(length, (_first, _modifiers, _second, _secondModifiers, _third, _thirdModifiers, _fourth, _fourthModifiers), static (destination, parts) =>
        {
            int pos = WriteToken(destination, parts._first, parts._modifiers);
            destination[pos++] = ' ';
            pos += WriteToken(destination[pos..], parts._second, parts._secondModifiers);
            if (parts._third is not null)
            {
                destination[pos++] = ' ';
                pos += WriteToken(destination[pos..], parts._third, parts._thirdModifiers);
                if (parts._fourth is not null)
                {
                    destination[pos++] = ' ';
                    WriteToken(destination[pos..], parts._fourth, parts._fourthModifiers);
                }
            }
        });
    }

    private static int PrefixLength(string? modifiers) => string.IsNullOrEmpty(modifiers) ? 0 : modifiers.Length + 1;

    private static int WriteToken(Span<char> destination, string value, string? modifiers)
    {
        int pos = 0;
        if (!string.IsNullOrEmpty(modifiers))
        {
            modifiers.CopyTo(destination);
            pos = modifiers.Length;
            destination[pos++] = ':';
        }
        value.CopyTo(destination[pos..]);
        return pos + value.Length;
    }

    public static string Render(string value, string breakpoint = "", string? modifiers = null)
    {
        if (string.IsNullOrEmpty(modifiers))
            return BreakpointUtil.ApplyTailwindModifiers(value, breakpoint);
        return BreakpointUtil.ApplyTailwindModifiers(value, modifiers, breakpoint);
    }

    public void Dispose()
    {
        if (_hasBuffer)
            _buffer.Dispose();
    }
}
