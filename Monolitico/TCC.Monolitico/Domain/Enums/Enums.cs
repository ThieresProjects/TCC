namespace SistemaPedidos.Monolitico.Domain.Enums
{
    public enum StatusPedido
    {
        Pendente = 0,
        Confirmado = 1,
        EmPreparacao = 2,
        Pronto = 3,
        Entregue = 4,
        Cancelado = 5
    }

    public enum StatusPagamento
    {
        Aguardando = 0,
        Aprovado = 1,
        Recusado = 2,
        Estornado = 3
    }

    public enum TipoPagamento
    {
        CartaoCredito = 0,
        CartaoDebito = 1,
        PIX = 2,
        Dinheiro = 3
    }
}
