using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OficinaMecanica.Api.Services;
using OficinaMecanica.Application.DTOs.TwoFactor;
using OficinaMecanica.Application.DTOs.Usuario;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Api.Controllers;

[ApiController]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // Recuperação de senha
    // (a validade do e-mail em TwoFactorService diz "10 minutos": mantenha os dois iguais)
    private const int RecuperacaoSenhaValidadeMinutos = 10;
    private const int RecuperacaoSenhaIntervaloSegundos = 60;
    private const int RecuperacaoSenhaMaxTentativas = 5;
    private const int SenhaTamanhoMinimo = 8;
    private const int LoginMaxFalhas = 5;
    private static readonly TimeSpan LoginBloqueio = TimeSpan.FromMinutes(15);

    private readonly OficinaDbContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly JwtService _jwtService;
    private readonly TwoFactorService _twoFactorService;
    private readonly ILogger<AuthController> _logger;
    private readonly IMemoryCache _cache;
    private readonly IHostEnvironment _env;

    public AuthController(
        OficinaDbContext context,
        JwtService jwtService,
        TwoFactorService twoFactorService,
        ILogger<AuthController> logger,
        IMemoryCache cache,
        IHostEnvironment env)
    {
        _cache = cache;
        _env = env;
        _context = context;
        _passwordHasher = new PasswordHasher<Usuario>();
        _jwtService = jwtService;
        _twoFactorService = twoFactorService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UsuarioCadastroDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Senha) ||
            dto.Senha.Length < SenhaTamanhoMinimo)
        {
            return BadRequest(new
            {
                mensagem = $"A senha deve ter pelo menos {SenhaTamanhoMinimo} caracteres."
            });
        }

        var email = dto.Email.Trim().ToLower();

        var emailExiste = await _context.Usuario
            .AnyAsync(u => u.Email == email);

        if (emailExiste)
        {
            return BadRequest(new
            {
                mensagem = "Já existe um usuário cadastrado com este e-mail."
            });
        }

        // Só o primeiro usuário do sistema vira Admin (é quem cria a oficina).
        // Os demais são mecânicos: o cadastro de mecânico é criado quando o
        // e-mail for confirmado (CriarMecanicoDoCadastroAsync).
        var jaExisteAdmin = await _context.Usuario
            .AnyAsync(u => u.Perfil == PerfilAcesso.Admin);

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = email,
            DataCadastro = DateTime.UtcNow,
            Ativo = true,

            Perfil = jaExisteAdmin ? PerfilAcesso.Mecanico : PerfilAcesso.Admin,
            MecanicoId = null,

            EmailVerificado = false,

            EmailVerificationAttempts = 0
        };

        usuario.SenhaHash = _passwordHasher.HashPassword(
            usuario,
            dto.Senha
        );

        var codigo = _twoFactorService.GerarCodigo();

        var tokenVerificacao =
            _twoFactorService.GerarTokenTemporario();

        usuario.EmailVerificationCodeHash =
            _twoFactorService.GerarHash(codigo);

        usuario.EmailVerificationCodeExpiresAt =
            DateTime.UtcNow.AddMinutes(5);

        usuario.EmailVerificationToken =
            tokenVerificacao;

        usuario.EmailVerificationTokenExpiresAt =
            DateTime.UtcNow.AddMinutes(5);

        _context.Usuario.Add(usuario);

        await _context.SaveChangesAsync();

        try
        {
            await _twoFactorService.EnviarCodigoVerificacaoEmailAsync(
                usuario.Email,
                codigo
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Falha ao enviar o e-mail de verificação para {Email}",
                usuario.Email);

            if (_env.IsDevelopment())
            {
                // Só em desenvolvimento: permite concluir o cadastro sem o serviço de e-mail
                _logger.LogWarning(
                    "[DESENVOLVIMENTO] Código de verificação de {Email}: {Codigo}",
                    usuario.Email,
                    codigo);
            }
            else
            {
                // Não deixa um cadastro preso, sem como confirmar o e-mail
                _context.Usuario.Remove(usuario);
                await _context.SaveChangesAsync();

                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    mensagem = "Não foi possível enviar o e-mail de verificação agora. Tente novamente em instantes."
                });
            }
        }

        return Ok(new
        {
            requiresEmailVerification = true,
            verificationToken = tokenVerificacao,
            mensagem = "Um código de verificação foi enviado para o seu e-mail."
        });
    }


    [HttpPost("register/verify")]
    public async Task<IActionResult> VerifyEmail(
    TwoFactorVerifyDto dto)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(
                u => u.EmailVerificationToken == dto.TwoFactorToken
            );

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensagem = "Token de verificação inválido."
            });
        }

        if (usuario.EmailVerificado)
        {
            return BadRequest(new
            {
                mensagem = "Este e-mail já foi verificado."
            });
        }

        if (!usuario.EmailVerificationTokenExpiresAt.HasValue ||
            usuario.EmailVerificationTokenExpiresAt.Value < DateTime.UtcNow)
        {
            return Unauthorized(new
            {
                mensagem = "O token de verificação expirou."
            });
        }

        if (!usuario.EmailVerificationCodeExpiresAt.HasValue ||
            usuario.EmailVerificationCodeExpiresAt.Value < DateTime.UtcNow)
        {
            return Unauthorized(new
            {
                mensagem = "O código de verificação expirou."
            });
        }

        if (usuario.EmailVerificationAttempts >= 5)
        {
            return Unauthorized(new
            {
                mensagem = "Número máximo de tentativas excedido."
            });
        }

        usuario.EmailVerificationAttempts++;

        var codigoValido = _twoFactorService.ValidarCodigo(
            dto.Code,
            usuario.EmailVerificationCodeHash!
        );

        if (!codigoValido)
        {
            await _context.SaveChangesAsync();

            return Unauthorized(new
            {
                mensagem = "Código de verificação inválido."
            });
        }

        // E-mail confirmado
        usuario.EmailVerificado = true;

        await CriarMecanicoDoCadastroAsync(usuario);

        usuario.EmailVerificationCodeHash = null;
        usuario.EmailVerificationCodeExpiresAt = null;
        usuario.EmailVerificationAttempts = 0;
        usuario.EmailVerificationToken = null;
        usuario.EmailVerificationTokenExpiresAt = null;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = "E-mail verificado com sucesso."
        });
    }

    /// <summary>
    /// Quem se cadastra sozinho é mecânico: ao confirmar o e-mail, ganha um cadastro
    /// de mecânico na oficina e já pode trabalhar. Não grava: quem chama salva.
    /// </summary>
    private async Task CriarMecanicoDoCadastroAsync(Usuario usuario)
    {
        if (usuario.Perfil != PerfilAcesso.Mecanico || usuario.MecanicoId.HasValue)
            return;

        // O sistema tem uma única oficina; sem ela (Admin ainda não a criou),
        // a conta fica sem vínculo até um Admin vinculá-la pela tela de mecânicos.
        var oficinaId = await _context.Oficinas
            .Select(o => (Guid?)o.Id)
            .FirstOrDefaultAsync();

        if (!oficinaId.HasValue)
            return;

        var mecanico = new Mecanico
        {
            Id = Guid.NewGuid(),
            Nome = usuario.Nome,
            Telefone = string.Empty,
            Ativo = true,
            OficinaId = oficinaId.Value
        };

        _context.Mecanicos.Add(mecanico);

        usuario.MecanicoId = mecanico.Id;
    }

    private void RegistrarFalhaLogin(string chave)
    {
        var total = _cache.TryGetValue(chave, out int atual) ? atual + 1 : 1;

        _cache.Set(chave, total, LoginBloqueio);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UsuarioLoginDto dto)
    {
        var emailNormalizado = dto.Email.Trim().ToLower();
        var chaveFalhas = $"login:falhas:{emailNormalizado}";

        // Bloqueio temporário após várias senhas erradas para o mesmo e-mail
        if (_cache.TryGetValue(chaveFalhas, out int falhas) &&
            falhas >= LoginMaxFalhas)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                mensagem = "Muitas tentativas de login. Aguarde 15 minutos e tente novamente."
            });
        }

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(
                u => u.Email == emailNormalizado
            );

        if (usuario == null)
        {
            RegistrarFalhaLogin(chaveFalhas);

            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var resultado = _passwordHasher.VerifyHashedPassword(
         usuario,
         usuario.SenhaHash,
         dto.Senha
     );

        if (resultado == PasswordVerificationResult.Failed)
        {
            RegistrarFalhaLogin(chaveFalhas);

            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        _cache.Remove(chaveFalhas);

        if (!usuario.EmailVerificado)
        {
            return Unauthorized(new
            {
                mensagem = "Seu e-mail ainda não foi verificado."
            });
        }

        // Se o 2FA estiver ativado, não gera o JWT ainda
        if (usuario.TwoFactorEnabled)
        {
            var codigo = _twoFactorService.GerarCodigo();

            var twoFactorToken =
                _twoFactorService.GerarTokenTemporario();

            usuario.TwoFactorCodeHash =
                _twoFactorService.GerarHash(codigo);

            usuario.TwoFactorCodeExpiresAt =
                DateTime.UtcNow.AddMinutes(5);

            usuario.TwoFactorAttempts = 0;

            usuario.TwoFactorToken = twoFactorToken;

            usuario.TwoFactorTokenExpiresAt =
                DateTime.UtcNow.AddMinutes(5);

            await _context.SaveChangesAsync();

            // Envia o código de verificação por e-mail
            try
            {
                await _twoFactorService.EnviarCodigoPorEmailAsync(
                    usuario.Email,
                    codigo
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Falha ao enviar o código de dois fatores para {Email}",
                    usuario.Email);

                if (_env.IsDevelopment())
                {
                    // Só em desenvolvimento: permite entrar sem o serviço de e-mail
                    _logger.LogWarning(
                        "[DESENVOLVIMENTO] Código de dois fatores de {Email}: {Codigo}",
                        usuario.Email,
                        codigo);
                }
                else
                {
                    // Sem o e-mail o código é inútil: desfaz o desafio
                    usuario.TwoFactorCodeHash = null;
                    usuario.TwoFactorCodeExpiresAt = null;
                    usuario.TwoFactorToken = null;
                    usuario.TwoFactorTokenExpiresAt = null;

                    await _context.SaveChangesAsync();

                    return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                    {
                        mensagem = "Não foi possível enviar o código de verificação agora. Tente novamente em instantes."
                    });
                }
            }

            return Ok(new
            {
                requiresTwoFactor = true,
                twoFactorToken,
                mensagem = "Um código de verificação foi enviado para o seu e-mail."
            });
        }

        // Fluxo normal quando o 2FA está desativado
        var token = _jwtService.GerarToken(usuario);

        return Ok(new
        {
            mensagem = "Login realizado com sucesso.",
            token,
            usuarioId = usuario.Id,
            nome = usuario.Nome,
            email = usuario.Email,
            perfil = usuario.Perfil.ToString(),
            mecanicoId = usuario.MecanicoId
        });
    }

    // =====================================================
    // RECUPERAÇÃO DE SENHA
    // =====================================================

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(EsqueciSenhaDto dto)
    {
        var email = dto.Email?.Trim().ToLower() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new
            {
                mensagem = "Informe o e-mail."
            });
        }

        // Mesma resposta exista a conta ou não, para não revelar quem está cadastrado
        var respostaGenerica = new
        {
            mensagem = "Se o e-mail estiver cadastrado, enviaremos um código de recuperação."
        };

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null || !usuario.Ativo)
        {
            return Ok(respostaGenerica);
        }

        // Intervalo mínimo entre pedidos (evita disparar vários e-mails seguidos)
        if (usuario.PasswordResetCodeExpiresAt.HasValue)
        {
            var geradoEm = usuario.PasswordResetCodeExpiresAt.Value
                .AddMinutes(-RecuperacaoSenhaValidadeMinutos);

            if (DateTime.UtcNow < geradoEm.AddSeconds(RecuperacaoSenhaIntervaloSegundos))
            {
                return Ok(respostaGenerica);
            }
        }

        var codigo = _twoFactorService.GerarCodigo();

        // Um novo código substitui o anterior
        usuario.PasswordResetCodeHash =
            _twoFactorService.GerarHash(codigo);

        usuario.PasswordResetCodeExpiresAt =
            DateTime.UtcNow.AddMinutes(RecuperacaoSenhaValidadeMinutos);

        usuario.PasswordResetAttempts = 0;

        await _context.SaveChangesAsync();

        try
        {
            await _twoFactorService.EnviarCodigoRecuperacaoSenhaAsync(
                usuario.Email,
                codigo
            );
        }
        catch (Exception ex)
        {
            // Não deixa a falha de envio revelar que a conta existe
            _logger.LogError(ex, "Falha ao enviar o e-mail de recuperação de senha.");
        }

        return Ok(respostaGenerica);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(RedefinirSenhaDto dto)
    {
        var email = dto.Email?.Trim().ToLower() ?? string.Empty;
        var codigo = dto.Code?.Trim() ?? string.Empty;
        var novaSenha = dto.NovaSenha ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(codigo) ||
            string.IsNullOrEmpty(novaSenha))
        {
            return BadRequest(new
            {
                mensagem = "Informe o e-mail, o código e a nova senha."
            });
        }

        if (novaSenha.Length < SenhaTamanhoMinimo)
        {
            return BadRequest(new
            {
                mensagem = $"A senha deve ter pelo menos {SenhaTamanhoMinimo} caracteres."
            });
        }

        // Mesma mensagem para conta inexistente, código errado ou expirado
        var codigoInvalido = new
        {
            mensagem = "Código inválido ou expirado."
        };

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null ||
            string.IsNullOrEmpty(usuario.PasswordResetCodeHash) ||
            !usuario.PasswordResetCodeExpiresAt.HasValue ||
            usuario.PasswordResetCodeExpiresAt.Value < DateTime.UtcNow)
        {
            return BadRequest(codigoInvalido);
        }

        if (usuario.PasswordResetAttempts >= RecuperacaoSenhaMaxTentativas)
        {
            return BadRequest(new
            {
                mensagem = "Número máximo de tentativas excedido. Solicite um novo código."
            });
        }

        usuario.PasswordResetAttempts++;

        var codigoValido = _twoFactorService.ValidarCodigo(
            codigo,
            usuario.PasswordResetCodeHash
        );

        if (!codigoValido)
        {
            await _context.SaveChangesAsync();

            return BadRequest(codigoInvalido);
        }

        // Código correto: troca a senha e inutiliza o código (uso único)
        usuario.SenhaHash = _passwordHasher.HashPassword(
            usuario,
            novaSenha
        );

        usuario.PasswordResetCodeHash = null;
        usuario.PasswordResetCodeExpiresAt = null;
        usuario.PasswordResetAttempts = 0;

        // Receber o código no e-mail comprova que a pessoa controla a caixa de entrada.
        // Sem isso, quem se cadastrou e não verificou o e-mail ficaria sem conseguir entrar.
        if (!usuario.EmailVerificado)
        {
            usuario.EmailVerificado = true;
            await CriarMecanicoDoCadastroAsync(usuario);
            usuario.EmailVerificationCodeHash = null;
            usuario.EmailVerificationCodeExpiresAt = null;
            usuario.EmailVerificationAttempts = 0;
            usuario.EmailVerificationToken = null;
            usuario.EmailVerificationTokenExpiresAt = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = "Senha redefinida com sucesso."
        });
    }

    [Authorize]
    [HttpPost("2fa/enable")]
    public async Task<IActionResult> EnableTwoFactor()
    {
        var usuarioIdClaim = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier
        );

        if (usuarioIdClaim == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não autenticado."
            });
        }

        if (!int.TryParse(usuarioIdClaim.Value, out var usuarioId))
        {
            return Unauthorized(new
            {
                mensagem = "Usuário inválido."
            });
        }

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Id == usuarioId);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensagem = "Usuário não encontrado."
            });
        }

        if (usuario.TwoFactorEnabled)
        {
            return BadRequest(new
            {
                mensagem = "A autenticação de dois fatores já está ativada."
            });
        }

        usuario.TwoFactorEnabled = true;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = "Autenticação de dois fatores ativada com sucesso."
        });
    }

    [HttpPost("2fa/verify")]
    public async Task<IActionResult> VerifyTwoFactor(
        TwoFactorVerifyDto dto)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(
                u => u.TwoFactorToken == dto.TwoFactorToken
            );

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensagem = "Token de autenticação inválido."
            });
        }

        if (!usuario.TwoFactorTokenExpiresAt.HasValue ||
            usuario.TwoFactorTokenExpiresAt.Value < DateTime.UtcNow)
        {
            return Unauthorized(new
            {
                mensagem = "O token de autenticação expirou."
            });
        }

        if (!usuario.TwoFactorCodeExpiresAt.HasValue ||
            usuario.TwoFactorCodeExpiresAt.Value < DateTime.UtcNow)
        {
            return Unauthorized(new
            {
                mensagem = "O código de verificação expirou."
            });
        }

        if (usuario.TwoFactorAttempts >= 5)
        {
            return Unauthorized(new
            {
                mensagem = "Número máximo de tentativas excedido."
            });
        }

        usuario.TwoFactorAttempts++;

        var codigoValido = _twoFactorService.ValidarCodigo(
            dto.Code,
            usuario.TwoFactorCodeHash!
        );

        if (!codigoValido)
        {
            await _context.SaveChangesAsync();

            return Unauthorized(new
            {
                mensagem = "Código de verificação inválido."
            });
        }

        // Código válido: limpa o desafio
        usuario.TwoFactorCodeHash = null;
        usuario.TwoFactorCodeExpiresAt = null;
        usuario.TwoFactorAttempts = 0;
        usuario.TwoFactorToken = null;
        usuario.TwoFactorTokenExpiresAt = null;

        await _context.SaveChangesAsync();

        // Agora sim podemos gerar o JWT
        var token = _jwtService.GerarToken(usuario);

        return Ok(new
        {
            mensagem = "Autenticação realizada com sucesso.",
            token,
            usuarioId = usuario.Id,
            nome = usuario.Nome,
            email = usuario.Email,
            perfil = usuario.Perfil.ToString(),
            mecanicoId = usuario.MecanicoId
        });
    }
}
