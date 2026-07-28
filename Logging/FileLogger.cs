using System.Collections.Concurrent;
namespace DhandaiEnterprise.Logging;

public sealed class FileLoggerProvider : IServiceProvider, ILoggerProvider
{
    private readonly string _folder;
    private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();
    public FileLoggerProvider (string folder)
    {
        _folder = folder;
        Directory.CreateDirectory( _folder );
    }
    public ILogger CreateLogger (string categoryName)
    {
        return _loggers.GetOrAdd( categoryName, n => new FileLogger( n, _folder ) );
    }

    public void Dispose () { }
    public object? GetService (Type serviceType)
    {
        return null;
    }
}
public sealed class FileLogger (string category, string folder) : ILogger
{
    private static readonly object Gate = new();
    public IDisposable? BeginScope<TState> (TState state) where TState : notnull => null;
    public bool IsEnabled (LogLevel level)
    {
        return level >= LogLevel.Information;
    }

    public void Log<TState>(LogLevel level,EventId eventId,TState state,Exception? exception,Func<TState,Exception?,string> formatter)
 {
        if (!IsEnabled( level )) 
            return;
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {category}: {formatter( state, exception )}{Environment.NewLine}{exception}"; lock (Gate) File.AppendAllText( Path.Combine( folder, $"dhandai-{DateTime.Now:yyyyMMdd}.log" ), line + Environment.NewLine );
    }
}
