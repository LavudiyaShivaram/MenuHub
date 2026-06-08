using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MenuHub.Application.Auth;
using MenuHub.Application.Common.Interfaces;
using MenuHub.Application.Common.Models;
using MenuHub.Domain.Identity;
using MenuHub.Persistence.Seeding;

namespace MenuHub.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private static readonly HashSet<string> SelfRegistrationRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        Roles.RestaurantOwner,
        Roles.Customer
    };

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<ForgotPasswordRequest> _forgotPasswordValidator;
    private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;
    private readonly IValidator<ConfirmEmailRequest> _confirmEmailValidator;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IJwtTokenService jwtTokenService,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator,
        IValidator<ForgotPasswordRequest> forgotPasswordValidator,
        IValidator<ResetPasswordRequest> resetPasswordValidator,
        IValidator<ConfirmEmailRequest> confirmEmailValidator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _forgotPasswordValidator = forgotPasswordValidator;
        _resetPasswordValidator = resetPasswordValidator;
        _confirmEmailValidator = confirmEmailValidator;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegistrationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<RegistrationResponse>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<RegistrationResponse>>> Register(RegisterRequest request)
    {
        var validation = await _registerValidator.ValidateAsync(request, HttpContext.RequestAborted);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<RegistrationResponse>.Fail(
                "Registration request is invalid.",
                validation.Errors.Select(error => error.ErrorMessage).ToArray()));
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? Roles.RestaurantOwner : request.Role.Trim();
        if (!SelfRegistrationRoles.Contains(role))
        {
            return BadRequest(ApiResponse<RegistrationResponse>.Fail(
                "Requested role is not available for self registration.",
                [$"Allowed roles: {string.Join(", ", SelfRegistrationRoles)}"]));
        }

        if (!await _roleManager.RoleExistsAsync(role))
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse<RegistrationResponse>.Fail($"Required role '{role}' is not configured."));
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            UserName = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return BadRequest(ApiResponse<RegistrationResponse>.Fail(
                "Unable to register user.",
                createResult.Errors.Select(error => error.Description).ToArray()));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return BadRequest(ApiResponse<RegistrationResponse>.Fail(
                "User was created but role assignment failed.",
                roleResult.Errors.Select(error => error.Description).ToArray()));
        }

        var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var response = new RegistrationResponse(
            user.Id,
            user.FullName,
            user.Email!,
            role,
            user.EmailConfirmed,
            confirmationToken);

        return CreatedAtAction(nameof(Register), ApiResponse<RegistrationResponse>.Ok(
            response,
            "Registration completed. Confirm email before logging in."));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request)
    {
        var validation = await _loginValidator.ValidateAsync(request, HttpContext.RequestAborted);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<AuthResponse>.Fail(
                "Login request is invalid.",
                validation.Errors.Select(error => error.ErrorMessage).ToArray()));
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthorized(ApiResponse<AuthResponse>.Fail("Invalid email or password."));
        }

        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            return Unauthorized(ApiResponse<AuthResponse>.Fail("Email address must be confirmed before login."));
        }

        var token = await _jwtTokenService.CreateTokenAsync(user, HttpContext.RequestAborted);
        var response = new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            token.Roles,
            token.Token,
            token.ExpiresAt);

        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login completed successfully."));
    }

    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse<ForgotPasswordResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ForgotPasswordResponse>>> ForgotPassword(ForgotPasswordRequest request)
    {
        var validation = await _forgotPasswordValidator.ValidateAsync(request, HttpContext.RequestAborted);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ForgotPasswordResponse>.Fail(
                "Forgot password request is invalid.",
                validation.Errors.Select(error => error.ErrorMessage).ToArray()));
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        var resetToken = user is null ? null : await _userManager.GeneratePasswordResetTokenAsync(user);
        var response = new ForgotPasswordResponse(request.Email.Trim(), resetToken);
        return Ok(ApiResponse<ForgotPasswordResponse>.Ok(
            response,
            "If the account exists, a password reset token has been generated."));
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword(ResetPasswordRequest request)
    {
        var validation = await _resetPasswordValidator.ValidateAsync(request, HttpContext.RequestAborted);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Reset password request is invalid.",
                validation.Errors.Select(error => error.ErrorMessage).ToArray()));
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return Ok(ApiResponse<object>.Ok(null, "If the account exists, password reset has been processed."));
        }

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Unable to reset password.",
                result.Errors.Select(error => error.Description).ToArray()));
        }

        return Ok(ApiResponse<object>.Ok(null, "Password reset completed successfully."));
    }

    [HttpPost("confirm-email")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> ConfirmEmail(ConfirmEmailRequest request)
    {
        var validation = await _confirmEmailValidator.ValidateAsync(request, HttpContext.RequestAborted);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Confirm email request is invalid.",
                validation.Errors.Select(error => error.ErrorMessage).ToArray()));
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid email confirmation request."));
        }

        var result = await _userManager.ConfirmEmailAsync(user, request.Token);
        if (!result.Succeeded)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Unable to confirm email.",
                result.Errors.Select(error => error.Description).ToArray()));
        }

        return Ok(ApiResponse<object>.Ok(null, "Email confirmed successfully."));
    }
}
