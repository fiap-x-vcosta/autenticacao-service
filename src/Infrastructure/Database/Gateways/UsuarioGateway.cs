using Application.Abstractions.Gateways;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class UsuarioGateway(AppDbContext dbContext) : IUsuarioGateway
{
    private const bool ListAscending = false;

    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = Usuario.NormalizeEmail(email);
        return dbContext.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }

    public Task<Usuario?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = Usuario.NormalizeEmail(email);
        return dbContext.Usuarios.AsNoTracking()
            .AnyAsync(u => u.Email == normalized, cancellationToken);
    }

    public async Task AddAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        dbContext.Usuarios.Add(usuario);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        var tracked = await dbContext.Usuarios
            .FirstOrDefaultAsync(u => u.Id == usuario.Id, cancellationToken)
            ?? throw new InvalidOperationException("Usuário não encontrado para atualização.");

        if (usuario.Role == UsuarioRoles.Admin)
        {
            tracked.PromoverParaAdmin();
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var tracked = await dbContext.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (tracked is null)
        {
            return;
        }

        dbContext.Usuarios.Remove(tracked);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UsuarioListPage> ListAsync(
        int limit,
        string? cursor,
        string? emailContem,
        CancellationToken cancellationToken)
    {
        var filtered = dbContext.Usuarios.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(emailContem))
        {
            filtered = filtered.Where(u => u.Email.Contains(emailContem));
        }

        var totalCount = await filtered.CountAsync(cancellationToken);

        var query = filtered;
        var fetchTowardNext = true;
        if (!string.IsNullOrWhiteSpace(cursor))
        {
            if (!ListagemCursor.TryDecode(cursor, out var criadoEm, out var id, out fetchTowardNext, out var cursorAscending)
                || cursorAscending != ListAscending)
            {
                throw new ArgumentException("Cursor inválido.", nameof(cursor));
            }

            query = ApplyCursor(query, criadoEm, id, fetchTowardNext);
        }

        var take = limit + 1;
        List<Usuario> rows;
        if (fetchTowardNext)
        {
            rows = await Order(query, ListAscending).Take(take).ToListAsync(cancellationToken);
        }
        else
        {
            rows = await Order(query, !ListAscending).Take(take).ToListAsync(cancellationToken);
            rows.Reverse();
        }

        var hasExtra = rows.Count > limit;
        if (hasExtra)
        {
            if (fetchTowardNext)
            {
                rows = rows.Take(limit).ToList();
            }
            else
            {
                rows = rows.Skip(rows.Count - limit).ToList();
            }
        }

        string? nextCursor = null;
        string? prevCursor = null;
        if (rows.Count > 0)
        {
            var first = rows[0];
            var last = rows[^1];
            var hasNext = fetchTowardNext ? hasExtra : true;
            var hasPrev = fetchTowardNext
                ? !string.IsNullOrWhiteSpace(cursor)
                : hasExtra;

            if (hasNext)
            {
                nextCursor = ListagemCursor.Encode(last.CriadoEm, last.Id, towardNext: true, ListAscending);
            }

            if (hasPrev)
            {
                prevCursor = ListagemCursor.Encode(first.CriadoEm, first.Id, towardNext: false, ListAscending);
            }
        }

        return new UsuarioListPage(rows, nextCursor, prevCursor, totalCount);
    }

    private static IQueryable<Usuario> ApplyCursor(
        IQueryable<Usuario> query,
        DateTime criadoEm,
        Guid id,
        bool towardNext)
    {
        if (towardNext == ListAscending)
        {
            return query.Where(u =>
                u.CriadoEm > criadoEm
                || (u.CriadoEm == criadoEm && u.Id.CompareTo(id) > 0));
        }

        return query.Where(u =>
            u.CriadoEm < criadoEm
            || (u.CriadoEm == criadoEm && u.Id.CompareTo(id) < 0));
    }

    private static IOrderedQueryable<Usuario> Order(IQueryable<Usuario> query, bool ascending) =>
        ascending
            ? query.OrderBy(u => u.CriadoEm).ThenBy(u => u.Id)
            : query.OrderByDescending(u => u.CriadoEm).ThenByDescending(u => u.Id);
}
