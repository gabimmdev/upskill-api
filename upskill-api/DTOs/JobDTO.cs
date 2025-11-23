namespace UpskillApi.DTOs;

public record JobDto(int Id, string Title, string Company, string Description, List<int> RequiredSkillIds);
public record CreateJobDto(string Title, string Company, string Description, List<int> RequiredSkillIds);