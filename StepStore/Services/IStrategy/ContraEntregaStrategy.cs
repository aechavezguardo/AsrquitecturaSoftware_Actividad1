using System;
using StepStore.Models;

namespace StepStore.Services.IStrategy
{
    /// <summary>
    /// PATRÓN STRATEGY - Implementación Contra Entrega.
    /// Para agregar PSE: crear clase PseStrategy : IPagoStrategy
    /// Para agregar Nequi: crear clase NequiStrategy : IPagoStrategy
    /// Sin modificar el controlador de checkout.
    /// </summary>
    public class ContraEntregaStrategy : IPagoStrategy
    {
        public string Nombre => "Contra Entrega";
        public string Descripcion => "Paga en efectivo cuando recibas tu pedido. Sin cargos adicionales.";
        public string Icono => "🚚";

        public ResultadoPago Procesar(Pedido pedido)
        {
            // Simulación: siempre exitoso para contra entrega
            return new ResultadoPago
            {
                Exitoso = true,
                Mensaje = "Pedido confirmado. Pagarás en efectivo al recibir tu pedido.",
                TransaccionId = "CE-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + new Random().Next(1000, 9999),
                MetodoPago = Nombre
            };
        }
    }

    // -------------------------------------------------------
    // EJEMPLO de extensión futura sin modificar nada existente:
    // -------------------------------------------------------
    // public class PseStrategy : IPagoStrategy
    // {
    //     public string Nombre => "PSE";
    //     public string Descripcion => "Pago electrónico directo desde tu banco.";
    //     public string Icono => "🏦";
    //     public ResultadoPago Procesar(Pedido pedido) { /* llamar API PSE */ }
    // }
}
