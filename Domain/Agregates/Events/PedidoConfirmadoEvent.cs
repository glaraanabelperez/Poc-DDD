using Common;

namespace Domain.Agregates.Events
{
    public record PedidoConfirmadoEvent(
                 int ProductoId,
                 DateTimeOffset OccurredOn
            ) : IDomainEvents;
}
