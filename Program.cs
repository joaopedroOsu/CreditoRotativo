using System.Drawing;

const double TaxaIOFMes = 0.0038;
const double taxaIOFDia = 0.000082;
decimal valortotal;
double percentualPagamentoMinimo, juros;

decimal valorPagamentoMinimo, valornaopago, valorjuros, valorIOFMes, valorIOFDiario,
 valorProximaFatura, custoCreditoRotativo;

Console.WriteLine("--- Crédito Rotativo de Cartão de Crédito ---");
Console.WriteLine();
Console.Write("Valor total da fatura (R$)...:");
valortotal = Convert.ToDecimal(Console.ReadLine());
Console.Write("Pagamento mínimo (%).........:");
percentualPagamentoMinimo = Convert.ToDouble(Console.ReadLine()) / 100;
Console.Write("Taxa de juros mensais (%)....:");
juros = Convert.ToDouble(Console.ReadLine()) / 100;


valorPagamentoMinimo = valortotal * Convert.ToDecimal(percentualPagamentoMinimo);
valornaopago = valortotal - valorPagamentoMinimo;
valorjuros = valornaopago * Convert.ToDecimal(juros);
valorIOFMes = valornaopago * Convert.ToDecimal(TaxaIOFMes);
valorIOFDiario  = valornaopago * Convert.ToDecimal(taxaIOFDia * 30);

 valorProximaFatura = valornaopago + valorjuros + valorIOFMes + valorIOFDiario;
 custoCreditoRotativo = valorProximaFatura - valornaopago;


Console.Write($"\nPagamento mínimo..................: {valorPagamentoMinimo:C2}");
Console.WriteLine();
Console.WriteLine("\nCaso seja pago o valor mínimo:");
Console.WriteLine();

Console.WriteLine($"Valor não pago....................: {valornaopago:C}");
Console.WriteLine($"Juros.............................: {valorjuros:C}");
Console.WriteLine($"IOF mensal........................: {valorIOFMes:C}");
Console.WriteLine($"IOF diário........................: {valorIOFDiario:C}");
Console.WriteLine("");
Console.WriteLine($"Valor a pagar na próxima fatura...: {valorProximaFatura:C}");
Console.WriteLine($"Custo do crédito rotativo.........: {custoCreditoRotativo:C}");