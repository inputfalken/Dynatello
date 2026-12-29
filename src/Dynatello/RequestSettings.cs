namespace Dynatello;

internal readonly record struct RequestSettings<TArg, TSettings>(TSettings Fixed, Func<TArg, TSettings>? FromArgument = null)
{
    internal TSettings For(TArg arg) => FromArgument is null ? Fixed : FromArgument(arg);

    internal RequestSettings<TArg, TSettings> Configure(Func<TSettings, TSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        // Also runs without the argument, so that mistakes are found before the first request.
        return new(configure(Fixed), FromArgument is { } fromArgument ? x => configure(fromArgument(x)) : null);
    }

    internal RequestSettings<TArg, TSettings> Configure(Func<TSettings, TArg, TSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var earlier = this;

        return this with { FromArgument = x => configure(earlier.For(x), x) };
    }
}
