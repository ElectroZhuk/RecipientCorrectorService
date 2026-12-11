using Domain.Models;
using Domain.ValueObjects;

namespace Application.Models;

public record ApplicationRule(Guid Id, DomainRule Rule);