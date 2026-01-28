# Jellyfin Session Flow Limits Plugin

![Plugin Version](https://img.shields.io/badge/version-1.0.0.0-blue)
![Jellyfin Compatible](https://img.shields.io/badge/jellyfin-10.11%2B-purple)

**Session Flow Limits** is a plugin for Jellyfin that allows you to limit the number of concurrent playback sessions per user.

## Features

*   **Concurrent Playback Limit**: Define a maximum number of simultaneous video/audio streams a single user account can have.
*   **Automatic Flow Control**: If a user starts a new stream that exceeds their limit, the *oldest* active playback session is automatically stopped to allow the new one to continue.
*   **Seamless Experience**: Ensures users stay within their limits without complex error messages blocking them; the stream "follows" them to the new device.

## Configuration

1.  Go to **Dashboard** > **Plugins** > **Session Flow Limits**.
2.  Set the **Max Concurrent Playbacks**. (Default is 1).
3.  Save configuration.

## Build & Installation

### Requirements
*   .NET 9.0 SDK

### Repository Installation

1.  Open your Jellyfin Dashboard.
2.  Go to **Plugins** > **Repositories**.
3.  Click (+) Add Repository.
4.  Name: `Session Flow Limits`
5.  Repository URL: `https://raw.githubusercontent.com/Trewqa/jellyfin-plugin-sessionflowlimits/master/manifest.json`
6.  Save and go to the Catalog to install.

## Credits & License

This project is based on the structure of the Session Cleaner Plugin but implements entirely new logic for session flow control.