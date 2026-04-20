using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Auth;

namespace SmartParking.Application.Features.Auth;

public record RegisterCommand([property: Required] RegisterRequest Request) : IRequest<AuthResponse>;
