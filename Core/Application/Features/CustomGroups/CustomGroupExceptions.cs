namespace Application.Features.CustomGroups;

public sealed class CustomGroupNotFoundException(int id)
    : Exception($"Custom group with ID {id} was not found.");

public sealed class CustomGroupNameConflictException(string name)
    : Exception($"Custom group '{name}' already exists.");
