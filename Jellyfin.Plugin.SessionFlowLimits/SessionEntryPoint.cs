using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.SessionFlowLimits.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.SessionFlowLimits;

/// <summary>
/// Session entry point to listen for playback start.
/// </summary>
public sealed class SessionEntryPoint : IHostedService, IDisposable
{
    private readonly ISessionManager _sessionManager;
    private readonly ILogger<SessionEntryPoint> _logger;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SessionEntryPoint"/> class.
    /// </summary>
    /// <param name="sessionManager">The session manager.</param>
    /// <param name="logger">The logger.</param>
    public SessionEntryPoint(ISessionManager sessionManager, ILogger<SessionEntryPoint> logger)
    {
        _sessionManager = sessionManager;
        _logger = logger;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart += OnPlaybackStart;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _sessionManager.PlaybackStart -= OnPlaybackStart;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            _sessionManager.PlaybackStart -= OnPlaybackStart;
        }

        _disposed = true;
    }

    private void OnPlaybackStart(object? sender, PlaybackProgressEventArgs e)
    {
        _logger.LogInformation("Playback started for session {SessionName} user {UserName}", e.Session.DeviceName, e.Session.UserName);
        var config = SessionFlowLimitsPlugin.Instance?.Configuration;
        if (config == null || config.MaxConcurrentPlaybacks <= 0)
        {
            return;
        }

        var userId = e.Session.UserId;
        if (userId.Equals(Guid.Empty))
        {
             // Ignore anonymous usage if any
             return;
        }

        // Get all active sessions for this user that are playing
        var userSessions = _sessionManager.Sessions
            .Where(s => s.UserId.Equals(userId) && s.NowPlayingItem != null)
            .OrderByDescending(s => s.LastActivityDate) // Newest first
            .ToList();

        _logger.LogInformation("Found {Count} playing sessions for user {UserName}", userSessions.Count, e.Session.UserName);

        if (userSessions.Count > config.MaxConcurrentPlaybacks)
        {
            // Sessions to remove are from index 'MaxConcurrentPlaybacks' to end.
            var sessionsToRemove = userSessions.Skip(config.MaxConcurrentPlaybacks);

            foreach (var session in sessionsToRemove)
            {
                 _logger.LogInformation(
                     "Terminating playback on session {SessionId} on device {DeviceName} for user {UserName} due to concurrency limit.",
                     session.Id,
                     session.DeviceName,
                     session.UserName);

                 try
                 {
                     _sessionManager.SendPlaystateCommand(
                         session.Id,
                         session.Id,
                         new PlaystateRequest
                         {
                             Command = PlaystateCommand.Stop
                         },
                         CancellationToken.None);
                 }
                 catch (Exception ex)
                 {
                     _logger.LogError(ex, "Error terminating playback for session {SessionId}", session.Id);
                 }
            }
        }
    }
}
