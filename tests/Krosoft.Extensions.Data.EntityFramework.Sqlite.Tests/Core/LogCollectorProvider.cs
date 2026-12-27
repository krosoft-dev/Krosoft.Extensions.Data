using Microsoft.Extensions.Logging;

namespace Krosoft.Extensions.Data.EntityFramework.Sqlite.Tests.Core;

public sealed class LogCollectorProvider : ILoggerProvider, ILogger
{
    public List<(LogLevel Level, string Message)> Logs { get; } = [];

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel,
                            EventId eventId,
                            TState state,
                            Exception? exception,
                            Func<TState, Exception?, string> formatter) => Logs.Add((logLevel, formatter(state, exception)));

    public void Dispose()
    {
    }
}
