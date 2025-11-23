namespace UpskillApi.DTOs;

public record UserDto(int Id, string Name, string Email, string? ProfileSummary, List<int> SkillIds);
public record CreateUserDto(string Name, string Email, string? ProfileSummary, List<int> SkillIds);