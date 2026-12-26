RESUMEN TEÓRICO DIDACTICO DE LA POC DDD

DOMINIO

1. AGREGADO Y AGGREGATE ROOT

La Aggregate Root es la entidad principal. En esta POC, Pedido es la raíz del agregado y PedidoItem forma parte de él.
Las Entidades en DDD tienen sus propias reglas de negocio y un ciclo de vida independiente.
Las operaciones sobre los elementos internos del agregado deberían realizarse a través de Pedido. 
Esto permite proteger las reglas de negocio y evitar que otras partes del sistema modifiquen directamente sus componentes.

(propiedades y metodos)

Sin embargo, las entidades internas del agregado no deberían ser accedidas directamente desde fuera del agregado. 
(Modificadores de acceso)





2. AGGREGATE ROOT Y EVENTOS DE DOMINIO

La clase AggregateRoot puede utilizarse para centralizar la gestión de los eventos de dominio.

Sus responsabilidades conceptuales son:

- Mantener una colección de eventos.
- Permitir que el agregado registre un evento.
- Exponer los eventos para que otra capa los despache.
- Limpiar los eventos una vez procesados.

Pedido es quien decide cuándo ocurre un hecho relevante del negocio. Por ejemplo, cuando se confirma un pedido, Pedido registra un evento de dominio.
AggregateRoot administra la colección, pero no decide qué reglas de negocio provocan cada evento.
El dominio no debería depender de MediatR, Entity Framework Core, SQL Server ni de otras tecnologías externas.


*** Pedido hereda de CommonEvent, para acumular eventos, con el metodo AddCommonEvent.
CommonEvents, guarda todos los eventos bajo el contrato de ICommonEvents.
Cada evento de dominio implementan la interfaz ICommonEvent, por lo que usando polimorfismo, se pueden almacenar 
todos los eventos en la misma colección de CommonEvents.
En este caso el evento es EventpedidoConfirmado.




3. (Clase propia) Aplication : DOMAIN EVENT DISPATCHER 


DomainEventDispatcherDescontarStock es un componente que coordina el despacho de eventos. 
Lee los eventos del agregado (Pedido),  determina cómo publicarlos y solicita su procesamiento.
Usa mediaTr y le manda el pedido confirmado, con una clase que implementINotification de mediaTr.

Los handlers que implementan INotification 
de tipo PedidoConfirmadoNotification, realizaran su tarea.


ejemplo: PedidoConfirmadoDescontarStockHandler : INotificationHandler<PedidoConfirmadoNotification>

Aporta:

•	Lee los eventos acumulados en el AggregateRoot.
•	Decide qué hacer con cada tipo de evento.
•	Convierte un DomainEvent en una notificación de aplicación, si es necesario.
•	Publica la notificación mediante MediatR.
•	Limpia los eventos después de procesarlos.
•	Evita que Pedido conozca MediatR.
•	Centraliza el tratamiento de todos los eventos del dominio.


4. IPUBLISHER DE MEDIATR

IPublisher.Publish es una operación proporcionada por MediatR para publicar una notificación dentro del mismo proceso.

MediatR busca los handlers registrados para esa notificación y los ejecuta.


MediatR aporta:
•	Descubrimiento automático de los handlers.
•	Desacoplamiento entre quien publica y quien procesa.
•	Posibilidad de que una notificación tenga varios handlers.
•	Ejecución y espera de los handlers.
•	Integración con el contenedor de dependencias.




5. DEPENDENCIAS ENTRE CAPAS

La dirección de dependencias esperada es:

- Domain no depende de Application ni de Infraestructura.
- Application depende de Domain.
- Infraestructura puede depender de Application y Domain.
- La API registra y conecta las implementaciones.










6. FLUJO GENERAL DE LA POC

        El flujo completo es:

        1. La API recibe una solicitud para crear un pedido.
        2. Application usa el pedido.
             2.1. Desde pedido de aplican las reglas.

        3. Infrastructure persiste el pedido mediante ApplicationDbContext.
        4. Aplication, vuelve a usar pedido para guardar los eventos.
        5. aplication usa DomainEventDispatcherPedidoConfirmado para notificar a los handlers que lo usen,
             por medio de MediaTr
        6. El handler procesa las notificaciones y realiza las tareas correspondientes.
