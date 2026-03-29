using StepStore.Models;

namespace StepStore.Services.IStrategy
{
    /// <summary>
    /// PATRÓN STRATEGY: Interfaz para métodos de pago.
    /// Permite agregar PSE, tarjeta, Nequi sin modificar el CheckoutController.
    /// </summary>
    public interface IPagoStrategy
    {
        string Nombre { get; }
        string Descripcion { get; }
        string Icono { get; }
        ResultadoPago Procesar(Pedido pedido);
    }

    public class ResultadoPago
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }
        public string TransaccionId { get; set; }
        public string MetodoPago { get; set; }
    }
}
