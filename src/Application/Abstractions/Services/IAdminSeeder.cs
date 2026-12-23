namespace Application.Abstractions.Services;

public interface IAdminSeeder
{
    Task SeedAsync(CancellationToken cancellationToken);
}
