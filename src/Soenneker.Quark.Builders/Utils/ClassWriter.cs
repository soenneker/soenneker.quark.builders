using Soenneker.Utils.PooledStringBuilders;

namespace Soenneker.Quark;

// Single rules and pairs of plain rules can be rendered directly.
internal ref struct ClassWriter
{
    private PooledStringBuilder _buffer;
    private string? _first;
    private string? _second;
    private string? _breakpoint;
    private string? _modifiers;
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

        if (!_hasBuffer)
        {
            if (_second is null && _breakpoint!.Length == 0 && string.IsNullOrEmpty(_modifiers) &&
                breakpoint.Length == 0 && string.IsNullOrEmpty(modifiers))
            {
                _second = value;
                return;
            }

            _buffer = new PooledStringBuilder();
            _hasBuffer = true;
            Append(_first, _breakpoint!, _modifiers);
            if (_second is not null)
            {
                _buffer.Append(' ');
                _buffer.Append(_second);
            }
        }

        _buffer.Append(' ');
        Append(value, breakpoint, modifiers);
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

        if (_second is not null)
            return string.Concat(_first, " ", _second);
        return Render(_first, _breakpoint!, _modifiers);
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
