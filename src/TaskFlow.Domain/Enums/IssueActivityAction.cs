namespace TaskFlow.Domain.Enums;

public enum IssueActivityAction
{
    Created = 1,
    Edited = 2,
    StatusChanged = 3,
    Moved = 4,
    Completed = 5,
    Reopened = 6,
    AssigneeChanged = 7,
    PriorityChanged = 8,
    CommentAdded = 9,
    CommentEdited = 10,
    CommentDeleted = 11,
    LabelAdded = 12,
    LabelRemoved = 13
}
