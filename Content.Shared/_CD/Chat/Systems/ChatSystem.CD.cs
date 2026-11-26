// ReSharper disable once CheckNamespace
namespace Content.Shared.Chat.Systems;

[ByRefEvent]
public record struct CDEntityEmotedEvent(EntityUid Source, string Action);
