namespace BarberBoss.Domain.Enums;

/// <summary>Forma de pagamento do faturamento.</summary>
public enum PaymentMethod
{
  Cash = 0,              // Dinheiro
  CreditCard = 1,        // Cartão de crédito
  DebitCard = 2,         // Cartão de débito
  Pix = 3,
  EletronicTransfer = 4, // Transferência bancária
}
