using System;
using Return.Pure.Abstract;

namespace Return.Pure.Base;

/// <summary>
/// [TR] IReturn temel uygulaması. Status/Message/Exception içerir.
/// <para></para>
/// [EN] Base implementation of IReturn. Contains Status, Message, Exception.
/// </summary>
public record Return(bool Status, string? Message, Exception? Exception) : IReturn;
