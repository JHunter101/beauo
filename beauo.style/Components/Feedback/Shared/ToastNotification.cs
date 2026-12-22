namespace Beauo.Components.Feedback;

public sealed record ToastNotification(Guid Id, string Message, ToastSeverity Severity, TimeSpan? Duration);