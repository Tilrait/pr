namespace Application.Features.CustomGroupMembers;

public sealed class CustomGroupMemberNotFoundException(int id)
    : Exception($"Custom group member with ID {id} was not found.");

public sealed class CustomGroupMemberAlreadyExistsException(int customGroupId, int studentId)
    : Exception($"Student {studentId} is already a member of custom group {customGroupId}.");
