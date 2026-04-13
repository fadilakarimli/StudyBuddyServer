using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities;

public class Quiz : BaseEntity
{
    public int UserId { get; set; }

    public string Topic { get; set; } = string.Empty;

    public string QuestionsJson { get; set; } = string.Empty;
}
