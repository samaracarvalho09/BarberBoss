namespace BarberBoss.Communication.Enums;

/// <summary>Situação do pagamento recebida/devolvida pela API (espelho do enum do Domain).</summary>
public enum PaymentStatus {
  Pending = 0,     // Pendente
  Processing = 1,  // Em processamento
  Paid = 2,        // Pago
  Declined = 3,    // Recusado
  Cancelled = 4,   // Cancelado: fica fora do total do período nos relatórios
  Failed = 5,      // Falhou
  Refunded = 6,    // Estornado
  Expired = 7,     // Expirado
}
