using Aula01.Models.Entities;
using System.Runtime.CompilerServices;

namespace Aula01.Models.DTOs
{
    public static class UsuarioMapper
    {
        public static UsuarioResponseDto ToResponse(this Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Tarefas = u.Tarefas?.Select(t => t.ToResponse()).ToList() ?? []
        };

        public static Usuario ToEntity(this UsuarioCreateDto dto) => new()
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim().ToLower(),
        };
    }
}
