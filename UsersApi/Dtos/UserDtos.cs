namespace UsersApi.Dtos;

public record CreateUserDto(
	string FirstName,
	string SecondName,
	DateTime? Birthday
);

public record UpdateUserDto(
	string FirstName,
	string SecondName,
	DateTime? Birthday,
	bool? IsDeleted
);