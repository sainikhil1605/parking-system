using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Auth;

namespace SmartParking.Application.Features.Auth;

public record LoginCommand([property: Required] LoginRequest Request) : IRequest<AuthResponse>;
