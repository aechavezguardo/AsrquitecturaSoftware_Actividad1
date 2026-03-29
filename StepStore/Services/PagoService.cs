using StepStore.Models;
using StepStore.Services.IStrategy;

namespace StepStore.Services
{
    /// <summary>
    /// PATRÓN STRATEGY - Contexto de pago.
    /// Selecciona y ejecuta la estrategia de pago indicada.
    /// </summary>
    public class PagoService
    {
        private IPagoStrategy _strategy;

        public PagoService(string metodoPago)
        {
            // FACTORY de estrategias según método seleccionado
            switch (metodoPago?.ToLower())
            {
                case "contraentrega":
                default:
                    _strategy = new ContraEntregaStrategy();
                    break;
                // Caso futuro sin modificar este switch gracias a Open/Closed Principle:
                // case "pse": _strategy = new PseStrategy(); break;
                // case "nequi": _strategy = new NequiStrategy(); break;
            }
        }

        public ResultadoPago ProcesarPago(Pedido pedido)
        {
            return _strategy.Procesar(pedido);
        }

        public string NombreMetodo => _strategy.Nombre;
        public string DescripcionMetodo => _strategy.Descripcion;
    }
}
