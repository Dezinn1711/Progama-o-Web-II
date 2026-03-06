using Aula01.Data;
using Aula01.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Aula01.Services;

public class UsuarioService(AppDbContext context)
{
    public async Task<List<UsuarioResponseDto>> GetAllAsync()
    {
        var usuarios = await context.Usuarios
            .Include(u => u.Tarefas)
            .AsNoTracking()
            .ToListAsync();

        return usuarios.Select(u => u.ToResponse()).ToList();
    }
    public async Task<UsuarioResponseDto> GetByIdAsync(Guid id)
    {
        var usuario = await context.Usuarios
            .Include(u => u.Tarefas)
            .FirstOrDefaultAsync();

        return usuario.ToResponse();


    }

    public async Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto dto)
    {
        var usuario = dto.ToEntity();
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        return usuario.ToResponse();
    }

}

