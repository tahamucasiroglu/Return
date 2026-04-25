using System;
using Return.Abstract;

namespace Return.Base;

/// <summary>
/// [TR] IReturn temel uygulaması. Status/Message/Exception içerir. Primary constructor ile tanımlanmıştır.
/// <para></para>
/// [EN] Base implementation of IReturn. Contains Status, Message, and Exception. Defined with primary constructor.
/// </summary>
public record Return(bool Status, string? Message, Exception? Exception) : IReturn;
