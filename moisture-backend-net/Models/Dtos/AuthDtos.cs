namespace Moisture.Backend.Api.Models.Dtos;

public record UserDto(
    int Id,
    string Email,
    string Name
);

public record LoginResponseDto(
    string Token,
    UserDto User
);

public record RegisterRequestDto(
    string Email,
    string Password,
    string Name
);

public record LoginRequestDto(
    string Email,
    string Password
);

