namespace Api.ViewModels;

public sealed class UsuarioListViewModel
{
    public IReadOnlyList<UsuarioListItemViewModel> Items { get; init; } = [];

    public string? NextCursor { get; init; }

    public string? PrevCursor { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }

    public int Limit { get; init; }
}
