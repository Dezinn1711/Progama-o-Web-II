using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aula01.Models.DTOs;
using Aula01.Models.Entities;
using Aula01.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aula01.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController(UsuarioService usuarioService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<UsuarioResponseDto>>> Get()=>
            Ok(await usuarioService.GetAllAsync());

        [HttpGet("id")]
        public async Task<ActionResult<List<UsuarioResponseDto>>> GetById(Guid id)
        {
            var usuario = await usuarioService.GetByIdAsync(id);
            return usuario is not null ? Ok(usuario) : NotFound();
        }
        [HttpPost]
        public async Task<ActionResult<UsuarioResponseDto>> Post(UsuarioCreateDto dto)
        {
            var novousuario = await usuarioService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = novousuario.Id}, novousuario);
        }
    }
}